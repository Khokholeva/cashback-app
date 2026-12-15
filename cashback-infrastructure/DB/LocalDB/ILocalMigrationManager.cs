using System;
using System.Collections.Generic;
using System.Text;

namespace cashback_infrastructure.DB.LocalDB
{
    internal interface ILocalMigrationManager
    {
        public Task ApplyAllMigrationsAsync();
    }
}
