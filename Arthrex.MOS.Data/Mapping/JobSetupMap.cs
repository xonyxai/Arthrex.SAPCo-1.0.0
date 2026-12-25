using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Arthrex.MOS.Core.Models;

namespace Arthrex.MOS.Data.Mapping
{
    public class JobSetupMap : EntityTypeConfiguration<JobSetup>
    {
        public JobSetupMap()
        {
            Property(s => s.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Property(s => s.CreateDate)
            .IsRequired()
            .HasColumnType("datetime2")
            .HasPrecision(0)
            .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                new IndexAnnotation(new IndexAttribute("IX_CreateDate", 1) { IsUnique = false }));

            Property(s => s.PlantCode)
            .IsRequired()
            .HasMaxLength(8);

            Property(s => s.Department)
            .IsRequired()
            .HasMaxLength(15);

            Property(s => s.WorkCenter)
            .IsRequired()
            .HasMaxLength(15);

            Property(s => s.BatchNo)
            .IsOptional()
            .HasMaxLength(12);


            Property(s => s.WorkOrder)
            .IsRequired()
            .HasMaxLength(12)
            .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                new IndexAnnotation(new IndexAttribute("IX_WorkOrderOpMach", 1) { IsUnique = true }));

            Property(s => s.Operation)
            .IsRequired()
            .HasMaxLength(4)
            .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                new IndexAnnotation(new IndexAttribute("IX_WorkOrderOpMach", 2) { IsUnique = true }));

            Property(s => s.Machine)
            .IsRequired()
            .HasMaxLength(12)
            .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                new IndexAnnotation(new IndexAttribute("IX_WorkOrderOpMach", 3) { IsUnique = true }));


            Property(s => s.Component)
            .IsRequired()
            .HasMaxLength(40);

            Property(s => s.PlannedQty)
            .IsRequired();

            Property(s => s.PlannedSetupTime)
            .IsRequired();

            Property(s => s.Status)
            .IsRequired();

            Property(s => s.UOM)
            .IsRequired()
            .HasMaxLength(5);
        }
    }
}
