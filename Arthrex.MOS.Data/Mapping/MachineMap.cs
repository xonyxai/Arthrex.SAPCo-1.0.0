using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Arthrex.MOS.Core.Models;


namespace Arthrex.MOS.Data.Mapping
{
     public class MachineMap : EntityTypeConfiguration<Machine>
    {
        public MachineMap()
        {
            Property(s => s.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Property(s => s.DepartmentId).IsRequired();
            HasRequired(e => e.Department)
                .WithMany(d => d.Machines)
                .HasForeignKey(e => e.DepartmentId);

            Property(s => s.EquipmentTypeId).IsRequired();
            HasRequired(e => e.EquipmentType)
                .WithMany(d => d.Machines)
                .HasForeignKey(e => e.EquipmentTypeId);

            Property(s => s.Code)
            .HasMaxLength(8)
            .HasColumnAnnotation(IndexAnnotation.AnnotationName,
              new IndexAnnotation(new IndexAttribute("IX_Code", 1) { IsUnique = true }));

            Property(s => s.Name)
             .IsRequired()
             .HasMaxLength(15)
             .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                    new IndexAnnotation(new IndexAttribute("IX_Name", 1) { IsUnique = true }));


            Property(s => s.Description)
            .HasMaxLength(25);

            Property(s => s.Casper)
                .IsRequired();

            Property(s => s.Cavities)
                .IsRequired();

            Property(s => s.Sap_EquipmentId)
                .HasMaxLength(12)
                .IsOptional();

            Property(s => s.Sap_MeasurePt)
                .HasMaxLength(12)
                .IsOptional();

            Property(s => s.PhtPort)
            .HasMaxLength(50)
            .IsOptional();

            //Property(s => s.BadgeReader_MAC_Address)
            //    .HasMaxLength(17)
            //    .IsOptional();
        }
    }
}
