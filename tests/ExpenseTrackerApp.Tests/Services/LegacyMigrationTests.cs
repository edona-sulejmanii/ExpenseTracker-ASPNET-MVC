using ExpenseTrackerApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using System.Globalization;

namespace ExpenseTrackerApp.Tests.Services;

public sealed class LegacyMigrationTests
{
    [Fact]
    public async Task LegacyCopyPreservesExistingExpensesAndAddsIdentitySchema()
    {
        var temporaryDatabase =
            Path.Combine(Path.GetTempPath(), $"expense-legacy-{Guid.NewGuid():N}.db");
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = temporaryDatabase,
            Pooling = false
        }.ToString();
        var legacyExpenses = new[]
        {
            new LegacyExpense(1, "Kafe", 3.50m, "Ushqim", new DateTime(2024, 1, 15)),
            new LegacyExpense(2, "Autobus", 2m, "Transport", new DateTime(2024, 1, 16))
        };

        try
        {
            await CreateLegacyDatabaseAsync(connectionString, legacyExpenses);

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connectionString)
                .Options;
            await using (var context = new ApplicationDbContext(options))
            {
                await LegacySqliteMigrationInitializer.MigrateAsync(context);

                var migratedExpenses = await context.Expenses
                    .OrderBy(expense => expense.Id)
                    .ToListAsync();
                Assert.Equal(legacyExpenses.Length, migratedExpenses.Count);
                for (var index = 0; index < legacyExpenses.Length; index++)
                {
                    Assert.Equal(legacyExpenses[index].Id, migratedExpenses[index].Id);
                    Assert.Equal(legacyExpenses[index].Description, migratedExpenses[index].Description);
                    Assert.Equal(legacyExpenses[index].Amount, migratedExpenses[index].Amount);
                    Assert.Equal(legacyExpenses[index].Category, migratedExpenses[index].Category);
                    Assert.Equal(legacyExpenses[index].Date, migratedExpenses[index].Date);
                    Assert.Null(migratedExpenses[index].OwnerId);
                }

                Assert.Empty(await context.Database.GetPendingMigrationsAsync());
                Assert.Contains(
                    "20261219183923_AddIdentityAndOwner",
                    await context.Database.GetAppliedMigrationsAsync());
            }

            await using var verification = new SqliteConnection(connectionString);
            await verification.OpenAsync();
            await using var integrityCommand = verification.CreateCommand();
            integrityCommand.CommandText = "PRAGMA integrity_check;";
            Assert.Equal("ok", await integrityCommand.ExecuteScalarAsync());

            var identityTables = new HashSet<string>(StringComparer.Ordinal);
            await using (var identityCommand = verification.CreateCommand())
            {
                identityCommand.CommandText = """
                    SELECT name FROM sqlite_master
                    WHERE type = 'table'
                      AND name IN ('AspNetUsers', 'AspNetRoles', 'AspNetUserRoles');
                    """;
                await using var identityReader = await identityCommand.ExecuteReaderAsync();
                while (await identityReader.ReadAsync())
                {
                    identityTables.Add(identityReader.GetString(0));
                }
            }
            Assert.Contains("AspNetUsers", identityTables);
            Assert.Contains("AspNetRoles", identityTables);
            Assert.Contains("AspNetUserRoles", identityTables);

            await using var ownerCommand = verification.CreateCommand();
            ownerCommand.CommandText = "PRAGMA table_info('Expenses');";
            await using var ownerReader = await ownerCommand.ExecuteReaderAsync();
            var ownerColumnFound = false;
            while (await ownerReader.ReadAsync())
            {
                if (ownerReader.GetString(1) == "OwnerId")
                    ownerColumnFound = true;
            }
            Assert.True(ownerColumnFound);
        }
        finally
        {
            foreach (var suffix in new[] { string.Empty, "-wal", "-shm", "-journal" })
            {
                var file = temporaryDatabase + suffix;
                if (File.Exists(file))
                {
                    File.Delete(file);
                }
            }
        }
    }

    [Fact]
    public async Task FreshDatabaseAppliesBaselineAndIdentityMigrations()
    {
        var temporaryDatabase =
            Path.Combine(Path.GetTempPath(), $"expense-fresh-{Guid.NewGuid():N}.db");

        try
        {
            var connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = temporaryDatabase,
                Pooling = false
            }.ToString();
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connectionString)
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
            foreach (var suffix in new[] { string.Empty, "-wal", "-shm", "-journal" })
            {
                var file = temporaryDatabase + suffix;
                if (File.Exists(file))
                {
                    File.Delete(file);
                }
            }
        }
    }

    private static async Task CreateLegacyDatabaseAsync(
        string connectionString,
        IEnumerable<LegacyExpense> expenses)
    {
        await using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();
        await using (var createCommand = connection.CreateCommand())
        {
            createCommand.CommandText = """
                CREATE TABLE "Expenses" (
                    "Id" INTEGER NOT NULL CONSTRAINT "PK_Expenses" PRIMARY KEY AUTOINCREMENT,
                    "Description" TEXT NOT NULL,
                    "Amount" TEXT NOT NULL,
                    "Category" TEXT NOT NULL,
                    "Date" TEXT NOT NULL
                );
                """;
            await createCommand.ExecuteNonQueryAsync();
        }

        foreach (var expense in expenses)
        {
            await using var insertCommand = connection.CreateCommand();
            insertCommand.CommandText = """
                INSERT INTO "Expenses" ("Id", "Description", "Amount", "Category", "Date")
                VALUES ($id, $description, $amount, $category, $date);
                """;
            insertCommand.Parameters.AddWithValue("$id", expense.Id);
            insertCommand.Parameters.AddWithValue("$description", expense.Description);
            insertCommand.Parameters.AddWithValue(
                "$amount",
                expense.Amount.ToString(CultureInfo.InvariantCulture));
            insertCommand.Parameters.AddWithValue(
                "$category",
                expense.Category);
            insertCommand.Parameters.AddWithValue(
                "$date",
                expense.Date.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
            await insertCommand.ExecuteNonQueryAsync();
        }
    }

    private sealed record LegacyExpense(
        int Id,
        string Description,
        decimal Amount,
        string Category,
        DateTime Date);
}
