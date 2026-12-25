using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Arthrex.MOS.Core.Models;

namespace Arthrex.MOS.Data.Mapping
{
    public class DowntimeReasonMap : EntityTypeConfiguration<DowntimeReason>
    {
        public DowntimeReasonMap()
        {
            Property(s => s.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Property(s => s.DepartmentId).IsRequired();
            HasRequired(e => e.Department)
             .WithMany(d => d.DowntimeReasons)
             .HasForeignKey(e => e.DepartmentId);

            Property(s => s.Code)
            .IsRequired()
            .HasMaxLength(8)
            .HasColumnAnnotation(IndexAnnotation.AnnotationName,
               new IndexAnnotation(new IndexAttribute("IX_Code", 1) { IsUnique = true }));

            Property(s => s.DepartmentId)
                .IsRequired()
                .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                    new IndexAnnotation(new IndexAttribute("IX_Code", 2) { IsUnique = true }));

            Property(s => s.Description)
                .IsRequired()
                .HasMaxLength(25);


        }
    }
}
