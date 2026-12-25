using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Arthrex.MOS.Core.Models;

namespace Arthrex.MOS.Data.Mapping
{
    public class ShiftMap : EntityTypeConfiguration<Shift>
    {
        public ShiftMap()
        {
            Property(s => s.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Property(s => s.DepartmentId).IsRequired();
            HasRequired(e => e.Department)
                .WithMany(d => d.Shifts)
                .HasForeignKey(e => e.DepartmentId);

            Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                    new IndexAnnotation(new IndexAttribute("IX_Name", 1) { IsUnique = true }));

            Property(s => s.StartTime)
                .IsRequired()
                .HasPrecision(0);

            Property(s => s.EndTime)
                .IsRequired()
                .HasPrecision(0);

            Property(s => s.ShiftLength)
              .IsRequired();
        }
    }
}
