using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arthrex.MOS.Core.Models
{
    public class JobEvent : Entity
    {
        public string Operator { get; set; }

        public DateTime EventStartTime { get; set; }

        public DateTime? EventStopTime { get; set; }

        public int? Value { get; set; }

        public string ReasonCode { get; set; }

        public string Comment { get; set; }

        public long JobSetupId { get; set; }
        public virtual JobSetup JobSetup { get; set; }

        public long JobEventTypeId { get; set; }
        public virtual JobEventType JobEventType { get; set; }
    }
}
