using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Arthrex.MOS.Core.Models;


namespace Arthrex.MOS.Data.Mapping
{
    public class ConfirmationMap : EntityTypeConfiguration<Confirmation>
    {
        public ConfirmationMap()
        {

            Property(s => s.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Property(s => s.Status)
             .IsRequired()
             .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                new IndexAnnotation(new IndexAttribute("IX_Status", 1) { IsUnique = false }));

            Property(s => s.ConfirmationType)
             .IsRequired()
             .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                new IndexAnnotation(new IndexAttribute("IX_ConfirmationType", 1) { IsUnique = false }));

            Property(s => s.Backflush)
             .IsRequired();

            Property(s => s.PlantCode)
             .IsRequired()
             .HasMaxLength(4);

            Property(s => s.WorkCenter)
             .IsRequired()
             .HasMaxLength(15);

            Property(s => s.PostingDate)
               .IsRequired()
               .HasColumnType("datetime2")
               .HasPrecision(0)
               .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                 new IndexAnnotation(new IndexAttribute("IX_PostDatetime", 1) { IsUnique = false }));

            Property(s => s.ConfirmationNo)
                .HasMaxLength(10)
                .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                  new IndexAnnotation(new IndexAttribute("IX_ConfirmationNo", 1) { IsUnique = false }));

            Property(s => s.ConfirmationCnt)
               .HasMaxLength(20);

            Property(s => s.EmployeeCnt)
               .IsRequired();

            Property(s => s.WorkOrder)
                .IsRequired()
                .HasMaxLength(12)
                .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                   new IndexAnnotation(new IndexAttribute("IX_WorkOrder", 1) { IsUnique = false }));

            Property(s => s.Operation)
             .IsRequired()
             .HasMaxLength(4);

            Property(s => s.BatchNumber)
              .IsOptional()
              .HasMaxLength(10);

            Property(s => s.Component)
           .IsRequired()
           .HasMaxLength(40);

            Property(s => s.UserName)
                .HasMaxLength(35);

            Property(s => s.Yield)
               .HasPrecision(13, 3);

            Property(s => s.Scrap)
                .HasPrecision(13, 3);

            Property(s => s.Rework)
                .HasPrecision(13, 3);

            Property(s => s.ConfirmationUnits)
             .IsRequired()
             .HasMaxLength(4);

            Property(s => s.ScrapReasonCode)
                 .HasMaxLength(4);

            Property(s => s.ConfirmationTxt)
                .HasMaxLength(40);

            Property(s => s.CreatedBy)
                .HasMaxLength(12);

            Property(s => s.Final_Conf)
                 .IsRequired();

            Property(s => s.BAPI_Error_Message)
                     .HasMaxLength(220);

            
        }

    }
}
