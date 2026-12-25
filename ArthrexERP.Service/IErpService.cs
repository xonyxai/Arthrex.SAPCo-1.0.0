using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using Arthrex.MOS.Core.Models;
using wcfSAPConnectorLib;
using Enums = ArthrexERP.Core.Enums;


namespace ArthrexERP.ConfirmationService
{
    [ServiceContract]
    public interface IErpService
    {
        [OperationContract]
        string[] About();

        #region SAP Integrations ......................................................................

        [OperationContract]
        WorkOrderDetailSerializer GetWorkOrderDetail(string workOrderId, string operation);

        [OperationContract]
        string GetComputerNameByIp(string ipAddress);

        #endregion

        #region SapRfc ................................................................................

        [OperationContract]
        void ProcessConfirmationTickets();

        [OperationContract]
        Task<SapConfirmationResult> ProcessConfirmationTicket(Confirmation confirmation);

        [OperationContract]
        Task<SapConfirmationResult> CancelConfirmation(string confirmationNumber, string confirmationCounter);

        [OperationContract]
        Task<SapGoodsMvmtResult> PostGoodsIssus(GoodsMvt_Header header, GoodsMvt_Item item, GM_Movement_Type mvType);

        [OperationContract]
        string[] GetReasonForVariances();

        [OperationContract]
        Task<ProductionOrderHeader> GetProductionOrderHeader(string aufnr);

        [OperationContract]
        Task<ProductionOrderDetail> GetProductionOrderDetail(string aufnr);
        
        [OperationContract]
        IEnumerable<ProductionOrderHeader> GetProdSchedule(string plantCode, string matnr);

        [OperationContract]
        Task<IEnumerable<BatchInfo>> GetStockStatusBatchInfoAsync(string plantCode, string matnr, string sloc);

        #endregion

        #region Confirmation Repository ...............................................................

        [OperationContract]
        long SaveConfirmation(Confirmation confirmation);

        [OperationContract]
        TimeTicketList GetTimeTicketByStats(Enums.ConfirmationStatus[] recStatus, string extSystem);

        [OperationContract]
        TimeTicketList GetConfirmations(string workorder, string operation, Enums.ConfirmationStatus[] recStatus, Enums.ConfirmationType[] confirmationType, string extSystem);

        [OperationContract]
        Confirmation GetConfirmationById(long id);

        #endregion

        #region Goods Movement Repository .............................................................

        [OperationContract]
        Task<IEnumerable<GoodsMovement>> GetGoodsMovementsByConfirmationIdAsync(long confirmationId);

        [OperationContract]
        Task<IEnumerable<GoodsMovement>> GetGoodsMovementsByWorkOrderOpAsync(string workOrder, string operation);

        [OperationContract]
        void SaveGoodsMovement(GoodsMovement goodsMovement);

        #endregion

        #region Department Repository .................................................................

        [OperationContract]
        Task<Dictionary<string, string>> GetDepartmentDropdownListAsync(string plantCode);
        
        #endregion

        #region Machine Repository ....................................................................

        [OperationContract]
        Task<Machine> GetMachineByNameAsync(string workCenterCode, string machineName);

        [OperationContract]
        MachineInfo GetMachineWithDepartmentAsync(string machineName);
             

        #endregion

        #region ScrapReason Repository ................................................................

        [OperationContract]
        Task<Dictionary<string, string>> GetScrapReasonDropdownListAsync();

        #endregion

        #region DowntimeReason Repository .............................................................

        [OperationContract]
        Task<Dictionary<string, string>> GetDowntimeReasonDropdownListAsync();

        #endregion

        #region JobSetup Repository ...................................................................

        [OperationContract]
        Task<JobSetup> GetJobSetupByWorkOrderOpMachine(string workOrder, string operation, string machine);
        
        [OperationContract]
        void SaveJobSetup(JobSetup jobsetup);

        #endregion

        #region SetupType Repository ..................................................................

        [OperationContract]
        Task<Dictionary<string, string>> GetSetupTypeDropdownListAsync();

        #endregion

        #region JobEvent Repository ...................................................................

        [OperationContract]
        Task<List<JobEvent>> GetJobsEventsByWorkOrderOpAsync(string workOrder, string operation);

        [OperationContract]
        Task<List<JobEventInfo>> GetJobsEventsByJobSetupIdAsync(long id);

        [OperationContract]
        Task<bool> IsJobsSetupAvailableAsync(long id);

        [OperationContract]
        void SaveJobEvent(JobEvent jobEvent);

        #endregion

        #region JobEventType Repository ...............................................................

        [OperationContract]
        Task<JobEventType> GetJobEventTypeByCodeAync(string code);

        [OperationContract]
        Task<List<JobEventType>> GetJobEventTypesAync(string code);

        [OperationContract]
        Task<Dictionary<string, string>> GetJobEventTypesDropdownListAsync();

        [OperationContract]
        Task<JobEventType> GetJobEventTypeById(long id);

        #endregion

        #region Security Repository....................................................................

        [OperationContract]
        string[] GetUserById(string userId);

        [OperationContract]
        string[] ValidateADUser(string userId, string userPassword);

        [OperationContract]
        string[] GetADGroupList(string groupName);


        [OperationContract]
        string[] GetUserByEmployeeBadge(string badgeNumber);


        [OperationContract]
        string[] ValidateUserByBadge(string badgeNumber);

        #endregion


    }



    [DataContract]
    public class SapConfirmationResult
    { 
        [DataMember]
        public string ConfirmationNumber { get; set; }

        [DataMember]
        public string ConfirmationCounter { get; set; }

        [DataMember]
        public string BapiMessage { get; set; }

        [DataMember]
        public string BapiErrorDetail { get; set; }
    }

    [DataContract]
    public class SapGoodsMvmtResult
    {
        [DataMember]
        public string DocumentNumber { get; set; }

        [DataMember]
        public string BapiMessage { get; set; }

        [DataMember]
        public string BapiErrorDetail { get; set; }
    }

    [DataContract]
    public class TimeTicket
    {
        [DataMember]
        public long Id { get; set; }

        [DataMember]
        public Enums.ConfirmationStatus Status { get; set; }

        [DataMember]
        public string ExtSystem { get; set; }

        [DataMember]
        public Enums.ConfirmationType ConfirmationType  { get; set; }

        [DataMember]
        public bool BackFlush { get; set; }

        [DataMember]
        public string PlantCode { get; set; }

        [DataMember]
        public string WorkCenter { get; set; }

        [DataMember]
        public DateTime PostingDate { get; set; }

        [DataMember]
        public string ConfirmationNo { get; set; }

        [DataMember]
        public string ConfirmationCnt { get; set; }

        [DataMember]
        public int EmployeeCnt { get; set; }

        [DataMember]
        public string WorkOrder { get; set; }

        [DataMember]
        public string Operation { get; set; }

        [DataMember]
        public string PersonnelNo { get; set; }

        [DataMember]
        public decimal? Yield { get; set; }

        [DataMember]
        public decimal? Scrap { get; set; }

        [DataMember]
        public decimal? Rework { get; set; }

        [DataMember]
        public string ConfirmationUnits { get; set; }

        [DataMember]
        public string ScrapReasonCode { get; set; }

        [DataMember]
        public string ConfirmationTxt { get; set; }

        [DataMember]
        public string CreatedBy { get; set; }

        [DataMember]
        public bool Final_Conf { get; set; }

        [DataMember]
        public string BAPI_Error_Message { get; set; }
    }

    [CollectionDataContract]
    public class TimeTicketList : List<TimeTicket> { }


    [DataContract]
    public class WorkOrderDetailSerializer
    {
        // Work order header
        [DataMember]
        public string WorkOrderNumber { get; set; }

        [DataMember]
        public string MaterialNumber { get; set; }

        [DataMember]
        public string Batch { get; set; }

        [DataMember]
        public decimal TargetQty { get; set; }

        // Operation
        [DataMember]
        public string OpNumber { get; set; }

        [DataMember]
        public string OpShortText { get; set; }

        [DataMember]
        public string OpConfirmedQty { get; set; }

        [DataMember]
        public string OpStandardRuntime { get; set; }

        [DataMember]
        public string OpStandardCrewSize { get; set; }
        
        [DataMember]
        public string OpStandardLabor { get; set; }

        [DataMember]
        public string OpStandardMct { get; set; }
        

        [DataMember]
        public string OpStandardSetupTime { get; set; }
    }


    [CollectionDataContract] 
    public class MachineList : List<string> { }


    [DataContract]
    public class WorkCenterMachines
    { 
    
       [DataMember]
       public string WorkCenterName { get; set; }

       [DataMember]
       public string DepartmentName { get; set; }

       [DataMember]
       public MachineList Machines { get; set; }
    }


    [DataContract]
    public class MachineInfo
    {
        [DataMember]
        public long Id { get; set; }
        
        [DataMember]
        public string Code { get; set; }
        
        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public string Description { get; set; }

        [DataMember]
        public bool Casper { get; set; }

        [DataMember]
        public int Cavities { get; set; }

        [DataMember]
        public string Sap_EquipmentId { get; set; }

        [DataMember]
        public string Sap_MeasurePt { get; set; }

        [DataMember]
        public string DepartmentName { get; set; }
    }




    [DataContract]
    public class JobEventInfo
    { 
        [DataMember]
        public long Id { get; set; }

        [DataMember]
        public DateTime EventDateTime { get; set; }

        [DataMember]
         public string Operator { get; set; }

        [DataMember]
        public int? Value { get; set; }

        [DataMember]
        public string ReasonCode { get; set; }

        [DataMember]
        public string Comment { get; set; }

        [DataMember]
        public string EventCode { get; set; }

        [DataMember]
        public string EventDescription { get; set; }

        [DataMember]
        public string EventUOM { get; set; }
    }
}




