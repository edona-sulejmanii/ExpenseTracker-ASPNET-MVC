using ExpenseTrackerApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;

namespace ExpenseTrackerApp.Tests.Services;

public sealed class LegacyMigrationTests
{
    private static string FindActiveDatabase()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, "expenses.db");
            if (File.Exists(candidate))
                return candidate;
            directory = directory.Parent;
        }
        throw new FileNotFoundException("expenses.db not found.");
    }

    [Fact]
    public async Task LegacyCopyPreservesExistingExpensesAndAddsIdentitySchema()
    {
        var activeDatabase = FindActiveDatabase();
        var temporaryDatabase =
            Path.Combine(Path.GetTempPath(), $"expense-legacy-{Guid.NewGuid():N}.db");

        try
        {
            File.Copy(activeDatabase, temporaryDatabase);

            await using var connection = new SqliteConnection($"Data Source={temporaryDatabase}");
            await connection.OpenAsync();
            await using (var historyCommand = connection.CreateCommand())
            {
                historyCommand.CommandText = """
                    CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
                        "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
                        "ProductVersion" TEXT NOT NULL
                    );
                    INSERT OR IGNORE INTO "__EFMigrationsHistory" ("MigrationId","ProductVersion")
                    VALUES ('20261219183910_InitialExpenseSchema','10.0.16');
                    """;
                await historyCommand.ExecuteNonQueryAsync();
            }
            await connection.CloseAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite($"Data Source={temporaryDatabase}")
                .Options;
            await using var context = new ApplicationDbContext(options);
            await context.Database.MigrateAsync();

            Assert.Equal(2, await context.Expenses.CountAsync());
            Assert.NotNull(await context.Database.GetPendingMigrationsAsync());
            Assert.Empty(await context.Database.GetPendingMigrationsAsync());

            await using var verification = new SqliteConnection($"Data Source={temporaryDatabase}");
            await verification.OpenAsync();
            await using var integrityCommand = verification.CreateCommand();
            integrityCommand.CommandText = "PRAGMA integrity_check;";
            Assert.Equal("ok", await integrityCommand.ExecuteScalarAsync());

            await using var ownerCommand = verification.CreateCommand();
            ownerCommand.CommandText = "PRAGMA table_info('Expenses');";
            await using var reader = await ownerCommand.ExecuteReaderAsync();
            var ownerColumnFound = false;
            while (await reader.ReadAsync())
            {
                if (reader.GetString(1) == "OwnerId")
                    ownerColumnFound = true;
            }
            Assert.True(ownerColumnFound);
        }
        finally
        {
            if (File.Exists(temporaryDatabase))
                File.Delete(temporaryDatabase);
        }
    }

    [Fact]
    public async Task FreshDatabaseAppliesBaselineAndIdentityMigrations()
    {
        var temporaryDatabase =
            Path.Combine(Path.GetTempPath(), $"expense-fresh-{Guid.NewGuid():N}.db");

        try
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite($"Data Source={temporaryDatabase}")
                .Options;
            await using var context = new ApplicationDbContext(options);
            await context.Database.MigrateAsync();

            Assert.Empty(await context.Database.GetPendingMigrationsAsync());
            Assert.Equal(0, await context.Expenses.CountAsync());

            await using var verification = new SqliteConnection($"Data Source={temporaryDatabase}");
            await verification.OpenAsync();
            await using var integrityCommand = verification.CreateCommand();
            integrityCommand.CommandText = "PRAGMA integrity_check;";
            Assert.Equal("ok", await integrityCommand.ExecuteScalarAsync());

            await using var historyCommand = verification.CreateCommand();
            historyCommand.CommandText =
                "SELECT COUNT(*) FROM __EFMigrationsHistory;";
            Assert.Equal(2L, (long)(await historyCommand.ExecuteScalarAsync() ?? 0L));
        }
        finally
        {
            if (File.Exists(temporaryDatabase))
                File.Delete(temporaryDatabase);
        }
    }
}
