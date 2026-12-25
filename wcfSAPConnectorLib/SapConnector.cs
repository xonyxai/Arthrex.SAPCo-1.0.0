// --------------------------------------------------------------------------------------------------------------------
// <copyright file="wcfSAPConnectorLib.cs" company="Arthrex">
//   2015
// Arthrex SAP Connector Service Host
// </copyright>
// <summary>
//   Defines the Service Methods. Implements ISapConnector
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace wcfSAPConnectorLib
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in both code and config file together.
    public class SapConnector : ISapConnector
    {
        
        private SapRfcLib _sapRfcLib = new SapRfcLib();

        public string Welcome()
        {
            return "Welcome to Arthrex SAP Connector";
        }

        public string Production_Reciept(GOODSMVT_HEADER header, GOODSMVT_ITEM item, GM_Movement_Type mvType)
        {

            string matDoc = string.Empty;

            try
            {

               matDoc = _sapRfcLib.Production_Reciept(header, item, mvType);

            }
            catch (Exception ex)
            {
                Utilities.WriteEventLog("ArthrexSAPConnector", ex.Message, EventLogEntryType.Error, 105);
            }

            return matDoc;

        }

        public IEnumerable<StockStatus> GetMaterialStockStatus(int maxRowCount, string plantCode, string matnr, string sloc)
        {
            IEnumerable<StockStatus> stock = null;

            try
            {
                 stock =_sapRfcLib.GetMaterialStockStatus(maxRowCount, plantCode, matnr, sloc);
            }
            catch (Exception ex)
            {
                Utilities.WriteEventLog("ArthrexSAPConnector", ex.Message, EventLogEntryType.Error, 105);
            }

            return stock;
        }

        public string Transfer_Posting(GOODSMVT_HEADER header, GOODSMVT_ITEM item)
        {

            string matDoc = string.Empty;

            try
            {
                matDoc = _sapRfcLib.Transfer_Posting(header, item);
            }
            catch (Exception ex)
            {
                Utilities.WriteEventLog("ArthrexSAPConnector", ex.Message, EventLogEntryType.Error, 105);
            }

            return matDoc;
        }

        public string ConfirmProduction()
        {
            try
            {
                _sapRfcLib.ConfirmProduction();
            }
            catch (Exception ex)
            {
                Utilities.WriteEventLog("ArthrexSAPConnector", ex.Message, EventLogEntryType.Error, 105);
            }

            return "";
        }


        public ProductionOrderData GetProductionOrderData(string aufnr)
        {
            ProductionOrderData prdOrderData = null;

            try
            {

                prdOrderData = _sapRfcLib.GetProductionOrderData(aufnr);

            }
            catch (Exception ex)
            {

                Utilities.WriteEventLog("ArthrexSAPConnector", ex.Message, EventLogEntryType.Error, 105);
            }

            return prdOrderData;

        }

        public string GetOperationProcessingTime(string aufnr, string vornr)
        {
           string opProcessTime = string.Empty;

            try
            {

                opProcessTime = _sapRfcLib.GetOperationProcessingTime(aufnr, vornr);

            }
            catch (Exception ex)
            {

                Utilities.WriteEventLog("ArthrexSAPConnector", ex.Message, EventLogEntryType.Error, 105);
            }

            return opProcessTime;
        }

        public ProductionOrderData GetProductionOrderDetail(string aufnr)
        {
            ProductionOrderData prdOrderData = null;
            try
            {

                prdOrderData = _sapRfcLib.GetProdustionOrderDetail(aufnr);

            }
            catch (Exception ex)
            {

                Utilities.WriteEventLog("ArthrexSAPConnector", ex.Message, EventLogEntryType.Error, 105);
            }

            return prdOrderData;
        }


        public MaterialData GetMaterialDescription(string matnr)
        {
            MaterialData md = null;

            try
            {
                md = _sapRfcLib.GetMaterialDescription(matnr);
            }
            catch (Exception ex)
            {
                Utilities.WriteEventLog("ArthrexSAPConnector", ex.Message, EventLogEntryType.Error, 105);
            }

            return md;
        }

   
    }
}
