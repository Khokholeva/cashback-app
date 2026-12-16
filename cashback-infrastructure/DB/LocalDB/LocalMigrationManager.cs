
using Microsoft.Data.Sqlite;

namespace cashback_infrastructure.DB.LocalDB;

public class LocalMigrationManager : ILocalMigrationManager
{
    private static readonly IReadOnlyList<Migration> Migrations =
    [
        // Добавление поля Code в Promocodes
        new Migration(
            migrationCommand: @"
                ALTER TABLE Promocodes
                ADD COLUMN code TEXT NOT NULL DEFAULT '';",

            checkIfExistsCommand: @"
                SELECT EXISTS (
                    SELECT 1
                    FROM pragma_table_info('Promocodes')
                    WHERE name = 'code'
                );"
        ),
        new Migration(
            migrationCommand: @"
                ALTER TABLE Promocodes
                ADD COLUMN notifications_enabled INTEGER NOT NULL DEFAULT 0;",

            checkIfExistsCommand: @"
                SELECT EXISTS (
                    SELECT 1
                    FROM pragma_table_info('Promocodes')
                    WHERE name = 'notifications_enabled'
                );"
    )
    ];

    public async Task ApplyAllMigrationsAsync(string dataSource)
    {
        var connectionString =
            $"Data Source={dataSource}";

        await using var connection =
            new SqliteConnection(connectionString);

        await connection.OpenAsync();

        foreach (var migration in Migrations)
        {
            await ApplyMigrationAsync(connection, migration);
        }
    }

    private static async Task ApplyMigrationAsync(
        SqliteConnection connection,
        Migration migration)
    {
        // Проверяем, нужно ли выполнять миграцию
        await using var checkCommand = connection.CreateCommand();

        checkCommand.CommandText = migration.CheckIfExistsCommand;

        var result = await checkCommand.ExecuteScalarAsync();

        if (Convert.ToInt32(result) == 1)
            return;

        // Выполняем миграцию в транзакции
        await using var transaction =
            await connection.BeginTransactionAsync();

        try
        {
            await using var migrationCommand = connection.CreateCommand();

            migrationCommand.Transaction = (SqliteTransaction)transaction;
            migrationCommand.CommandText = migration.MigrationCommand;

            await migrationCommand.ExecuteNonQueryAsync();

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
