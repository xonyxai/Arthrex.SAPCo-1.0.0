using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Arthrex.MOS.Core.Models;

namespace Arthrex.MOS.Data.Mapping
{
    public class JobEventMap : EntityTypeConfiguration<JobEvent>
    {
        public JobEventMap()
        {
            Property(s => s.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Property(s => s.JobSetupId).IsRequired();
            HasRequired(e => e.JobSetup)
                .WithMany(d => d.JobEvents)
                .HasForeignKey(e => e.JobSetupId);

            Property(s => s.JobEventTypeId).IsRequired();
            HasRequired(e => e.JobEventType)
                .WithMany(d => d.JobEvents)
                .HasForeignKey(e => e.JobEventTypeId);

            Property(s => s.Operator)
             .IsRequired()
             .HasMaxLength(15);

            Property(s => s.EventStartTime)
            .IsRequired()
            .HasColumnType("datetime2")
            .HasPrecision(0)
            .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                new IndexAnnotation(new IndexAttribute("IX_StartEventTime", 1) { IsUnique = false }));


            Property(s => s.EventStopTime)
                .IsOptional()
                .HasColumnType("datetime2")
                .HasPrecision(0)
                .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                    new IndexAnnotation(new IndexAttribute("IX_StopEventTime", 1) { IsUnique = false }));

            Property(s => s.Value)
             .IsOptional();

            Property(s => s.ReasonCode)
            .IsOptional()
            .HasMaxLength(8)
            .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                new IndexAnnotation(new IndexAttribute("IX_ReasonCode", 1) { IsUnique = false }));

            Property(s => s.Comment)
            .IsOptional()
            .HasMaxLength(255);

        }
    }
}
