using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity.Migrations;

namespace Arthrex.MOS.Data
{
    public class ERPMigrationContext : DbMigrationsConfiguration<ERPContext>
    {
        public ERPMigrationContext() : base()
        {
            this.AutomaticMigrationsEnabled = true;
            this.AutomaticMigrationDataLossAllowed = true;
        }
    }
}
