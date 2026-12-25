using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arthrex.MOS.Core.Models
{
    public class GoodsMovement : Entity
    {
        public string PlantCode { get; set; }

        public DateTime PostingDate { get; set; }

        public string WorkOrder { get; set; }

        public string Operation { get; set; }

        public string MvmtType { get; set; }

        public string Component { get; set; }

        public string BatchNo { get; set; }

        public double EntryQuantity { get; set; }

        public string UOM { get; set; }

        public string StorageLocation { get; set; }

        public string MaterialDoc { get; set; }

        public string ReservationNo { get; set; }

        public string ReservationPos { get; set; }

        public string BAPI_Error_Message { get; set; }

        public string StorageType { get; set; }
        public string StorageBin { get; set; }

        public long ConfirmationId { get; set; }

        public virtual Confirmation Confirmation { get; set; }
    }
}
