using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerApp.Data;

public static class LegacySqliteMigrationInitializer
{
    private const string InitialMigrationId = "20261219183910_InitialExpenseSchema";
    private const string EfProductVersion = "10.0.16";

    public static async Task MigrateAsync(
        ApplicationDbContext dbContext,
        CancellationToken cancellationToken = default)
    {
        var connection = dbContext.Database.GetDbConnection();
        await connection.OpenAsync(cancellationToken);

        try
        {
            await using var expensesCommand = connection.CreateCommand();
            expensesCommand.CommandText = """
                SELECT COUNT(*) FROM sqlite_master
                WHERE type = 'table' AND name = 'Expenses';
                """;
            var expensesTableExists =
                Convert.ToInt32(await expensesCommand.ExecuteScalarAsync(cancellationToken)) == 1;

            await using var historyCommand = connection.CreateCommand();
            historyCommand.CommandText = """
                SELECT COUNT(*) FROM sqlite_master
                WHERE type = 'table' AND name = '__EFMigrationsHistory';
                """;
            var migrationHistoryExists =
                Convert.ToInt32(await historyCommand.ExecuteScalarAsync(cancellationToken)) == 1;

            if (expensesTableExists && !migrationHistoryExists)
            {
                var isVerifiedLegacySchema =
                    await LegacySqliteSchemaVerifier.IsVerifiedAsync((SqliteConnection)connection);

                if (!isVerifiedLegacySchema)
                {
                    throw new InvalidOperationException(
                        "Schema SQLite e vjetër nuk është e njohur. Migrimi u ndal për të shmangur humbjen e të dhënave.");
                }

                await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

                await using var historyCreate = connection.CreateCommand();
                historyCreate.Transaction = transaction;
                historyCreate.CommandText = """
                    CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
                        "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
                        "ProductVersion" TEXT NOT NULL
                    );
                    """;
                await historyCreate.ExecuteNonQueryAsync(cancellationToken);

                await using var historyInsert = connection.CreateCommand();
                historyInsert.Transaction = transaction;
                historyInsert.CommandText = """
                    INSERT OR IGNORE INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
                    VALUES ($migrationId, $productVersion);
                    """;
                var migrationId = historyInsert.CreateParameter();
                migrationId.ParameterName = "$migrationId";
                migrationId.Value = InitialMigrationId;
                historyInsert.Parameters.Add(migrationId);
                var productVersion = historyInsert.CreateParameter();
                productVersion.ParameterName = "$productVersion";
                productVersion.Value = EfProductVersion;
                historyInsert.Parameters.Add(productVersion);
                await historyInsert.ExecuteNonQueryAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);
            }
            else if (!expensesTableExists && migrationHistoryExists)
            {
                throw new InvalidOperationException(
                    "Migrimi u ndal: historiku EF ekziston, por tabela Expenses mungon. Verifiko schema-në para migrimit.");
            }

            await dbContext.Database.MigrateAsync(cancellationToken);
        }
        finally
        {
            await connection.CloseAsync();
        }
    }
}
