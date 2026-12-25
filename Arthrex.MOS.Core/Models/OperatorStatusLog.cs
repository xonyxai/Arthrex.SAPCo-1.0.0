using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arthrex.MOS.Core.Models
{
    public class OperatorStatusLog: Entity
    {
        public DateTime LoginDate { get; set; }
        public DateTime? LogoutDate { get; set; }
        public string User { get; set; }
        public string Status { get; set; }
        public string WorkOrder { get; set; }
        public string MachineID { get; set; }
    }
}
