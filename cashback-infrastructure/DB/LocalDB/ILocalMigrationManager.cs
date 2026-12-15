namespace cashback_infrastructure.DB.LocalDB
{
    public interface ILocalMigrationManager
    {
        public Task ApplyAllMigrationsAsync(string dataSource);
    }
}
