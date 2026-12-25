using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arthrex.MOS.Core.Models
{
    public class Parameter : Entity
    {
        public string Name { get; set; }

        public double LCL { get; set; }

        public double UCL { get; set; }

        public double Nominal { get; set; }

        public string UOM { get; set; }

        public long EquipmentId { get; set; }
        public virtual Machine Equipment { get; set; }
    }
}
