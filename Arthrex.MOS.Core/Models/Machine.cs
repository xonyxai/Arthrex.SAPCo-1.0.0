using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arthrex.MOS.Core.Models
{
    public class Machine : Entity
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool Casper { get; set; }

        public int Cavities { get; set; }

        public string Sap_EquipmentId { get; set; }

        public string Sap_MeasurePt { get; set; }


        public virtual ICollection<Parameter> Parameters { get; set; }

        public long DepartmentId { get; set; }
        public virtual Department Department { get; set; }

        public long EquipmentTypeId { get; set; }
        public virtual MachineType EquipmentType { get; set; }

        public string PhtPort { get; set; }

        //public string BadgeReader_MAC_Address { get; set; }
    }
}
