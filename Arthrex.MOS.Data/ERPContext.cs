using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using Arthrex.MOS.Core.Models;
using Arthrex.MOS.Data;
using Arthrex.MOS.Data.Mapping;

namespace Arthrex.MOS.Data
{
    public class ERPContext : DbContext
    {

        private static IEncryptionService _encryptionService { get; } = new EncryptionService();
        private static EncryptionPackage _encryptionPackage { get; } = new EncryptionPackage("", "A921i3213kjndfk4j3");

        public DbSet<Department> Departments { get; set; }

        public DbSet<DowntimeReason> DowntimeReasons { get; set; }

        public DbSet<Machine> Machines { get; set; }

        public DbSet<MachineType> EquipmentTypes { get; set; }

        public DbSet<JobSetup> JobSetups { get; set; }

        public DbSet<JobEvent> JobEvents { get; set; }

        public DbSet<Parameter> Parameters { get; set; }

        public DbSet<Plant> Plants { get; set; }

        public DbSet<ScrapReason> ScrapReasons { get; set; }

        public DbSet<Shift> Shifts { get; set; }

        public DbSet<GoodsMovement> GoodsMovements { get; set; }

        public DbSet<JobEventType> JobEventTypes { get; set; }

        public DbSet<SetupType> SetupTypes { get; set; }

        public DbSet<DefectType> DefectTypes { get; set; }

        public DbSet<Defect> Defects { get; set; }

        public DbSet<JobDefect> JobDefects { get; set; }
        public DbSet<OperatorStatusLog> OperatorStatusLog { get; set; }

        public ERPContext() : base("name=Arthrex_AMOS")
        {
            Configuration.ProxyCreationEnabled = false;
            Configuration.LazyLoadingEnabled = false;

            //TODO: Build this out and test to see if functionality proceeds as expected
            //This line digs out the password from the connection string,
            //decrypts it, then places it back in its new form.
            if(Database.Connection.ConnectionString.ToLower().Contains("password"))
                Database.Connection.ConnectionString =
                    Database.Connection.ConnectionString.Substring(0, Database.Connection.ConnectionString.IndexOf("password=") + "password=".Length) +
                    _encryptionService.AesDecrypt256(new EncryptionPackage(Database.Connection.ConnectionString.Substring(Database.Connection.ConnectionString.IndexOf("password=") + "password=".Length).Split(';').First(), _encryptionPackage.Salt)) +
                    ";";


            //Database.SetInitializer<ERPContext>(new MigrateDatabaseToLatestVersion<ERPContext, ERPMigrationContext>());
            Database.SetInitializer<ERPContext>(null);
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new ConfirmationMap());

            modelBuilder.Configurations.Add(new DepartmentMap());

            modelBuilder.Configurations.Add(new DowntimeReasonMap());

            modelBuilder.Configurations.Add(new MachineMap());

            modelBuilder.Configurations.Add(new MachineTypeMap());

            modelBuilder.Configurations.Add(new JobSetupMap());

            modelBuilder.Configurations.Add(new JobEventMap());

            modelBuilder.Configurations.Add(new ParameterMap());

            modelBuilder.Configurations.Add(new PlantMap());

            modelBuilder.Configurations.Add(new ScrapReasonMap());

            modelBuilder.Configurations.Add(new ShiftMap());

            modelBuilder.Configurations.Add(new JobEventTypeMap());

            modelBuilder.Configurations.Add(new SetupTypeMap());

            modelBuilder.Configurations.Add(new DefectMap());

            modelBuilder.Configurations.Add(new DefectTypeMap());

            modelBuilder.Configurations.Add(new JobDefectMap());

            modelBuilder.Configurations.Add(new OperatorStatusLogMap());

            modelBuilder.Conventions
                .Remove<PluralizingEntitySetNameConvention>();
        }
    }
}
