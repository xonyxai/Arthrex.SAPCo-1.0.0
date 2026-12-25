using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Arthrex.MOS.Core.Models;

namespace Arthrex.MOS.Data.Mapping
{

    public class DepartmentMap : EntityTypeConfiguration<Department>
    {
        public DepartmentMap()
        {
            Property(s => s.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Property(s => s.PlantId).IsRequired();
            HasRequired(e => e.Plant)
            .WithMany(d => d.Departments)
            .HasForeignKey(e => e.PlantId);

            Property(s => s.Code)
            .IsRequired()
            .HasMaxLength(8)
            .HasColumnAnnotation(IndexAnnotation.AnnotationName,
              new IndexAnnotation(new IndexAttribute("IX_Code", 1) { IsUnique = true }));

            Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(15)
            .HasColumnAnnotation(IndexAnnotation.AnnotationName,
              new IndexAnnotation(new IndexAttribute("IX_Name", 1) { IsUnique = true }));

        }
    }
}
