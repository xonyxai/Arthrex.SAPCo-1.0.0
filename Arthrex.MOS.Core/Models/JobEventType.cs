using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arthrex.MOS.Core.Models
{
    public class JobEventType : Entity
    {
        public string Code { get; set; }
        public string Description { get; set; }
        public string UOM { get; set; }

        public virtual ICollection<JobEvent> JobEvents { get; set; }
    }
}
