using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Arthrex.MOS.Core.Models;

namespace Arthrex.MOS.Data.Mapping
{
    public class JobEventTypeMap : EntityTypeConfiguration<JobEventType>
    {
        public JobEventTypeMap()
        {
            Property(s => s.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Property(s => s.Code)
           .IsOptional()
           .HasMaxLength(5)
            .HasColumnAnnotation(IndexAnnotation.AnnotationName,
               new IndexAnnotation(new IndexAttribute("IX_Code", 1) { IsUnique = true }));

            Property(s => s.Description)
            .IsRequired()
            .HasMaxLength(25)
              .HasColumnAnnotation(IndexAnnotation.AnnotationName,
              new IndexAnnotation(new IndexAttribute("IX_Description", 1) { IsUnique = true }));

            Property(s => s.UOM)
            .IsOptional()
            .HasMaxLength(5);
        }
    }
}
