using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Internal;
using System.Runtime.Serialization;
using System.ServiceModel;

namespace wcfSAPConnectorLib
{
    [ServiceContract]
    public interface ISapRfcLib
    {


        [OperationContract]
        string HelloWorld();

        [OperationContract]
        string TransferPosting(GoodsMvt_Header header, GoodsMvt_Item item, GM_Movement_Type mvType);

        [OperationContract]
        string ReadTable();


        [OperationContract]
        string GoodsReciept(GoodsMvt_Header header, GoodsMvt_Item item, GM_Movement_Type mvType);

        [OperationContract]
        string[] GoodsIssue(GoodsMvt_Header header, GoodsMvt_Item item, GM_Movement_Type mvType);

        [OperationContract]
        IEnumerable<BatchInfo> GetStockStatusBatchInfo(string plantCode, string matnr, string sloc);

        [OperationContract]
        IEnumerable<StockStatus> GetStockStatusOverview(string plantCode, string matnr, string sloc);

        [OperationContract]
        IEnumerable<ProductionOrderHeader> GetProdSchedule(string plantCode, string matnr);

        [OperationContract]
        MaterialData GetMaterialDescription(string matnr);


        [OperationContract]
        ProductionOrderHeader GetProductionOrderHeader(string aufnr);

        [OperationContract]
        OrderOperationData GetOperationProcessingData(string aufnr, string vornr);

        [OperationContract]
        ProductionOrderDetail GetProductionOrderDetail(string aufnr);

        [OperationContract]
        string[] CanceConfirmation(string conifirmationNumber, string confirmationCounter);

        #region Stock Transport Order Methods ...........................................................................

        [OperationContract]
        string STOCreate(string createdBy, Order_Item[] items);

        [OperationContract]
        IEnumerable<PODetailData> STOGetOrderDetail(string ebeln);

        [OperationContract]
        string STOGoodsReceipt(GoodsMvt_Header header, GM_Movement_Type movementType, GoodsMvt_Item[] items);

        [OperationContract]
        string STOChange(string purchaseOrder, PODetailData[] orderItems);

        [OperationContract]
        StockStatusList GetStockSLocBin();

        [OperationContract]
        string CreateDeliveryFromSTO(string poNumber);

        [OperationContract]
        IEnumerable<OutboundDeliveryData> GetOutboundDeliveryInfo(string vgbel);

        [OperationContract]
        IEnumerable<StorageLocationData> GetStorageLocationData(string werks);

        [OperationContract]
        IEnumerable<StockTransportOrderData> GetStockTransportOrders(string ernam);

        [OperationContract]
        IEnumerable<StockTransportOrderItemData> GetStockTransportOrderItems(string ebeln);

        [OperationContract]
        IEnumerable<MaterialTransactionData> GetMaterialTransactions(string ebeln, string werks, GM_Movement_Type? bwart);

        [OperationContract]
        string GetRemainingDeliveryQty(string ebeln, string werks);

        [OperationContract]
        void GetWorkcenterFormulaCalc();

        #endregion



        [OperationContract]
        void GetDocument();

        [OperationContract]
        void GetDocumentList();

    }


         public class ActivityTT
         {
            public decimal? Activity { get; set; }

            public string UOM { get; set; } 
         }

        #region Import Structures ........................................................

        [DataContract]
        public class GoodsMvt_Header
        {
            [Description("Document date")]
            [DataMember]
            public DateTime bldat { get; set; }

            [Description("Posting Date")]
            [DataMember]
            public DateTime budat { get; set; }

            [Description("Document header text")]
            [DataMember]
            public string bktxt { get; set; }

            [Description("Reference Document number")]
            [DataMember]
            public string xblnr { get; set; }

            [Description("User name")]
            [DataMember]
            public string usname { get; set; }

        }

        [DataContract]
        public class GoodsMvt_Item
        {
            [Description("Material Number")]
            [DataMember]
            public string matnr { get; set; }

            [Description("Plant Code")]
            [DataMember]
            public string werks { get; set; }

            [Description("Storage Location Orgin")]
            [DataMember]
            public string lgort_orgin { get; set; }

            [Description("Storage Location Destination")]
            [DataMember]
            public string lgort_dest { get; set; }

            [Description("Batch Number")]
            [DataMember]
            public string charg { get; set; }

            [Description("Quantity in unit of entry")]
            [DataMember]
            public string erfmg { get; set; }

            [Description("Unit of entry")]
            [DataMember]
            public string erfme { get; set; }

            [Description("Stock Type")]
            [DataMember]
            public string insmk { get; set; }

            [Description("Special Stock indicator.")]
            [DataMember]
            public string sobkz { get; set; }

            [Description("Vendor account number. When moving consginment inventory")]
            [DataMember]
            public string lifnr { get; set; }

            [Description("Movement indicator")]
            [DataMember]
            public string kzbew { get; set; }

            [Description("Order number")]
            [DataMember]
            public string aufnr { get; set; }

            [Description("Order number Item")]
            [DataMember]
            public string ebelp { get; set; }

            [Description("Number of reservation / dependent requirements")]
            [DataMember]
            public string rsnum { get; set; }

            [Description("Item number of reservation / dependent requirements")]
            [DataMember]
            public string rspos { get; set; }

            [Description("Shelf Life Expiration Date")]
            [DataMember]
            public string sled { get; set; }


            [Description("Receiving Material")]
            [DataMember]
            public string umat { get; set; }

            [Description("Receiving Plant")]
            [DataMember]
            public string umwrk { get; set; }

            [Description("Receiving Stor. Loc")]
            [DataMember]
            public string umlgo { get; set; }


            [Description("Receiving Batch")]
            [DataMember]
            public string umcha { get; set; }


            [Description("Delivery Number")]
            [DataMember]
            public string deliv_numb { get; set; }


            [Description("Delivery Item")]
            [DataMember]
            public string deliv_item { get; set; }

            [Description("'X' (If NO further GR is to be allowed)")]
            [DataMember]
            public string no_more_gr { get; set; }

        }

        [DataContract]
        public class Order_Item
        {

            [Description("Material Number")]
            [DataMember]
            public string Material { get; set; }

            [Description("Order Quantity")]
            [DataMember]
            public string Quantity { get; set; }

            [Description("Storage Location")]
            [DataMember]
            public string StoreLoc { get; set; }

            [Description("Delivery Date")]
            [DataMember]
            public string DeliveryDate { get; set; }

        }

    #endregion

        [DataContract]
        public class StockStatusData
        {
            [Description("Material Number")]
            [DataMember]
            public string Material { get; set; }

            [Description("Batch Number")]
            [DataMember]
            public string Batch { get; set; }

            [Description("Storage Location")]
            [DataMember]
            public string StorageLoc { get; set; }

            [Description("Bin")]
            [DataMember]
            public string Bin { get; set; }

            [Description("Available Stock")]
            [DataMember]
            public string AvailableStock { get; set; }

            [Description("UOM")]
            [DataMember]
            public string Uom { get; set; }
    }

        [CollectionDataContract]
        public class StockStatusList : List<StockStatusData> { }


    #region Export Structures ...........................................................

    [DataContract]
        public class BatchInfo
        {
            [Description("Material Number")]
            [DataMember]
            public string Matnr { get; set; }

            [Description("Plant")]
            [DataMember]
            public string Werks { get; set; }

            [Description("Storage Location")]
            [DataMember]
            public string Lgort { get; set; }

            [Description("Batch Number")]
            [DataMember]
            public string Charg { get; set; }

            [Description("Quantity")]
            [DataMember]
            public string Clabs { get; set; }
        }

        [DataContract]
        public enum GM_Movement_Type
        {
            [Description("Goods receipt for purchase/production order")]
            [EnumMember]
            MT101 = 101,

            [Description("Goods receipt for purchase/production order reversal")]
            [EnumMember]
            MT102 = 102,

            [Description("Goods issue for a cost center")]
            MT201 = 201,

            [Description("Transfer posting quality inspection to unrestricted")]
            [EnumMember]
            MT321 = 321,

            [Description("Transfer posting quality inspection to unrestricted")]
            [EnumMember]
            MT322 = 322,


            [Description("Receipt w/o purchase order")]
            [EnumMember]
            MT501 = 501,

            [Description("Transfer posting plant to plant, one step")]
            [EnumMember]
            MT301 = 301,

            [Description("Goods issue for an order")]
            [EnumMember]
            MT261 = 261,

            [Description("Goods issue for an order reversal")]
            [EnumMember]
            MT262 = 262,

            [Description("Transfer of storage location to storage location in one-step")]
            [EnumMember]
            MT311 = 311,

            [Description("Transfer posting plant to plant – remove from storage")]
            [EnumMember]
            MT303 = 303,

            [Description("Transfer posting plant to plant – remove from storage – reversal")]
            [EnumMember]
            MT304 = 304,

            [Description("Transfer posting plant to plant – place in storage")]
            [EnumMember]
            MT305 = 305,

            [Description("Transfer posting plant to plant – place in storage – reversal")]
            [EnumMember]
            MT306 = 306,

            [Description("Transfer posting consignment to own")]
            [EnumMember]
            MT411 = 411,

            [Description("Stock Transport Order")]
            [EnumMember]
            MT641 = 641
        }

        [DataContract]
        public class OutboundDeliveryData
        {
            [Description("Delivery Number")]
            [DataMember]
            public string Vbeln { get; set; }

            [Description("Position Number")]
            [DataMember]
            public string Posnr { get; set; }

            [Description("Created By")]
            [DataMember]
            public string Ernam { get; set; }

            [Description("Date Created")]
            [DataMember]
            public string Erdat { get; set; }

            [Description("Time Created")]
            [DataMember]
            public string Erzet { get; set; }

            [Description("Ship Date")]
            [DataMember]
            public string Mbdat { get; set; }

            [Description("Material Number")]
            [DataMember]
            public string Matnr { get; set; }

            [Description("Material Description")]
            [DataMember]
            public string Arktx { get; set; }


            [Description("Shipping Plant")]
            [DataMember]
            public string Werks { get; set; }

            [Description("Receiving Location")]
            [DataMember]
            public string Lgort { get; set; }

            [Description("Quantity")]
            [DataMember]
            public string Lgmng { get; set; }

            [Description("Remaining Quantity")]
            [DataMember]
            public string Menge { get; set; }


            [Description("Net Price")]
            [DataMember]
            public string Netpr { get; set; }

            [Description("Shelf Life Expiration Date")]
            [DataMember]
            public string Vfdat { get; set; }

            [Description("Batch Number")]
            [DataMember]
            public string Charg { get; set; }

        }

        [DataContract]
        public class MaterialTransactionData
        {

            [Description("Material Document Number")]
            [DataMember]
            public string Mblnr { get; set; }

            [Description("PO Number")]
            [DataMember]
            public string Ebeln { get; set; }

            [Description("Material Document Year")]
            [DataMember]
            public string Mjahr { get; set; }

            [Description("Movement Type")]
            [DataMember]
            public string Bwart { get; set; }


            [Description("Material Number")]
            [DataMember]
            public string Matnr { get; set; }

            [Description("Plant")]
            [DataMember]
            public string Werks { get; set; }

            [Description("Storage Location")]
            [DataMember]
            public string Lgort { get; set; }

            [Description("Batch")]
            [DataMember]
            public string Charg { get; set; }

            [Description("Quantity")]
            [DataMember]
            public string Menge { get; set; }

            [Description("Unit of Measure")]
            [DataMember]
            public string Meins { get; set; }

        }

        [DataContract]
        public class PODetailData
        {

            [Description("PO Number")]
            [DataMember]
            public string Ebeln { get; set; }

            [Description("PO Item Number")]
            [DataMember]
            public string Ebelp { get; set; }

            [Description("Plant")]
            [DataMember]
            public string Werks { get; set; }

            [Description("Storage Location")]
            [DataMember]
            public string Lgort { get; set; }

            [Description("Material Number")]
            [DataMember]
            public string Matnr { get; set; }

            [Description("Order Quanitity")]
            [DataMember]
            public string Menge { get; set; }

            [Description("Quantity UOM")]
            [DataMember]
            public string Meins { get; set; }

        }

        [DataContract]
        public class MaterialData
        {
            [Description("Material Number")]
            [DataMember]
            public string Matnr { get; set; }

            [Description("Material Description")]
            [DataMember]
            public string Maktx { get; set; }

            [Description("Material Group")]
            [DataMember]
            public string Matkl { get; set; }

            [Description("Material Type")]
            [DataMember]
            public string Mtart { get; set; }
        }


        [DataContract]
        public class MaterialConfiguration
        {
            [Description("Material Number")]
            [DataMember]
            public string Matnr { get; set; }

            [Description("ABC Indicator")]
            [DataMember]
            public string Maabc { get; set; }

            [Description("Minimum Lot Size")]
            [DataMember]
            public string Bstmi { get; set; }

            [Description("Maximum Lot Size")]
            [DataMember]
            public string Bstma { get; set; }

            [Description("Rounding Value")]
            [DataMember]
            public string Bstrf { get; set; }

            [Description("Over Delivery Tolerance")]
            [DataMember]
            public string Ueeto { get; set; }
        }


        [DataContract]
        public class StockStatus
        {
            [Description("Material Number")]
            [DataMember]
            public string Material { get; set; }

            [Description("Plant")]
            [DataMember]
            public string Plant { get; set; }

            [Description("Storage Location")]
            [DataMember]
            public string Sloc { get; set; }

            [Description("Stock Qty")]
            [DataMember]
            public string StockQty { get; set; }

        }

        [DataContract]
        public class ReasonVariance
        {
            [Description("Cause")]
            [DataMember]
            public string Reason { get; set; }

            [Description("Description")]
            [DataMember]
            public string Description { get; set; }

        }




        [DataContract]
        public class Component
        {
            [DataMember]
            [Description("Operation/Activity Number")]
            public string OPER { get; set; }

            [DataMember] 
            [Description("Material Number")]
            public string MATNR { get; set; }

            [DataMember]
            [Description("Material Description")]
            public string MAKTX { get; set; }

            [DataMember]
            [Description("Quantity in Unit of Entry")]
            public double ENTRY_QUANTITY { get; set; }

            [DataMember]
            [Description("Base Unit of Measure")]
            public string BASE_UOM { get; set; }

            [DataMember]
            [Description("Storage Location")]
            public string STORAGE_LOCATION { get; set; }

            [DataMember]
            [Description("Indicator: Backflush")]
            public string BACKFLUSH { get; set; }

            [DataMember]
            [Description("Requirement Quantity")]
            public double REQ_QUAN { get; set; }

            [DataMember]
            [Description("Reservation Number")]
            public string RSNUM { get; set; }

            [DataMember]
            [Description("Reservation Position")]
            public string RSPOS { get; set; }

            [DataMember]
            [Description("Special Stock Indicator")]
            public string SOBKZ { get; set; }

            [DataMember]
            [Description("Batch Number")]
            public string BATCH { get; set; }
        }


        
            [DataContract]
        public class Operation
        {
            [DataMember]
            [Description("Routing number of operations in the order")]
            public string Routing_No { get; set; }

            [DataMember]
            [Description("General counter for order")]
            public string Counter { get; set; }

            [DataMember]
            [Description("Sequence")]
            public string Sequence_No { get; set; }

            [DataMember]
            [Description("Completion confirmation number for the operation")]
            public string Conf_No { get; set; }

            [DataMember]
            [Description("Operation/Activity Number")]
            public string Operation_No { get; set; }


            [DataMember]
            [Description("Operation short text")]
            public string Description { get; set; }


            [DataMember]
            [Description("Unit of measure for activity")]
            public string Unit { get; set; }


            [DataMember]
            [Description("Operation Quantity")]
            public string Quantity { get; set; }

            [DataMember]
            [Description("Operation scrap")]
            public string Scrap { get; set; }


            [DataMember]
            [Description("Work center")]
            public string Work_Center { get; set; }


            [DataMember]
            [Description("Work center description")]
            public string Work_Center_Text { get; set; }

    }


        [DataContract]
        public class ProductionOrderHeader
        {

            [DataMember]
            [Description("Production Order")]
            public string AUFNR { get; set; }

            [DataMember]
            [Description("Plant Code")]
            public string WERKS { get; set; }

            [DataMember]
            [Description("Material Number")]
            public string PLNBEZ { get; set; }

            [DataMember]
            [Description("Planned Qty")]
            public string GAMNG { get; set; }

            [DataMember]
            [Description("UOM")]
            public string GMEIN { get; set; }

            [DataMember]
            [Description("Start Date")]
            public DateTime GSTRP { get; set; }

            [DataMember]
            [Description("Finish Date")]
            public DateTime GLTRP { get; set; }

            [DataMember]
            [Description("Confirmed Qty")]
            public string IGMNG { get; set; }
        }

        [DataContract]
        public class ProductionOrderDetail
        {
            [DataMember]
            [Description("Plant Code")]
            public string WERKS { get; set; }

            [DataMember]
            [Description("Production Order")]
            public string AUFNR { get; set; }

            [DataMember]
            [Description("Production Order Type")]
            public string AUFART { get; set; }

            [DataMember]
            [Description("Material Number")]
            public string PLNBEZ { get; set; }

            [DataMember]
            [Description("Material Description")]
            public string MATXT { get; set; }

            [DataMember]
            [Description("Batch Number")]
            public string CHARG { get; set; }

            [DataMember]
            [Description("Storage Location")]
            public string LGORT { get; set; }

            [DataMember]
            [Description("Planned Qty")]
            public string GAMNG { get; set; }

            [DataMember]
            [Description("UOM")]
            public string GMEIN { get; set; }

            [DataMember]
            [Description("Start Date")]
            public string GSTRP { get; set; }

            [DataMember]
            [Description("Finish Date")]
            public string GLTRP { get; set; }

            [DataMember]
            [Description("Confirmed Qty")]
            public string IGMNG { get; set; }

            
            [DataMember]
            public CompList ComponentList { get; set; }

            [DataMember]
            public OpList OperationList { get; set; }

        }
    
        [CollectionDataContract]
        public class CompList : List<Component> { }

        [CollectionDataContract]
        public class OpList : List<Operation> { }


        [DataContract]
        public class StorageLocationData
        {
            [DataMember]
            [Description("Storage Location Code")]
            public string Lgort { get; set; }

            [DataMember]
            [Description("Storage Description")]
            public string Lgobe { get; set; }

            [DataMember]
            [Description("Freeze Block")]
            public string Xbufx { get; set; }

        }

        [DataContract]
        public class StockTransportOrderData
        {
            [DataMember]
            [Description("Order Number")]
            public string ebeln { get; set; }

            [DataMember]
            [Description("Creation Date")]
            public string aedat { get; set; }

            [DataMember]
            [Description("Expected Delivery Date")]
            public string bedat { get; set; }

            [DataMember]
            [Description("Created By")]
            public string ernam { get; set; }
        }

        [DataContract]
        public class StockTransportOrderItemData
        {
            [DataMember]
            [Description("Line Item Number")]
            public string ebelp { get; set; }

            [DataMember]
            [Description("Material Number")]
            public string matnr { get; set; }

            [DataMember]
            [Description("Material Description")]
            public string txz01 { get; set; }

            [DataMember]
            [Description("Order Quantity")]
            public string menge { get; set; }

            [DataMember]
            [Description("Unit of measure")]
            public string meins { get; set; }

            [DataMember]
            [Description("Destination Storage Location")]
            public string lgort { get; set; }

            [DataMember]
            [Description("Delivery Complete Flag")]
            public string elikz { get; set; }

            [DataMember]
            [Description("Net Price")]
            public string netpr { get; set; }

        }


        [DataContract]
        public class OrderOperationData
        {
            [DataMember]
            [Description("Material Number")]
            public string Matnr { get; set; }

            [DataMember]
            [Description("Plant Code")]
            public string Werks { get; set; }

            [DataMember]
            [Description("Work Center")]
            public string Arbpl { get; set; }

            [DataMember]
            [Description("Operation Processing Time")]
            public string Bearz { get; set; }

            [DataMember]
            [Description("Operation Processing Time UOM")]
            public string Beaze { get; set; }
        }

        #endregion
    }


