using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Arthrex.MOS.Core.Models;

namespace Arthrex.MOS.Data.Mapping
{
    public class JobDefectMap : EntityTypeConfiguration<JobDefect>
    {
        public JobDefectMap() 
        {
            Property(s => s.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Property(s => s.JobSetupId).IsRequired();
            HasRequired(e => e.JobSetup)
                .WithMany(d => d.JobDefects)
                .HasForeignKey(e => e.JobSetupId);

            Property(s => s.DefectId).IsRequired();
            HasRequired(e => e.Defect)
                .WithMany(d => d.JobDefects)
                .HasForeignKey(e => e.DefectId);

            Property(s => s.Operator)
                .IsRequired()
                .HasMaxLength(15);

            Property(s => s.DefectDateTime)
                .IsRequired()
                .HasColumnType("datetime")
                .HasPrecision(0)
                .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                new IndexAnnotation(new IndexAttribute("IX_StartEventTime", 1) { IsUnique = false }));

            Property(s => s.Count)
                .IsRequired();

            Property(s => s.Comment)
                .HasMaxLength(255)
                .IsOptional();
               
        }

    }
}
