namespace cashback_infrastructure.DB.LocalDB
{
    public class Migration
    {
        public readonly string MigrationCommand;
        public readonly string CheckIfExistsCommand;

        public Migration(string migrationCommand, string checkIfExistsCommand)
        {
            MigrationCommand = migrationCommand;
            CheckIfExistsCommand = checkIfExistsCommand;
        }
    }
}
