using System;
using System.Collections.Generic;
using System.Text;
using cashback_domain.Entities;

namespace cashback_infrastructure.DB.LocalDB
{
    internal class Migration : IEntity<int?>
    {
        public readonly string MigrationCommand;
        public readonly string CheckIfExistsCommand;
        public int? Id { get; }

        public Migration(string migrationCommand, string checkIfExistsCommand, int? id)
        {
            MigrationCommand = migrationCommand;
            CheckIfExistsCommand = checkIfExistsCommand;
            Id = id;
        }
    }
}
