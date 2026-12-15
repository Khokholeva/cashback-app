using cashback_domain.Entities;
using Microsoft.Data.Sqlite;

namespace cashback_infrastructure.DB
{
    public abstract class SQLiteDBRepo<TEntity> : ISqLiteDbRepository<TEntity>
        where TEntity : IEntity<int?>
    {
        public string DbFilename { get; protected set; }

        public abstract Task DeleteByIDAsync(int? id);

        public abstract Task<TEntity> FindByIDAsync(int? id);

        public abstract IAsyncEnumerable<TEntity> GetAllEntriesAsync();

        protected abstract string GetTableCreationCommand();

        public async Task InitializeDBAsync(string dataSource)
        {
            DbFilename = $"Data source={dataSource}";

            using (var connection = await GetConnection())
            {
                var createCmd = connection.CreateCommand();

                createCmd.CommandText = GetTableCreationCommand();

                await createCmd.ExecuteNonQueryAsync();
            }
        }

        protected async Task<SqliteConnection> GetConnection()
        {
            var connection = new SqliteConnection(DbFilename);
            await connection.OpenAsync();

            using var pragma = connection.CreateCommand();
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            await pragma.ExecuteNonQueryAsync();

            return connection;
        }

        public abstract Task<TEntity> SaveAsync(TEntity entity);

        public abstract IAsyncEnumerable<TEntity> GetAllEntriesByIDsAsync(int?[] ids);

        public static async Task ApplyMigrationsAsync(string connectionString)
        {
            await using var connection = new SqliteConnection(connectionString);
            await connection.OpenAsync();

            // Таблица для хранения выполненных миграций
            var createVersionTable = connection.CreateCommand();
            createVersionTable.CommandText = @"
            CREATE TABLE IF NOT EXISTS SchemaMigrations (
                version INTEGER PRIMARY KEY,
                applied_at TEXT NOT NULL
            );";

            await createVersionTable.ExecuteNonQueryAsync();

            // Проверяем, выполнялась ли миграция №1
            if (!await IsMigrationAppliedAsync(connection, 1))
            {
                await using var transaction = await connection.BeginTransactionAsync();

                try
                {
                    var migration = connection.CreateCommand();
                    migration.Transaction = transaction;

                    migration.CommandText = @"
                    ALTER TABLE Promocodes
                    ADD COLUMN code TEXT NOT NULL DEFAULT '';

                    INSERT INTO SchemaMigrations (version, applied_at)
                    VALUES (1, $date);";

                    migration.Parameters.AddWithValue(
                        "$date",
                        DateTime.UtcNow.ToString("O"));

                    await migration.ExecuteNonQueryAsync();

                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }

        private static async Task<bool> IsMigrationAppliedAsync(
            SqliteConnection connection,
            int version)
        {
            var command = connection.CreateCommand();

            command.CommandText = @"
            SELECT EXISTS (
                SELECT 1
                FROM SchemaMigrations
                WHERE version = $version
            );";

            command.Parameters.AddWithValue("$version", version);

            return Convert.ToInt32(await command.ExecuteScalarAsync()) == 1;
        }
    }
}
