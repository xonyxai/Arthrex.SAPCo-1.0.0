using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Arthrex.MOS.Core.Models;

namespace Arthrex.MOS.Data.Mapping
{
    public class GoodsMovementMap : EntityTypeConfiguration<GoodsMovement>
    {
        public GoodsMovementMap()
        {
            Property(s => s.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Property(s => s.ConfirmationId).IsRequired();
            HasRequired(e => e.Confirmation)
                .WithMany(d => d.GoodMovements)
                .HasForeignKey(e => e.ConfirmationId);

            Property(s => s.PlantCode)
             .IsRequired()
             .HasMaxLength(4);

            Property(s => s.PostingDate)
             .IsRequired()
             .HasColumnType("datetime2")
             .HasPrecision(0)
             .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                 new IndexAnnotation(new IndexAttribute("IX_PostingDate", 1) { IsUnique = false }));

            Property(s => s.WorkOrder)
            .IsRequired()
            .HasMaxLength(12);

            Property(s => s.Operation)
            .IsRequired()
            .HasMaxLength(4);

            Property(s => s.MvmtType)
            .IsRequired()
            .HasMaxLength(3);

            Property(s => s.Component)
            .IsRequired()
            .HasMaxLength(40);

            Property(s => s.BatchNo)
            .IsOptional()
            .HasMaxLength(12);

            Property(s => s.EntryQuantity)
            .IsRequired();

            Property(s => s.UOM)
            .IsRequired()
            .HasMaxLength(3);

            Property(s => s.StorageLocation)
             .IsRequired()
             .HasMaxLength(16);

            Property(s => s.MaterialDoc)
            .IsOptional()
            .HasMaxLength(10);

            Property(s => s.ReservationNo)
            .IsRequired()
            .HasMaxLength(10);

            Property(s => s.ReservationPos)
            .IsRequired()
            .HasMaxLength(4);

            Property(s => s.BAPI_Error_Message)
            .HasMaxLength(220);

            Property(s => s.StorageType)
                .HasMaxLength(8);

            Property(s => s.StorageBin)
                .HasMaxLength(12);
        }
    }
}
