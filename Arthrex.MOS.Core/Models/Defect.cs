using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arthrex.MOS.Core.Models
{
    public class Defect : Entity
    {
        public string Code { get; set; }

        public string Description { get; set; }

        public long DefectTypeId { get; set; }
        public virtual DefectType DefectType { get; set; }

        public virtual ICollection<JobDefect> JobDefects { get; set; }
    }
}
