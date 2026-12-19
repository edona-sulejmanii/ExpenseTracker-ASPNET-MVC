using Microsoft.Data.Sqlite;

namespace ExpenseTrackerApp.Data;

public static class LegacySqliteSchemaVerifier
{
    public static async Task<bool> IsVerifiedAsync(SqliteConnection connection)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT COUNT(*), 
                   SUM(CASE
                       WHEN name = 'Id' AND type = 'INTEGER' AND "notnull" = 1 AND pk = 1 THEN 1
                       WHEN name = 'Description' AND type = 'TEXT' AND "notnull" = 1 AND pk = 0 THEN 1
                       WHEN name = 'Amount' AND type = 'TEXT' AND "notnull" = 1 AND pk = 0 THEN 1
                       WHEN name = 'Category' AND type = 'TEXT' AND "notnull" = 1 AND pk = 0 THEN 1
                       WHEN name = 'Date' AND type = 'TEXT' AND "notnull" = 1 AND pk = 0 THEN 1
                       ELSE 0
                   END)
            FROM pragma_table_info('Expenses')
            ;
            """;
        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return false;
        }

        var rowCount = Convert.ToInt32(reader.GetValue(0));
        var verifiedColumns = Convert.ToInt32(reader.GetValue(1));
        return rowCount == 5 && verifiedColumns == 5;
    }
}
