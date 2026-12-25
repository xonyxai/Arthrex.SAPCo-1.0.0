using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arthrex.MOS.Core.Models
{
    public class JobSetup : Entity
    {
        public DateTime CreateDate { get; set; }

        public string PlantCode { get; set; }

        public string Department { get; set; }

        public string WorkCenter { get; set; }

        public string Machine { get; set; }

        public string WorkOrder { get; set; }

        public string BatchNo { get; set; }

        public string Operation { get; set; }

        public string Component { get; set; }

        public double PlannedQty { get; set; }

        public double PlannedSetupTime { get; set; }

        public string UOM { get; set; }

        public Enums.JobSetupStatus Status { get; set; }

        public virtual ICollection<JobEvent> JobEvents { get; set; }

         public virtual ICollection<JobDefect> JobDefects { get; set; }

    }
}
