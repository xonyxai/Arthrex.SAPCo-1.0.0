using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arthrex.MOS.Core.Models
{
    public class DowntimeReason : Entity
    {
        public string Code { get; set; }

        public string Description { get; set; }

        public long DepartmentId { get; set; }
        public virtual Department Department { get; set; }
    }
}
