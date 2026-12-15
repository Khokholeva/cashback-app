using System;
using System.Collections.Generic;
using System.Text;
using cashback_domain.Entities;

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
