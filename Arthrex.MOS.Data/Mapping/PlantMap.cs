using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Arthrex.MOS.Core.Models;


namespace Arthrex.MOS.Data.Mapping
{
    public class PlantMap : EntityTypeConfiguration<Plant>
    {
        public PlantMap()
        {
            Property(s => s.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Property(s => s.Code)
            .IsRequired()
            .HasMaxLength(8)
            .HasColumnAnnotation(IndexAnnotation.AnnotationName,
              new IndexAnnotation(new IndexAttribute("IX_Code", 1) { IsUnique = true }));

            Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(25)
            .HasColumnAnnotation(IndexAnnotation.AnnotationName,
              new IndexAnnotation(new IndexAttribute("IX_Name", 1) { IsUnique = true }));

            Property(s => s.Site)
            .IsOptional()
            .HasMaxLength(25);
        }
    }
}
