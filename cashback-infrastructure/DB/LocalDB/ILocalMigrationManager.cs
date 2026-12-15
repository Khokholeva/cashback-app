using System;
using System.Collections.Generic;
using System.Text;

namespace cashback_infrastructure.DB.LocalDB
{
    public interface ILocalMigrationManager
    {
        public Task ApplyAllMigrationsAsync(string dataSource);
    }
}
