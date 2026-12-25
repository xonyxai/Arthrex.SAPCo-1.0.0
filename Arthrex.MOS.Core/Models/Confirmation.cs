using System;
using System.Collections.Generic;

namespace Arthrex.MOS.Core.Models
{
    public class Confirmation : Entity
    {

        public Enums.ConfirmationStatus Status { get; set; }

        public Enums.ConfirmationType ConfirmationType { get; set; }

        public bool Backflush { get; set; }

        public string PlantCode { get; set; }

        public string WorkCenter { get; set; }

        public DateTime PostingDate { get; set; }

        public string ConfirmationNo { get; set; }

        public string ConfirmationCnt { get; set; }

        public int? EmployeeCnt { get; set; }

        public string WorkOrder { get; set; }

        public string Operation { get; set; }

        public string BatchNumber { get; set; }

        public string Component { get; set; }

        public string UserName { get; set; }

        public decimal? Yield { get; set; }

        public decimal? Scrap { get; set; }

        public decimal? Rework { get; set; }

        public string ConfirmationUnits { get; set; }

        public string ScrapReasonCode { get; set; }

        public string ConfirmationTxt { get; set; }

        public string CreatedBy { get; set; }

        public bool Final_Conf { get; set; }

        public string BAPI_Error_Message { get; set; }

        public virtual ICollection<GoodsMovement> GoodMovements { get; set; }
    }
}
