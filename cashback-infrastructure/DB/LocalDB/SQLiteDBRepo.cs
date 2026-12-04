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
    }
}
