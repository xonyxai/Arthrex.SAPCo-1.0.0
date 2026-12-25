using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arthrex.MOS.Core.Models
{
    public class JobDefect : Entity
    {
        public string Operator { get; set; }

        public DateTime DefectDateTime { get; set; }

        public int Count { get; set; }

        public string Comment { get; set; }

        public long JobSetupId { get; set; }

        public virtual JobSetup JobSetup { get; set; }

        public long DefectId { get; set; }

        public virtual Defect Defect { get; set; }

    }
}
