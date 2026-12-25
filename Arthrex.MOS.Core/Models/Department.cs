using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arthrex.MOS.Core.Models
{
    public class Department : Entity
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public virtual ICollection<DowntimeReason> DowntimeReasons { get; set; }

        public virtual ICollection<Machine> Machines { get; set; }

        public virtual ICollection<Shift> Shifts { get; set; }

        public virtual ICollection<ScrapReason> ScrapReasons { get; set; }

        public long PlantId { get; set; }
        public virtual Plant Plant { get; set; }
    }
}
