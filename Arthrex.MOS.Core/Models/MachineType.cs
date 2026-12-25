using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arthrex.MOS.Core.Models
{
    public class MachineType : Entity
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public virtual ICollection<Machine> Machines { get; set; }
    }
}
