using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Arthrex.MOS.Core.Models;

namespace Arthrex.MOS.Data.Mapping
{
    public class ParameterMap : EntityTypeConfiguration<Parameter>
    {
        public ParameterMap()
        {
            Property(s => s.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Property(s => s.EquipmentId).IsRequired();
            HasRequired(e => e.Equipment)
                .WithMany(d => d.Parameters)
                .HasForeignKey(e => e.EquipmentId);

            Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(25);

            Property(s => s.Nominal)
            .IsOptional();

            Property(s => s.LCL)
              .IsRequired();

            Property(s => s.Nominal)
                .IsRequired();

            Property(s => s.UOM)
              .HasMaxLength(5);
        }
    }
}
