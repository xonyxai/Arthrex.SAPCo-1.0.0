using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Arthrex.MOS.Core.Models;

namespace Arthrex.MOS.Data.Mapping
{
    internal class OperatorStatusLogMap: EntityTypeConfiguration<OperatorStatusLog>
    {
        public OperatorStatusLogMap()
        {
            Property(s => s.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            
            Property(s => s.LoginDate)
                .IsRequired()
                .HasColumnType("datetime2")
                .HasPrecision(0)
                .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                    new IndexAnnotation(new IndexAttribute("IX_LoginDate", 1) { IsUnique = false }));

            Property(s => s.LogoutDate)
                .IsOptional()
                .HasColumnType("datetime2")
                .HasPrecision(0)
                .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                    new IndexAnnotation(new IndexAttribute("IX_LogoutDate", 1) { IsUnique = false }));

            Property(s => s.User)
                .IsRequired()
                .HasMaxLength(35);

            Property(s => s.Status)
                .IsRequired();

            Property(s => s.MachineID)
                .IsRequired();

            Property(s => s.WorkOrder)
                .IsOptional()
                .HasMaxLength(12)
                .HasColumnAnnotation(IndexAnnotation.AnnotationName,
                    new IndexAnnotation(new IndexAttribute("IX_WorkOrder", 1) { IsUnique = false })); 
            
        }
    }
}
