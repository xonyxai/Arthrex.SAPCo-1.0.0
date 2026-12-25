using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Arthrex.MOS.Core.Models;

namespace Arthrex.MOS.Data.Mapping
{
    public class DefectMap : EntityTypeConfiguration<Defect>
    {
        public DefectMap()
        {
            Property(s => s.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Property(s => s.DefectTypeId).IsRequired();
            HasRequired(e => e.DefectType)
                .WithMany(d => d.Defects)
                .HasForeignKey(e => e.DefectTypeId);

            Property(s => s.Code)
                .IsRequired()
                .HasMaxLength(5)
                .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                    new IndexAnnotation(new IndexAttribute("IX_Code", 1) { IsUnique = false }));


            Property(s => s.Description)
                .IsRequired()
                .HasMaxLength(128)
                .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                new IndexAnnotation(new IndexAttribute("IX_Description", 1) { IsUnique = true }));
        }
    }
}
