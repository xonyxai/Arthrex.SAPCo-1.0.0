using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arthrex.MOS.Core.Models
{
    public class Shift : Entity
    {
        public string Name { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public decimal ShiftLength { get; set; }

        public long DepartmentId { get; set; }
        public virtual Department Department { get; set; }
    }
}
