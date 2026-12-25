// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SapRfcLib.cs" company="Arthrex">
//   2015
// Arthrex SAP Connector Service Host
// </copyright>
// <summary>
//   Defines the Service Methods for ISapConnector
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Serialization;
using System.Text;
using SAP.Middleware.Connector;
using Arthrex.MOS.Core;
using Arthrex.MOS.Core.Models;
using System.Xml.Linq;

namespace wcfSAPConnectorLib
{

    public class SapRfcLib : ISapRfcLib, IDisposable
    {
        private RfcDestination _ecc = null;

        private IDestinationConfiguration _dest = null;


        /// <summary>
        /// Constructor
        /// </summary>
        public SapRfcLib()
        {
            
        }


        /// <summary>
        /// OpenSession
        /// </summary>
        public void OpenSession()
        {

            try
            {
                _ecc = RfcDestinationManager.TryGetDestination("QA");

                if (_ecc == null)
                {
                    _dest = new DestinationConfig();
                    RfcDestinationManager.RegisterDestinationConfiguration(_dest);
                    _ecc = RfcDestinationManager.GetDestination("QA");
                }
            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }

        }


        /// <summary>
        /// Close
        /// </summary>
        public void CloseSession()
        {
            try
            {
                if (_dest != null)
                    RfcDestinationManager.UnregisterDestinationConfiguration(_dest);

            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }
        }


        /// <summary>
        /// Hello world
        /// </summary>
        /// <returns></returns>
        public string HelloWorld()
        {
            return "Hello Word!";
        }

        /// <summary>
        /// GetDataType
        /// </summary>
        /// <param name="rfcDataType"></param>
        /// <returns></returns>
        private static Type GetDataType(RfcDataType rfcDataType)
        {
            switch (rfcDataType)
            {
                case RfcDataType.DATE:
                    return typeof(string);
                case RfcDataType.CHAR:
                    return typeof(string);
                case RfcDataType.STRING:
                    return typeof(string);
                case RfcDataType.BCD:
                    return typeof(decimal);
                case RfcDataType.INT2:
                    return typeof(int);
                case RfcDataType.INT4:
                    return typeof(int);
                case RfcDataType.FLOAT:
                    return typeof(double);
                default:
                    return typeof(string);
            }
        }

        /// <summary>
        /// GetMaterialTransactions
        /// </summary>
        /// <param name="ebeln"></param>
        /// <param name="werks"></param>
        /// <param name="bwart"></param>
        /// <returns></returns>
        public IEnumerable<MaterialTransactionData> GetMaterialTransactions(string ebeln, string werks, GM_Movement_Type? bwart)
        {
            IEnumerable<MaterialTransactionData> results = null;

            try
            {

                IRfcFunction materialApi = _ecc.Repository.CreateFunction("RFC_READ_TABLE");

                materialApi.SetValue("QUERY_TABLE", "MSEG");
                materialApi.SetValue("DELIMITER", ",");
                materialApi.SetValue("NO_DATA", " ");


                IRfcTable options = materialApi.GetTable("OPTIONS");
                IRfcTable data = materialApi.GetTable("DATA");
                IRfcTable fields = materialApi.GetTable("FIELDS");


                string abapQuery = "";

                abapQuery = bwart == null
                    ? $"(EBELN EQ '{ebeln}' AND WERKS EQ '{werks}')"
                    : $"(EBELN EQ '{ebeln}' AND WERKS EQ '{werks}' AND BWART EQ '{(int) bwart}')";


                options.Append();
                options[0].SetValue("TEXT", abapQuery);

                fields.Append();
                fields[0].SetValue("FIELDNAME", "MBLNR"); // Material Doc Number

                fields.Append();
                fields[1].SetValue("FIELDNAME", "MJAHR"); // Doc Year

                fields.Append();
                fields[2].SetValue("FIELDNAME", "BWART"); // Movement Type

                fields.Append();
                fields[3].SetValue("FIELDNAME", "MATNR"); // Material Number

                fields.Append();
                fields[4].SetValue("FIELDNAME", "LGORT"); // Location

                fields.Append();
                fields[5].SetValue("FIELDNAME", "CHARG"); // Batch

                fields.Append();
                fields[6].SetValue("FIELDNAME", "MENGE"); // Quantity

                fields.Append();
                fields[7].SetValue("FIELDNAME", "MEINS"); // UOM


                RfcSessionManager.BeginContext(_ecc);
                materialApi.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                if (data.RowCount > 0)
                {
                    results =
                        data.Select(row => row.GetString(0).Split(',')).Select(rowData => new MaterialTransactionData()
                        {
                            Mblnr = rowData[0],
                            Mjahr = rowData[1],
                            Bwart = rowData[2],
                            Matnr = rowData[3],
                            Lgort = rowData[4],
                            Charg = rowData[5],
                            Menge = rowData[6],
                            Meins = rowData[7]
                        }).ToList();
                }


            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }


            return results;


        }


        #region STOCK TRANSFER ORDERS ...........................................................................................

        /// <summary>
        /// Get Outbound Deliveries
        /// Uses RFC_READ_TABLE LIPS - Delivery document item details
        /// </summary>
        /// <param name="vgbel">The Purchase Order Number</param>
        /// <returns>The associated Delivery Number</returns>
        public IEnumerable<OutboundDeliveryData> GetOutboundDeliveryInfo(string vgbel)
        {
            IEnumerable<OutboundDeliveryData> outboundDeliveryList = null;

            try
            {

                IRfcFunction deliveryApi = _ecc.Repository.CreateFunction("RFC_READ_TABLE");

                deliveryApi.SetValue("QUERY_TABLE", "LIPS");
                deliveryApi.SetValue("DELIMITER", ",");
                deliveryApi.SetValue("NO_DATA", " ");


                IRfcTable options = deliveryApi.GetTable("OPTIONS");
                IRfcTable data = deliveryApi.GetTable("DATA");
                IRfcTable fields = deliveryApi.GetTable("FIELDS");

                string abapQuery = $"(VGBEL EQ '{vgbel}')";

                options.Append();
                options[0].SetValue("TEXT", abapQuery);

                fields.Append();
                fields[0].SetValue("FIELDNAME", "VBELN"); // Delivery Number

                fields.Append();
                fields[1].SetValue("FIELDNAME", "POSNR"); // Position Number

                fields.Append();
                fields[2].SetValue("FIELDNAME", "ERNAM"); // Created By

                fields.Append();
                fields[3].SetValue("FIELDNAME", "ERDAT"); // Date Created

                fields.Append();
                fields[4].SetValue("FIELDNAME", "ERZET"); // Time Created

                fields.Append();
                fields[5].SetValue("FIELDNAME", "MBDAT"); // Ship Date 

                fields.Append();
                fields[6].SetValue("FIELDNAME", "MATNR"); // Material Number

                fields.Append();
                fields[7].SetValue("FIELDNAME", "ARKTX"); // Material Description

                fields.Append();
                fields[8].SetValue("FIELDNAME", "WERKS"); // Shipping Plant

                fields.Append();
                fields[9].SetValue("FIELDNAME", "LGORT"); // Reciving Location

                fields.Append();
                fields[10].SetValue("FIELDNAME", "LGMNG"); // Quantity

                fields.Append();
                fields[11].SetValue("FIELDNAME", "NETPR"); // Net Price

                fields.Append();
                fields[12].SetValue("FIELDNAME", "VFDAT"); // Shelf Life Expiration Date

                fields.Append();
                fields[13].SetValue("FIELDNAME", "CHARG"); // Batch Number


                RfcSessionManager.BeginContext(_ecc);
                deliveryApi.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                if (data.RowCount > 0)
                {

                    outboundDeliveryList =
                        data.Select(row => row.GetString(0).Split(',')).Select(rowData => new OutboundDeliveryData()
                        {
                            Vbeln = rowData[0],
                            Posnr = rowData[1],
                            Ernam = rowData[2],
                            Erdat = rowData[3],
                            Erzet = rowData[4],
                            Mbdat = rowData[5],
                            Matnr = rowData[6],
                            Arktx = rowData[7],
                            Werks = rowData[8],
                            Lgort = rowData[9],
                            Lgmng = rowData[10],
                            Netpr = rowData[11],
                            Vfdat = rowData[12],
                            Charg = rowData[13]
                        }).ToList();
                }

            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }

            return outboundDeliveryList;
        }

        /// <summary>
        /// Get Stock Transport Orders
        /// Uses RFC_READ_TABLE EKKO - Stock Transport Orders 
        /// </summary>
        /// <param name="ernam">user name</param>
        /// <returns>The orders created by user</returns>
        public IEnumerable<StockTransportOrderData> GetStockTransportOrders(string ernam)
        {
            IEnumerable<StockTransportOrderData> stockTransportOrders = null;


            try
            {

                IRfcFunction deliveryApi = _ecc.Repository.CreateFunction("RFC_READ_TABLE");

                deliveryApi.SetValue("QUERY_TABLE", "EKKO");
                deliveryApi.SetValue("DELIMITER", ",");
                deliveryApi.SetValue("NO_DATA", " ");


                IRfcTable options = deliveryApi.GetTable("OPTIONS");
                IRfcTable data = deliveryApi.GetTable("DATA");
                IRfcTable fields = deliveryApi.GetTable("FIELDS");

                string abapQuery = $"(ERNAM EQ '{ernam}' AND BSART EQ 'UB')";

                options.Append();
                options[0].SetValue("TEXT", abapQuery);

                fields.Append();
                fields[0].SetValue("FIELDNAME", "EBELN"); // Order Number

                fields.Append();
                fields[1].SetValue("FIELDNAME", "AEDAT"); // Creation Date

                fields.Append();
                fields[2].SetValue("FIELDNAME", "BEDAT"); // Expected Delivery Date

                fields.Append();
                fields[3].SetValue("FIELDNAME", "ERNAM"); // Created By


                RfcSessionManager.BeginContext(_ecc);
                deliveryApi.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                if (data.RowCount > 0)
                {
                    stockTransportOrders =
                        data.Select(row => row.GetString(0).Split(',')).Select(rowData => new StockTransportOrderData()
                        {
                            ebeln = rowData[0],
                            aedat = rowData[1],
                            bedat = rowData[2],
                            ernam = rowData[3]
                        }).ToList();
                }

            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }

            return stockTransportOrders;
        }

        /// <summary>
        /// Get Stock Transport Order Items
        /// Uses RFC_READ_TABLE EKPO - Stock Transport Order Items
        /// </summary>
        /// <param name="ebeln">The STO</param>
        /// <returns></returns>
        public IEnumerable<StockTransportOrderItemData> GetStockTransportOrderItems(string ebeln)
        {

            IEnumerable<StockTransportOrderItemData> orderItems = null;

            try
            {

                IRfcFunction deliveryApi = _ecc.Repository.CreateFunction("RFC_READ_TABLE");

                deliveryApi.SetValue("QUERY_TABLE", "EKPO");
                deliveryApi.SetValue("DELIMITER", ",");
                deliveryApi.SetValue("NO_DATA", " ");


                IRfcTable options = deliveryApi.GetTable("OPTIONS");
                IRfcTable data = deliveryApi.GetTable("DATA");
                IRfcTable fields = deliveryApi.GetTable("FIELDS");

                string abapQuery = $"(EBELN EQ '{ebeln}')";

                options.Append();
                options[0].SetValue("TEXT", abapQuery);

                fields.Append();
                fields[0].SetValue("FIELDNAME", "EBELP"); // Order Item Number

                fields.Append();
                fields[1].SetValue("FIELDNAME", "MATNR"); // Material Number

                fields.Append();
                fields[2].SetValue("FIELDNAME", "TXZ01"); // Description

                fields.Append();
                fields[3].SetValue("FIELDNAME", "MENGE"); // QTY

                fields.Append();
                fields[4].SetValue("FIELDNAME", "MEINS"); // UOM

                fields.Append();
                fields[5].SetValue("FIELDNAME", "LGORT"); // Destination Storage Location

                fields.Append();
                fields[6].SetValue("FIELDNAME", "NETPR"); // Net Price

                fields.Append();
                fields[7].SetValue("FIELDNAME", "ELIKZ"); // Delivery Complete


                RfcSessionManager.BeginContext(_ecc);
                deliveryApi.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                if (data.RowCount > 0)
                {
                    orderItems =
                        data.Select(row => row.GetString(0).Split(','))
                            .Select(rowData => new StockTransportOrderItemData()
                            {
                                ebelp = rowData[0],
                                matnr = rowData[1],
                                txz01 = rowData[2],
                                menge = rowData[3],
                                meins = rowData[4],
                                lgort = rowData[5],
                                netpr = rowData[6],
                                elikz = rowData[7]
                            }).ToList();
                }

            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }

            return orderItems;

        }

        /// <summary>
        /// Get Outbound Deliveries
        /// Uses RFC_READ_TABLE EKPO - PO Detail 
        /// </summary>
        /// <param name="ebeln">The Purchase Order Number</param>
        /// <returns>The associated Delivery Number</returns>
        public IEnumerable<PODetailData> STOGetOrderDetail(string ebeln)
        {
            IEnumerable<PODetailData> poDetailList = null;

            try
            {

                IRfcFunction deliveryApi = _ecc.Repository.CreateFunction("RFC_READ_TABLE");

                deliveryApi.SetValue("QUERY_TABLE", "EKPO");
                deliveryApi.SetValue("DELIMITER", ",");
                deliveryApi.SetValue("NO_DATA", " ");


                IRfcTable options = deliveryApi.GetTable("OPTIONS");
                IRfcTable data = deliveryApi.GetTable("DATA");
                IRfcTable fields = deliveryApi.GetTable("FIELDS");

                string abapQuery = $"(EBELN EQ '{ebeln}')";

                options.Append();
                options[0].SetValue("TEXT", abapQuery);

                fields.Append();
                fields[0].SetValue("FIELDNAME", "EBELN"); // PO Number

                fields.Append();
                fields[1].SetValue("FIELDNAME", "EBELP"); // PO Item Number

                fields.Append();
                fields[2].SetValue("FIELDNAME", "WERKS"); // Plant

                fields.Append();
                fields[3].SetValue("FIELDNAME", "LGORT"); // Storage Location

                fields.Append();
                fields[4].SetValue("FIELDNAME", "MATNR"); // Material Number

                fields.Append();
                fields[5].SetValue("FIELDNAME", "MENGE"); // Order Quantity

                fields.Append();
                fields[6].SetValue("FIELDNAME", "MEINS"); // Quantity UOM

                RfcSessionManager.BeginContext(_ecc);
                deliveryApi.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                if (data.RowCount > 0)
                {
                    poDetailList = data.Select(row => row.GetString(0).Split(',')).Select(rowData => new PODetailData()
                    {
                        Ebeln = rowData[0],
                        Ebelp = rowData[1],
                        Werks = rowData[2],
                        Lgort = rowData[3],
                        Matnr = rowData[4],
                        Menge = rowData[5],
                        Meins = rowData[6]
                    }).ToList();
                }

            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }

            return poDetailList;
        }

        /// <summary>
        /// GetRemainingDeliveryQty
        /// </summary>
        /// <param name="ebeln"></param>
        /// <param name="werks"></param>
        /// <returns></returns>
        public string GetRemainingDeliveryQty(string ebeln, string werks)
        {
            string result = "";

            try
            {

                IRfcFunction materialApi = _ecc.Repository.CreateFunction("RFC_READ_TABLE");

                materialApi.SetValue("QUERY_TABLE", "MSEG");
                materialApi.SetValue("DELIMITER", ",");
                materialApi.SetValue("NO_DATA", " ");

                IRfcTable options = materialApi.GetTable("OPTIONS");
                IRfcTable data = materialApi.GetTable("DATA");
                IRfcTable fields = materialApi.GetTable("FIELDS");


                string abapQuery = $"EBELN EQ '{ebeln}' AND WERKS EQ '{werks}'";

                options.Append();
                options[0].SetValue("TEXT", abapQuery);

                fields.Append();
                fields[0].SetValue("FIELDNAME", "BWART"); // Movement Type

                fields.Append();
                fields[1].SetValue("FIELDNAME", "MENGE"); // Quantity


                RfcSessionManager.BeginContext(_ecc);
                materialApi.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                if (data.RowCount > 0)
                {

                    var dataList = data.Select(r => r.GetString(0).Split(',')).ToList();

                    // Get PGI Qty
                    var qty641 = dataList.Where(i => i.GetValue(0).Equals("641"))
                        .Select(i => Convert.ToDouble(i.GetValue(1))).Sum();

                    // Get Receipts Qty
                    var qty101 = dataList.Where(i => i.GetValue(0).Equals("101"))
                        .Select(i => Convert.ToDouble(i.GetValue(1))).Sum();

                    // Get Receipt Reversals Qty
                    var qty102 = dataList.Where(i => i.GetValue(0).Equals("102"))
                        .Select(i => Convert.ToDouble(i.GetValue(1))).Sum();

                    result = (qty641 - qty101 + qty102).ToString();

                }
            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }


            return result;

        }

        /// <summary>
        /// Create Delivery from Stock Transport Order
        /// </summary>
        /// <returns>Delivery Number</returns>
        public string CreateDeliveryFromSTO(string poNumber)
        {

            string delNumber = String.Empty;

            try
            {


                IRfcFunction funcBapi = _ecc.Repository.CreateFunction("BAPI_OUTB_DELIVERY_CREATE_STO");
                // funcBapi.SetValue("SHIP_POINT", "1100");

                IRfcFunction funcCommit = _ecc.Repository.CreateFunction("BAPI_TRANSACTION_COMMIT");
                funcCommit.SetValue("WAIT", "X");

                // Stock Transit Items
                IRfcTable items = funcBapi.GetTable("STOCK_TRANS_ITEMS");
                items.Append();
                items.SetValue("REF_DOC", poNumber); // (RFBEL_VL)   Reference document PO
                items.SetValue("DLV_QTY", "0000000000001"); // ()   Delivery Qty

                // Execute function
                RfcSessionManager.BeginContext(_ecc);
                funcBapi.Invoke(_ecc);
                funcCommit.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                // Get the Return table
                IRfcTable retTable = funcBapi.GetTable("RETURN");

                // Check return table for errors
                if (retTable.RowCount > 0)
                {
                    // display error list
                    string msg = string.Empty;
                    foreach (var i in retTable)
                        msg = msg + $"{i["TYPE"]} - {i["MESSAGE"]}" + "\n";

                    throw new Exception(msg);
                }
                else
                {
                    // Get the material document number
                    IRfcStructure headRetorno = funcBapi.GetStructure("PURCHASEORDER");
                    delNumber =
                        headRetorno["MAT_DOC"].ToString()
                            .Substring(headRetorno["MAT_DOC"].ToString().IndexOf('=') + 1, 10);
                }


            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }

            return delNumber;
        }

        /// <summary>
        /// Post Goods Receipt
        /// </summary>
        /// <param name="header"></param>
        /// <param name="items"></param>
        /// <param name="movementType"> 101 - Goods Recipt, 102 - Reversal</param>
        /// <returns></returns>
        public string STOGoodsReceipt(GoodsMvt_Header header, GM_Movement_Type movementType, GoodsMvt_Item[] items)
        {
            var matDocNumber = String.Empty;


            try
            {
                // Goods Movement Code
                var gmCode = $"{(int) Enums.GM_Transaction_Code.MB01:0#}";



                // Movement Type
                //  var mvtType = $"{(int)GM_Movement_Type.MT102}";

                var mvtType = $"{(int) movementType}";

                IRfcFunction funcBapi = _ecc.Repository.CreateFunction("BAPI_GOODSMVT_CREATE");

                IRfcFunction funcCommit = _ecc.Repository.CreateFunction("BAPI_TRANSACTION_COMMIT");
                funcCommit.SetValue("WAIT", "X");


                // Fill Export Structures for the FunctionModule
                IRfcStructure structHeader = funcBapi.GetStructure("GOODSMVT_HEADER");
                structHeader.SetValue("DOC_DATE", header.bldat); // Document Date 
                structHeader.SetValue("PSTNG_DATE", header.budat); // Posting Date
                structHeader.SetValue("HEADER_TXT", header.bktxt); // HeaderText 
                structHeader.SetValue("REF_DOC_NO", header.xblnr); // Reference Document number 
                structHeader.SetValue("PR_UNAME", header.usname); // UserName


                IRfcStructure structCode = funcBapi.GetStructure("GOODSMVT_CODE");
                structCode.SetValue("GM_CODE", gmCode); //  Use MB1B Transfer posting


                // Fill Table Items   
                IRfcTable itemtable = funcBapi.GetTable("GOODSMVT_ITEM");

                foreach (var item in items)
                {
                    itemtable.Append();

                    itemtable.SetValue("PLANT", item.werks); //  Plant
                    itemtable.SetValue("PO_NUMBER", item.aufnr); //  Order Number   
                    itemtable.SetValue("PO_ITEM", item.ebelp); //  Order Number Line Item
                    itemtable.SetValue("ENTRY_QNT", item.erfmg); //  Movement Quantity      
                    itemtable.SetValue("MOVE_TYPE", mvtType); //  Movement type 
                    itemtable.SetValue("MVT_IND", item.kzbew);
                    //  Movement indicator "F" = 101 production order, "B"= STO
                    itemtable.SetValue("STGE_LOC", item.lgort_dest); //  Storage Location 
                    itemtable.SetValue("EXPIRYDATE", item.sled); //  Shelf Life Expiration Date
                    itemtable.SetValue("BATCH", item.charg); //  Batch Number

                }



                RfcSessionManager.BeginContext(_ecc);
                funcBapi.Invoke(_ecc);
                funcCommit.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                // Get the Return table
                IRfcTable retTable = funcBapi.GetTable("RETURN");

                //if (_dest != null)
                //    RfcDestinationManager.UnregisterDestinationConfiguration(_dest);


                // Check return table for po number
                if (retTable.RowCount > 0)
                {

                    if (retTable[0].GetString("TYPE") == "E")
                    {
                        throw new Exception($"E,{retTable[0].GetString("MESSAGE")}");
                    }

                }
                else
                {
                    // Get the material document number
                    IRfcStructure headRetorno = funcBapi.GetStructure("GOODSMVT_HEADRET");

                    matDocNumber = headRetorno.GetString("MAT_DOC");
                }



            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }


            return matDocNumber;

        }

        /// <summary>
        /// Create Stock Transport Order
        /// </summary>
        /// <returns>Stock Transport Order</returns>
        public string STOCancel(string purchaseOrder, List<PODetailData> orderItems)
        {

            string poNumber = String.Empty;

            string docDate = $"{DateTime.Now:yyyyMMdd}";

            try
            {


                IRfcFunction funcBapi = _ecc.Repository.CreateFunction("BAPI_PO_CHANGE");
                funcBapi.SetValue("PURCHASEORDER", purchaseOrder);

                IRfcFunction funcCommit = _ecc.Repository.CreateFunction("BAPI_TRANSACTION_COMMIT");
                funcCommit.SetValue("WAIT", "X");


                // PO Items Data
                IRfcTable poitems = funcBapi.GetTable("POITEM");

                // PO Schedule Data
                IRfcTable poitemsx = funcBapi.GetTable("POITEMX");


                // Add Order Items
                foreach (var item in orderItems)
                {
                    poitems.Append();
                    poitems.SetValue("PO_ITEM", item.Ebelp); // Item Number 
                    poitems.SetValue("DELETE_IND", "X"); // Actual value (deletion flag)

                    poitemsx.Append();
                    poitemsx.SetValue("PO_ITEM", item.Ebelp); // Item Number 
                    poitemsx.SetValue("PO_ITEMX", "X"); // Item holds changes         
                    poitemsx.SetValue("DELETE_IND", "X"); // Deletion field is X= changed L=delete, S=Save
                }


                // Execute function
                RfcSessionManager.BeginContext(_ecc);
                funcBapi.Invoke(_ecc);
                funcCommit.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                // Get the Return table
                IRfcTable retTable = funcBapi.GetTable("RETURN");

                // Check return table for po number
                if (retTable.RowCount > 0)
                {
                    poNumber = retTable.GetString("MESSAGE");
                }
                else
                {
                    throw new Exception("Count not create PO");
                }

            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }

            return poNumber;

        }

        /// <summary>
        /// Change Stock Transport Order
        /// </summary>
        /// <returns>Stock Transport Order</returns>
        public string STOChange(string purchaseOrder, PODetailData[] orderItems)
        {

            string poNumber = String.Empty;

            string docDate = $"{DateTime.Now:yyyyMMdd}";

            try
            {


                IRfcFunction funcBapi = _ecc.Repository.CreateFunction("BAPI_PO_CHANGE");
                funcBapi.SetValue("PURCHASEORDER", purchaseOrder);

                IRfcFunction funcCommit = _ecc.Repository.CreateFunction("BAPI_TRANSACTION_COMMIT");
                funcCommit.SetValue("WAIT", "X");


                // PO Items Data
                IRfcTable poitems = funcBapi.GetTable("POITEM");

                // PO ItemX Data
                IRfcTable poitemX = funcBapi.GetTable("POITEMX");

                // PO Schedule Data
                IRfcTable poSchedule = funcBapi.GetTable("POSCHEDULE");

                // PO Schedule Data
                IRfcTable poScheduleX = funcBapi.GetTable("POSCHEDULEX");


                // Add Order Items
                foreach (var item in orderItems)
                {
                    poitems.Append();
                    poitems.SetValue("PO_ITEM", item.Ebelp);
                    poitems.SetValue("QUANTITY", item.Menge);

                    poitemX.Append();
                    poitemX.SetValue("PO_ITEM", item.Ebelp);
                    poitemX.SetValue("QUANTITY", "X");

                    poSchedule.Append();
                    poSchedule.SetValue("PO_ITEM", item.Ebelp);
                    poSchedule.SetValue("QUANTITY", item.Menge);

                    poScheduleX.Append();
                    poScheduleX.SetValue("PO_ITEM", item.Ebelp);
                    poScheduleX.SetValue("QUANTITY", "X");
                }


                // Execute function
                RfcSessionManager.BeginContext(_ecc);
                funcBapi.Invoke(_ecc);
                funcCommit.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                // Get the Return table
                IRfcTable retTable = funcBapi.GetTable("RETURN");

                // Check return table for po number
                if (retTable.RowCount > 0)
                {
                    if (retTable[0].GetString("TYPE") == "E")
                    {
                        throw new Exception($"{retTable[0].GetString("MESSAGE")}");
                    }

                    poNumber = retTable.GetString("MESSAGE");
                }
                else
                {
                    throw new Exception("Count not create PO");
                }

            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }

            return poNumber;

        }

        /// <summary>
        /// Create Stock Transport Order
        /// </summary>
        /// <returns>Stock Transport Order</returns>
        public string STOCreate(string createdBy, Order_Item[] items)
        {

            string message = String.Empty;

            string docDate = $"{DateTime.Now:yyyyMMdd}";

            try
            {

                IRfcFunction funcBapi = _ecc.Repository.CreateFunction("BAPI_PO_CREATE");

                IRfcFunction funcCommit = _ecc.Repository.CreateFunction("BAPI_TRANSACTION_COMMIT");
                funcCommit.SetValue("WAIT", "X");

                // PO Header Data
                IRfcStructure header = funcBapi.GetStructure("PO_HEADER");
                header.SetValue("CO_CODE", "US01"); // (BUKRS)   Company Code
                header.SetValue("PURCH_ORG", "1000"); // (EKORG)   Purchasing Organization
                header.SetValue("PUR_GROUP", "100"); // (BKGRP)   Purchasing Group
                header.SetValue("DOC_TYPE", "UB"); // (ESART)   Purchasing Document Type UB = Stock Transport Order
                header.SetValue("DOC_CAT", "F"); // (EBSTYP)  Purchasing Document Category F= Purchase Order 
                header.SetValue("DOC_DATE", docDate); // (WAERS)   Purchasing Document Date
                header.SetValue("SUPPL_PLNT", "1100"); // (RESWK)   Supplying (Issuing) Plant in Stock Transport Order
                header.SetValue("CREATED_BY", createdBy); // (ERNAM)   Name of Person who Created the Object


                // PO Items Data
                IRfcTable poitems = funcBapi.GetTable("PO_ITEMS");

                // PO Schedule Data
                IRfcTable schedule = funcBapi.GetTable("PO_ITEM_SCHEDULES");

                var poLineItem = 0;

                // Add Order Items
                foreach (var item in items)
                {
                    poLineItem++;

                    poitems.Append();
                    poitems.SetValue("PO_ITEM", $"{poLineItem:0000#}"); // (EBELP)   Item Number of Purchasing Document
                    poitems.SetValue("PLANT", "9002"); // (EWERK)   Plant
                    poitems.SetValue("MATERIAL", item.Material); // (MATNR)   Material Number
                    poitems.SetValue("PUR_MAT", item.Material); // (EMATNR)  Material Number
                    poitems.SetValue("STORE_LOC", item.StoreLoc); // (LGORT_D) Storage Location  1000=Receiving 
                    poitems.SetValue("ITEM_CAT", "7"); // (PSTYP)   Item Category for 7=STO

                    schedule.Append();
                    schedule.SetValue("PO_ITEM", $"{poLineItem:0000#}");
                    // (EBELP)  Item Number of Purchasing Document     
                    schedule.SetValue("DELIV_DATE", item.DeliveryDate); // (EINDT)  Item Delivery Date
                    schedule.SetValue("QUANTITY", item.Quantity); // (ETMEN)  Scheduled Quantity

                }


                // Execute function
                RfcSessionManager.BeginContext(_ecc);
                funcBapi.Invoke(_ecc);
                funcCommit.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                // Get the Return table
                IRfcTable retTable = funcBapi.GetTable("RETURN");

                // Check return table for po number
                if (retTable.RowCount > 0)
                {

                    if (retTable[0].GetString("TYPE") == "E")
                    {
                        throw new Exception($"{retTable[0].GetString("MESSAGE")}");
                    }
                    else
                    {
                        message = retTable[0].GetString("MESSAGE_V2");
                    }

                }
                else
                {
                    throw new Exception("Could not create PO");
                }

            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }

            return message;

        }


        #endregion


        #region MATERIALS MANAGEMENT ............................................................................................

        /// <summary>
        /// GetMaterialConfig
        /// </summary>
        /// <param name="matnr">The Material Number</param>
        /// <param name="werks"></param>
        /// <returns>MaterialConfig</returns>
        public IEnumerable<ReasonVariance> GetReasonForVariances(string plant)
        {
            IEnumerable<ReasonVariance> reasonVariances = null;

            try
            {

                IRfcFunction materialApi = _ecc.Repository.CreateFunction("RFC_READ_TABLE");

                materialApi.SetValue("QUERY_TABLE", "TRUGT");
                materialApi.SetValue("DELIMITER", ",");
                materialApi.SetValue("NO_DATA", " ");


                IRfcTable options = materialApi.GetTable("OPTIONS");
                IRfcTable data = materialApi.GetTable("DATA");
                IRfcTable fields = materialApi.GetTable("FIELDS");

                string abapQuery = $"(WERKS EQ '{plant}' AND SPRAS EQ 'EN')";

                options.Append();
                options[0].SetValue("TEXT", abapQuery);

                fields.Append();
                fields[0].SetValue("FIELDNAME", "GRUND"); // Cause

                fields.Append();
                fields[1].SetValue("FIELDNAME", "GRDTX"); // Description

                RfcSessionManager.BeginContext(_ecc);
                materialApi.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);


                if (data.Count > 0)
                {
                    reasonVariances =
                        data.Select(row => row.GetString(0).Split(',')).Select(rowData => new ReasonVariance()
                        {
                            Reason = rowData[0],
                            Description = rowData[1]
                        }).ToList();

                }



            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }

            return reasonVariances;


        }

        /// <summary>
        /// GetDowntimeReasons
        /// </summary>
        /// <returns>MaterialConfig</returns>
        public IEnumerable<ReasonVariance> GetDowntimeReasons()
        {
            IEnumerable<ReasonVariance> reasonCodes = null;

            try
            {

                IRfcFunction materialApi = _ecc.Repository.CreateFunction("RFC_READ_TABLE");

                materialApi.SetValue("QUERY_TABLE", "QPCT");
                materialApi.SetValue("DELIMITER", ",");
                materialApi.SetValue("NO_DATA", " ");


                IRfcTable options = materialApi.GetTable("OPTIONS");
                IRfcTable data = materialApi.GetTable("DATA");
                IRfcTable fields = materialApi.GetTable("FIELDS");

                string abapQuery = $"(KATALOGART EQ 'R' AND CODEGRUPPE EQ 'DOWNTIME' AND SPRACHE EQ 'E')";

                options.Append();
                options[0].SetValue("TEXT", abapQuery);

                fields.Append();
                fields[0].SetValue("FIELDNAME", "CODE");     // Code

                fields.Append();
                fields[1].SetValue("FIELDNAME", "KURZTEXT"); // Description

                RfcSessionManager.BeginContext(_ecc);
                materialApi.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);


                if (data.Count > 0)
                {
                    reasonCodes =
                        data.Select(row => row.GetString(0).Split(',')).Select(rowData => new ReasonVariance()
                        {
                            Reason = rowData[0],
                            Description = rowData[1]
                        }).ToList();

                }



            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }

            return reasonCodes;

        }

        /// <summary>
        /// GetMaterialConfig
        /// </summary>
        /// <param name="matnr">The Material Number</param>
        /// <param name="werks"></param>
        /// <returns>MaterialConfig</returns>
        public MaterialConfiguration GetMaterialConfig(string matnr, string werks)
        {
            MaterialConfiguration matConfig = null;

            try
            {

                IRfcFunction materialApi = _ecc.Repository.CreateFunction("RFC_READ_TABLE");

                materialApi.SetValue("QUERY_TABLE", "MARC");
                materialApi.SetValue("DELIMITER", ",");
                materialApi.SetValue("NO_DATA", " ");


                IRfcTable options = materialApi.GetTable("OPTIONS");
                IRfcTable data = materialApi.GetTable("DATA");
                IRfcTable fields = materialApi.GetTable("FIELDS");

                string abapQuery = $"(MATNR EQ '{matnr}' AND WERKS EQ '{werks}')";

                options.Append();
                options[0].SetValue("TEXT", abapQuery);

                fields.Append();
                fields[0].SetValue("FIELDNAME", "MATNR"); // Material Number

                fields.Append();
                fields[1].SetValue("FIELDNAME", "MAABC"); // ABC Indicator

                fields.Append();
                fields[2].SetValue("FIELDNAME", "BSTMI"); // Minimum Lot Size

                fields.Append();
                fields[3].SetValue("FIELDNAME", "BSTMA"); // Maximum Lot Size

                fields.Append();
                fields[4].SetValue("FIELDNAME", "BSTRF"); // Rounding Value

                fields.Append();
                fields[5].SetValue("FIELDNAME", "UEETO"); // Over Delivery Tolerance



                RfcSessionManager.BeginContext(_ecc);
                materialApi.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                if (data.Count > 0)
                {
                    string[] rowData = data.GetString(0).Split(',');

                    matConfig = new MaterialConfiguration()
                    {
                        Matnr = rowData[0],
                        Maabc = rowData[1],
                        Bstmi = rowData[2],
                        Bstma = rowData[3],
                        Bstrf = rowData[4],
                        Ueeto = rowData[5]
                    };
                }



            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }

            return matConfig;


        }

        /// <summary>
        /// GetMaterialDescription
        /// </summary>
        /// <param name="matnr">The Material Number</param>
        /// <returns>MaterialData</returns>
        public MaterialData GetMaterialDescription(string matnr)
        {
            MaterialData matDescr = null;

            try
            {

                IRfcFunction materialApi = _ecc.Repository.CreateFunction("RFC_READ_TABLE");

                materialApi.SetValue("QUERY_TABLE", "ENT1027");
                materialApi.SetValue("DELIMITER", ",");
                materialApi.SetValue("NO_DATA", " ");


                IRfcTable options = materialApi.GetTable("OPTIONS");
                IRfcTable data = materialApi.GetTable("DATA");
                IRfcTable fields = materialApi.GetTable("FIELDS");

                string abapQuery = $"(MATNR EQ '{matnr}')";

                options.Append();
                options[0].SetValue("TEXT", abapQuery);

                fields.Append();
                fields[0].SetValue("FIELDNAME", "MATNR"); // Material Number

                fields.Append();
                fields[1].SetValue("FIELDNAME", "MAKTX"); // Description

                fields.Append();
                fields[2].SetValue("FIELDNAME", "MATKL"); // Material Group

                fields.Append();
                fields[3].SetValue("FIELDNAME", "MTART"); // Material Type


                RfcSessionManager.BeginContext(_ecc);
                materialApi.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                string[] rowData = data.GetString(0).Split(',');

                matDescr = new MaterialData()
                {
                    Matnr = rowData[0],
                    Maktx = rowData[1],
                    Matkl = rowData[2],
                    Mtart = rowData[3]
                };


            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }


            return matDescr;


        }

        /// <summary>
        /// GetStockStatusOverview
        /// </summary>
        /// <param name="plantCode">The Plant Code</param>
        /// <param name="matnr">The Material Number</param>
        /// <param name="sloc">The Storage location</param>
        /// <returns>StockStatus</returns>
        public IEnumerable<StockStatus> GetStockStatusOverview(string plantCode, string matnr, string sloc)
        {
            IEnumerable<StockStatus> stock = null;

            try
            {


                IRfcFunction materialApi = _ecc.Repository.CreateFunction("RFC_READ_TABLE");

                materialApi.SetValue("QUERY_TABLE", "MARD");
                materialApi.SetValue("DELIMITER", ",");
                materialApi.SetValue("NO_DATA", " ");
                //materialApi.SetValue("ROWCOUNT", 10);

                IRfcTable options = materialApi.GetTable("OPTIONS");
                IRfcTable data = materialApi.GetTable("DATA");
                IRfcTable fields = materialApi.GetTable("FIELDS");


                string abapQuery = Utilities.BuildMatAbapQuery(plantCode, matnr, sloc);

                options.Append();
                options[0].SetValue("TEXT", abapQuery);


                fields.Append();
                fields[0].SetValue("FIELDNAME", "MATNR"); // Material Number

                fields.Append();
                fields[1].SetValue("FIELDNAME", "WERKS"); // Plant

                fields.Append();
                fields[2].SetValue("FIELDNAME", "LGORT"); //  Storage Location

                fields.Append();
                fields[3].SetValue("FIELDNAME", "LABST"); // Unrestricted Stock


                RfcSessionManager.BeginContext(_ecc);
                materialApi.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                stock = data.Select(row => row.GetString(0).Split(',')).Select(rowData => new StockStatus()
                {
                    Material = rowData[0],
                    Plant = rowData[1],
                    Sloc = rowData[2],
                    StockQty = rowData[3]
                }).ToList();

            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }


            return stock;

        }

        /// <summary>
        /// GetStockStatusBatchInfo
        /// </summary>
        /// <param name="plantCode">The Plant Code</param>
        /// <param name="matnr">The Material Number</param>
        /// <param name="sloc">The Storage location</param>
        /// <returns>StockStatus</returns>
        public IEnumerable<BatchInfo> GetStockStatusBatchInfo(string plantCode, string matnr, string sloc)
        {
            IEnumerable<BatchInfo> batchInfo = null;

            try
            {

                IRfcFunction materialApi = _ecc.Repository.CreateFunction("RFC_READ_TABLE");

                materialApi.SetValue("QUERY_TABLE", "MCHB");
                materialApi.SetValue("DELIMITER", ",");
                materialApi.SetValue("NO_DATA", " ");
                //materialApi.SetValue("ROWCOUNT", 10);

                IRfcTable options = materialApi.GetTable("OPTIONS");
                IRfcTable data = materialApi.GetTable("DATA");
                IRfcTable fields = materialApi.GetTable("FIELDS");


                var abapQuery = Utilities.BuildMatAbapQuery(plantCode, matnr, sloc);

                abapQuery += $" AND CLABS GT '0.000'";

                options.Append();
                options[0].SetValue("TEXT", abapQuery);


                fields.Append();
                fields[0].SetValue("FIELDNAME", "MATNR"); // Material Number

                fields.Append();
                fields[1].SetValue("FIELDNAME", "WERKS"); // Plant

                fields.Append();
                fields[2].SetValue("FIELDNAME", "LGORT"); // Storage Location

                fields.Append();
                fields[3].SetValue("FIELDNAME", "CHARG"); // Batch No

                fields.Append();
                fields[4].SetValue("FIELDNAME", "CLABS"); // Unresctricted Quantity 

                RfcSessionManager.BeginContext(_ecc);
                materialApi.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                batchInfo = data.Select(row => row.GetString(0).Split(',')).Select(rowData => new BatchInfo()
                {
                    Matnr = rowData[0],
                    Werks = rowData[1],
                    Lgort = rowData[2],
                    Charg = rowData[3],
                    Clabs = rowData[4]

                }).ToList();

            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }


            return batchInfo;

        }

        /// <summary>
        /// GetStorageLocationData
        /// </summary>
        /// <param name="werks"></param>
        /// <returns></returns>
        public IEnumerable<StorageLocationData> GetStorageLocationData(string werks)
        {

            IEnumerable<StorageLocationData> sLocDataList = null;

            try
            {
                IRfcFunction deliveryApi = _ecc.Repository.CreateFunction("RFC_READ_TABLE");

                deliveryApi.SetValue("QUERY_TABLE", "T001L");
                deliveryApi.SetValue("DELIMITER", ",");
                deliveryApi.SetValue("NO_DATA", " ");


                IRfcTable options = deliveryApi.GetTable("OPTIONS");
                IRfcTable data = deliveryApi.GetTable("DATA");
                IRfcTable fields = deliveryApi.GetTable("FIELDS");

                string abapQuery = $"(WERKS EQ '{werks}')";

                options.Append();
                options[0].SetValue("TEXT", abapQuery);

                fields.Append();
                fields[0].SetValue("FIELDNAME", "LGORT"); // Storage Location Code

                fields.Append();
                fields[1].SetValue("FIELDNAME", "LGOBE"); // Storage Description

                fields.Append();
                fields[2].SetValue("FIELDNAME", "XBUFX"); // Freeze Block

                RfcSessionManager.BeginContext(_ecc);
                deliveryApi.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);



                if (data.RowCount > 0)
                {
                    sLocDataList =
                        data.Select(row => row.GetString(0).Split(',')).Select(rowData => new StorageLocationData()
                        {
                            Lgort = rowData[0],
                            Lgobe = rowData[1],
                            Xbufx = rowData[2]
                        }).ToList();
                }

            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }

            return sLocDataList;



        }

        /// <summary>
        /// Goods Movement
        /// </summary>
        /// <param name="header"></param>
        /// <param name="item"></param>
        /// <param name="mvType"></param>
        /// <returns></returns>
        public string TransferPosting(GoodsMvt_Header header, GoodsMvt_Item item, GM_Movement_Type mvType)
        {
            string matDocNumber = String.Empty;


            try
            {
                // Goods movement MB1B code 04  
                var gmCode = $"{(int) Enums.GM_Transaction_Code.MB1B:0#}";

                // Movement Type
                var mvtType = $"{(int) mvType}";

                IRfcFunction funcBapi = _ecc.Repository.CreateFunction("BAPI_GOODSMVT_CREATE");

                IRfcFunction funcCommit = _ecc.Repository.CreateFunction("BAPI_TRANSACTION_COMMIT");
                funcCommit.SetValue("WAIT", "X");


                // Fill Export Structures for the FunctionModule
                IRfcStructure structHeader = funcBapi.GetStructure("GOODSMVT_HEADER");
                structHeader.SetValue("DOC_DATE", header.bldat); // Document Date 
                structHeader.SetValue("PSTNG_DATE", header.budat); // Posting Date
                structHeader.SetValue("HEADER_TXT", header.bktxt); // HeaderText 
                structHeader.SetValue("REF_DOC_NO", header.xblnr); // Reference Document number 
                structHeader.SetValue("PR_UNAME", header.usname); // UserName


                IRfcStructure structCode = funcBapi.GetStructure("GOODSMVT_CODE");
                structCode.SetValue("GM_CODE", gmCode); //  Use MB1B Transfer posting

                // Fill Table Items   
                IRfcTable table = funcBapi.GetTable("GOODSMVT_ITEM");
                table.Insert();
                table.SetValue("MATERIAL", item.matnr); //  Material Number 
                table.SetValue("PLANT", item.werks); //  From Plant
                table.SetValue("STGE_LOC", item.lgort_orgin); //  From storage Location 
                table.SetValue("BATCH", item.charg); //  Batch No
                table.SetValue("MOVE_TYPE", mvtType); //  Movement type 
                table.SetValue("ENTRY_QNT", item.erfmg); //  Movement Quantity      
                table.SetValue("MVT_IND", item.kzbew); //  Movement indicator "F" = 101 production order
                table.SetValue("SPEC_STOCK", item.sobkz); //  Special Stock indicator E-Quality, K-Consignment
                table.SetValue("VENDOR", item.lifnr); //  Vendor Number
                table.SetValue("MOVE_MAT", item.umat); //  Destination Material  
                table.SetValue("MOVE_PLANT", item.umwrk); //  Destination Plant    
                table.SetValue("MOVE_STLOC", item.lgort_dest); //  Destination Stor. Loc.    
                table.SetValue("MOVE_BATCH", item.umcha); //  Destination Batch   

                RfcSessionManager.BeginContext(_ecc);
                funcBapi.Invoke(_ecc);
                funcCommit.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);


                // Get the Return table
                IRfcTable retTable = funcBapi.GetTable("RETURN");


                // Check return table for po number
                if (retTable.RowCount > 0)
                {

                    if (retTable[0].GetString("TYPE") == "E")
                    {
                        throw new Exception($"{retTable[0].GetString("MESSAGE")}");
                    }

                }
                else
                {
                    // Get the material document number
                    IRfcStructure headRetorno = funcBapi.GetStructure("GOODSMVT_HEADRET");
                    matDocNumber = headRetorno.GetString("MAT_DOC");
                }


            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }


            return matDocNumber;

        }


        #endregion


        #region PRODUCTION ORDERS ...............................................................................................


        /// <summary>
        /// GetProdSchedule
        /// </summary>
        /// <param name="plantCode"></param>
        /// <param name="matnr"></param>
        /// <returns></returns>
        public IEnumerable<ProductionOrderHeader> GetProdSchedule(string plantCode, string matnr)
        {
           List<ProductionOrderHeader> prdOrderList = null;


            try
            {
                IRfcFunction funcBapi = _ecc.Repository.CreateFunction("BAPI_PRODORD_GET_LIST");

                // X: All orders in a collective order are selected if one order corresponds to the selection criteria.
                // Blank: Only orders that correspond to the selection criteria are selected.
                funcBapi.SetValue("COLLECTIVE_ORDER", ' ');

                // Set Plant Range
                IRfcTable prdPlantRange = funcBapi.GetTable("PRODPLANT_RANGE");
                prdPlantRange.Append();
                prdPlantRange.SetValue("SIGN", "I");
                prdPlantRange.SetValue("OPTION", "EQ");
                prdPlantRange.SetValue("LOW", plantCode);
                prdPlantRange.SetValue("HIGH", plantCode);
                
                // Set Order Type Range
                IRfcTable ordTypeRange = funcBapi.GetTable("ORDER_TYPE_RANGE");
                ordTypeRange.Append();
                ordTypeRange.SetValue("SIGN", "I");
                ordTypeRange.SetValue("OPTION", "EQ");
                ordTypeRange.SetValue("LOW", "PP01");
                ordTypeRange.SetValue("HIGH", "PP01");
                
                // Set Material  Range
                IRfcTable materialRange = funcBapi.GetTable("MATERIAL_RANGE");
                materialRange.Append();
                materialRange.SetValue("SIGN", "I");
                materialRange.SetValue("OPTION", "EQ");
                materialRange.SetValue("LOW", matnr);
                materialRange.SetValue("HIGH", matnr);
                

                // Assign Plant & Order type ranges to Bapi function
                funcBapi.SetValue("PRODPLANT_RANGE", prdPlantRange);
                funcBapi.SetValue("ORDER_TYPE_RANGE", ordTypeRange);
                funcBapi.SetValue("MATERIAL_RANGE", materialRange);


                // Execute Bapi function
                RfcSessionManager.BeginContext(_ecc);
                funcBapi.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                IRfcTable header = funcBapi.GetTable("ORDER_HEADER");            // HEADER TABLE




                prdOrderList = new List<ProductionOrderHeader>();


                foreach (var rec in header)
                {

                    var sTime = rec.GetString("SCHED_START_TIME") == "24:00:00"
                        ? "00:00:00"
                        : rec.GetString("SCHED_START_TIME");

                    var eTime = rec.GetString("SCHED_FIN_TIME") == "24:00:00"
                        ? "00:00:00"
                        : rec.GetString("SCHED_FIN_TIME");
                    
                    var sDate = $"{rec.GetString("PRODUCTION_START_DATE")} {sTime}";
                    var eDate = $"{rec.GetString("PRODUCTION_FINISH_DATE")} {eTime}";

                    var prdScheduleRecord =  new ProductionOrderHeader()
                    {
                        AUFNR = rec.GetString("ORDER_NUMBER"),
                        GSTRP = Convert.ToDateTime(sDate),
                        GLTRP = Convert.ToDateTime(eDate),
                        GAMNG = rec.GetString("TARGET_QUANTITY")
                    };

                    prdOrderList.Add(prdScheduleRecord);
                }


            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }

            // Only return most recent 50 orders. 
            var returnList = prdOrderList.OrderByDescending(c => c.GLTRP).Take(50);
            
            return returnList;

        }

        /// <summary>
        /// CanceConfirmation
        /// </summary>
        /// <param name="confirmationNumber"></param>
        /// <param name="confirmationCounter"></param>
        /// <returns></returns>
        public string[] CanceConfirmation(string confirmationNumber, string confirmationCounter)
        {
            string[] confirmationInfo = new string[3];

            try
            {
                IRfcFunction rfcCancelConf = _ecc.Repository.CreateFunction("BAPI_PRODORDCONF_CANCEL");

                IRfcFunction funcCommit = _ecc.Repository.CreateFunction("BAPI_TRANSACTION_COMMIT");
                funcCommit.SetValue("WAIT", "X");

           
                rfcCancelConf.SetValue("CONFIRMATION", confirmationNumber);
                rfcCancelConf.SetValue("CONFIRMATIONCOUNTER", confirmationCounter);

                //ltTimeticket.SetValue("POSTG_DATE", "08/10/2021");
                //ltTimeticket.SetValue("CONF_TEXT", "Testing Confirmation Cancel");

                RfcSessionManager.BeginContext(_ecc);
                rfcCancelConf.Invoke(_ecc);
                funcCommit.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                // Check for any errors that came back from the BAPI
                var bapiMsg = rfcCancelConf[3].GetStructure().GetString("MESSAGE");
                if (string.IsNullOrEmpty(bapiMsg))
                {
                    confirmationInfo[0] = string.Empty;
                    confirmationInfo[1] = rfcCancelConf.GetString("CREATED_CONF_NO");
                    confirmationInfo[2] = rfcCancelConf.GetString("CREATED_CONF_COUNT");
                }
                else
                    throw new Exception(bapiMsg);
            }
            catch (RfcCommunicationException ex)
            {
                confirmationInfo[0] = "ERROR";
                confirmationInfo[1] = $"RfcCommunicationException: {ex.Message}";
                confirmationInfo[2] = string.Empty;
            }
            catch (RfcLogonException ex)
            {
                confirmationInfo[0] = "ERROR";
                confirmationInfo[1] = $"RfcLogonException: {ex.Message}";
                confirmationInfo[2] = string.Empty;
            }
            catch (RfcAbapRuntimeException ex)
            {
                // serious problem on ABAP system side...
                confirmationInfo[0] = "ERROR";
                confirmationInfo[1] = $"RfcAbapRuntimeException: {ex.Message}";
                confirmationInfo[2] = string.Empty;
            }
            catch (RfcAbapBaseException ex)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...

                confirmationInfo[0] = "ERROR";
                confirmationInfo[1] = $"RfcAbapBaseException: {ex.Message}";
                confirmationInfo[2] = string.Empty;
            }

            catch (Exception ex)
            {
                confirmationInfo[0] = "ERROR";
                confirmationInfo[1] = $"RfcException: {ex.Message}";
                confirmationInfo[2] = string.Empty;
            }

            return confirmationInfo;
        }



        /// <summary>
        /// ReadTable
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public string ReadTable()
        {

            try
            {

                IRfcFunction readTable = _ecc.Repository.CreateFunction("RFC_READ_TABLE");

                // we want to query table KNA1
                readTable.SetValue("QUERY_TABLE", "MARA");

                // fields will be separated by comma
                readTable.SetValue("DELIMITER", ",");
                readTable.SetValue("NO_DATA", string.Empty);
                readTable.SetValue("ROWSKIPS", 0);
                readTable.SetValue("ROWCOUNT", 10);

                // Parameter table FIELDS contains the columns you want to receive
                
                IRfcTable fieldsTable = readTable.GetTable("FIELDS");
                fieldsTable.Append();
                fieldsTable.SetValue("FIELDNAME", "MATNR");


                // the table OPTIONS contains the WHERE condition(s) of your query
                // here a single condition, KUNNR is to be 0012345600
                // several conditions have to be concatenated in ABAP syntax, for instance with AND or OR
                IRfcTable optsTable = readTable.GetTable("OPTIONS");
                optsTable.Append();
                optsTable[0].SetValue("TEXT", "MATNR EQ 'P10-0068-02'");



                RfcSessionManager.BeginContext(_ecc);
                readTable.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);


                IRfcTable dataTable = readTable.GetTable("DATA");

                foreach (IRfcStructure dataRow in dataTable)
                {
                    string data = dataRow.GetString("WA");
                    string[] columns = data.Split(',');
                }
            }
            catch (Exception ex)
            {

                var s = ex.Message;
            }



            return "";
        }



        /// <summary>
        /// ReadTable
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public string ReadStockStatusTable()
        {

            try
            {

                IRfcFunction readTable = _ecc.Repository.CreateFunction("RFC_READ_TABLE");

                // we want to query table KNA1
                readTable.SetValue("QUERY_TABLE", "LQUA");

                // fields will be separated by comma
                readTable.SetValue("DELIMITER", ",");
                readTable.SetValue("NO_DATA", string.Empty);
                readTable.SetValue("ROWSKIPS", 0);
                readTable.SetValue("ROWCOUNT", 10); // All matching rows

                // Parameter table FIELDS contains the columns you want to receive

                IRfcTable fieldsTable = readTable.GetTable("FIELDS");
                fieldsTable.Append();
                fieldsTable.SetValue("FIELDNAME", "MCHB");
                //fieldsTable.Append();
                //fieldsTable.SetValue("FIELDNAME", "WERKS");
                //fieldsTable.Append();
                //fieldsTable.SetValue("FIELDNAME", "LGORT");
                //fieldsTable.Append();
                //fieldsTable.SetValue("FIELDNAME", "CHARG");
                //fieldsTable.Append();
                //fieldsTable.SetValue("FIELDNAME", "LGNUM");
                //fieldsTable.Append();
                //fieldsTable.SetValue("FIELDNAME", "LGTYP");
                //fieldsTable.Append();
                //fieldsTable.SetValue("FIELDNAME", "LGPLA");
                //fieldsTable.Append();
                //fieldsTable.SetValue("FIELDNAME", "GESME");
                //fieldsTable.Append();
                //fieldsTable.SetValue("FIELDNAME", "VERME");
                //fieldsTable.Append();
                //fieldsTable.SetValue("FIELDNAME", "MEINS");
                //fieldsTable.Append();
                //fieldsTable.SetValue("FIELDNAME", "BESTQ");
                //fieldsTable.Append();
                //fieldsTable.SetValue("FIELDNAME", "VFDAT");

                // the table OPTIONS contains the WHERE condition(s) of your query
                // here a single condition, KUNNR is to be 0012345600
                // several conditions have to be concatenated in ABAP syntax, for instance with AND or OR

              
                IRfcTable optsTable = readTable.GetTable("OPTIONS");
                optsTable.Append();
                optsTable[0].SetValue("TEXT", "MATNR EQ 'P10-0068-02'");



                RfcSessionManager.BeginContext(_ecc);
                readTable.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);


              

                IRfcTable dataTable = readTable.GetTable("DATA");

                if(dataTable.Count > 0)
                {
                    foreach (IRfcStructure dataRow in dataTable)
                    {
                        string data = dataRow.GetString("WA");
                        string[] columns = data.Split(',');
                    }
                }
                else
                {
                    var s = "No data found";
                }

            }
            catch(RfcAbapException ex)
            {
                var s = ex.Message;
            }
            catch (Exception ex)
            {
                var s = ex.Message;
            }
                   

            return "";
        }




        #region Wahrehouse Stock .....................................................................................................................................


        private void CheckBapiReturn(IRfcFunction rfcCreateBapi) 
        {

            foreach (IRfcStructure returnStructure in rfcCreateBapi.GetTable("RETURN"))
            {
                string type = returnStructure.GetString("TYPE");
                string message = returnStructure.GetString("MESSAGE");
                if (type == "E" || type == "A")
                {
                    throw new Exception($"BAPI returned an error: {message}");
                }
            }
        }

        /// <summary>
        /// Returns the stock status for a given material number.
        /// </summary>
        public StockStatusList GetStockSLocBin()
        {
            StockStatusList stockList = null;

            try
            {
                IRfcFunction rfcCreateBapi = _ecc.Repository.CreateFunction("BAPI_WHSE_STOCK_GET_LIST");

                rfcCreateBapi.SetValue("PLANT", "1200");
                rfcCreateBapi.SetValue("WAREHOUSENUMBER", "AME");
                rfcCreateBapi.SetValue("MATERIAL", "P10-0068-02");

                RfcSessionManager.BeginContext(_ecc);
                rfcCreateBapi.Invoke(_ecc);

                CheckBapiReturn(rfcCreateBapi);

                IRfcTable stockKeys = rfcCreateBapi.GetTable("STOCKKEY");
                if(stockKeys.RowCount == 0)
                         throw new Exception("No warehouse stock found.");

                stockList = new StockStatusList();

                foreach (IRfcStructure stockKey in stockKeys)
                {
                    IRfcFunction detail = _ecc.Repository.CreateFunction("BAPI_WHSE_STOCK_GET_DETAIL");
                    detail.SetValue("WHSENUMBER", stockKey.GetString("WHSENUMBER"));
                    detail.SetValue("QUANT", stockKey.GetString("QUANT"));
                    
                    detail.Invoke(_ecc);

                    CheckBapiReturn(detail);

                    IRfcTable stockDetails = detail.GetTable("STOCKDATA");

                    foreach (IRfcStructure detailRow in stockDetails)
                    {
                        string material = detailRow.GetString("MATERIAL");
                        string batch = detailRow.GetString("BATCH");
                        string plant = detailRow.GetString("PLANT");
                        string storageLocation = detailRow.GetString("STGE_LOC");
                        string storageType = detailRow.GetString("STGE_TYPE");
                        string storagebin = detailRow.GetString("STGE_BIN");
                        decimal totalStock = detailRow.GetDecimal("STOCK");
                        decimal availableStock = detailRow.GetDecimal("AVAIL_STCK");
                        string uom = detailRow.GetString("BASE_UOM");

                        stockList.Add(new StockStatusData { Material = material, Batch = batch, StorageLoc = storageLocation, Bin = storagebin, AvailableStock = availableStock.ToString(), Uom = uom });
                    }
                    
                       
                        // Process the retrieved stock details as needed
                    
                }

                RfcSessionManager.EndContext(_ecc);
            }
            catch (Exception ex)
            {
                var msg = ex.Message;
            }

            return stockList;
        }
        #endregion

        /// <summary>
        /// ProductionOrderProposal
        /// </summary>
        public ActivityTT[] ProductionOrderProposal(Confirmation timeTicket)
        {

            ActivityTT[] activities = new ActivityTT[6];

            try
            {
                IRfcFunction rfcCreateConf = _ecc.Repository.CreateFunction("BAPI_PRODORDCONF_GET_TT_PROP");

                // Get the PROPOSE structure and set Activity flag
                var p = rfcCreateConf.GetStructure("PROPOSE");
                p.SetValue("ACTIVITY", "X");
                p.SetValue("PERSONNEL", "X");

                // Fill Export Structures for the FunctionModule
                IRfcTable ltTimeticket = rfcCreateConf.GetTable("TIMETICKETS");
                ltTimeticket.Insert();
                ltTimeticket.SetValue("ORDERID", timeTicket.WorkOrder.PadLeft(12, '0'));
                ltTimeticket.SetValue("OPERATION", timeTicket.Operation.PadLeft(4, '0'));
                ltTimeticket.SetValue("PLANT", timeTicket.PlantCode);
                ltTimeticket.SetValue("CONF_QUAN_UNIT", "EA");
                ltTimeticket.SetValue("YIELD", timeTicket.Yield);
                ltTimeticket.SetValue("SCRAP", timeTicket.Scrap);
                ltTimeticket.SetValue("REWORK", timeTicket.Rework);

                RfcSessionManager.BeginContext(_ecc);
                rfcCreateConf.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                activities[0] = new ActivityTT() { Activity = Convert.ToDecimal(ltTimeticket[0].GetString("CONF_ACTIVITY1")), UOM = ltTimeticket[0].GetString("CONF_ACTI_UNIT1")};
                activities[1] = new ActivityTT() { Activity = Convert.ToDecimal(ltTimeticket[0].GetString("CONF_ACTIVITY2")), UOM = ltTimeticket[0].GetString("CONF_ACTI_UNIT2")};
                activities[2] = new ActivityTT() { Activity = Convert.ToDecimal(ltTimeticket[0].GetString("CONF_ACTIVITY3")), UOM = ltTimeticket[0].GetString("CONF_ACTI_UNIT3")};
                activities[3] = new ActivityTT() { Activity = Convert.ToDecimal(ltTimeticket[0].GetString("CONF_ACTIVITY4")), UOM = ltTimeticket[0].GetString("CONF_ACTI_UNIT4")};
                activities[4] = new ActivityTT() { Activity = Convert.ToDecimal(ltTimeticket[0].GetString("CONF_ACTIVITY5")), UOM = ltTimeticket[0].GetString("CONF_ACTI_UNIT5")};
                activities[5] = new ActivityTT() { Activity = Convert.ToDecimal(ltTimeticket[0].GetString("CONF_ACTIVITY6")), UOM = ltTimeticket[0].GetString("CONF_ACTI_UNIT6")};
            }
            catch (Exception ex)
            {
                var s = ex.Message;
            
            }

            return activities;
        }

        // <summary>
        // Production Order Confirmation
        // Steps:
        // 1) First you call BAPI_PRODORDCONF_GET_HDR_PROP
        // 2) Then you must update the field ENTRY_QNT from the internal table you pass in to "goodsmovements" because function BAPI_PRODORDCONF_GET_HDR_PROP wipes that field out and you will miss the posting without this filled
        // 3) Then you call BAPI_PRODORDCONF_CREATE_HDR with the same internal table you got back from the first function inclusive of you putting back ENTRY_QNT.
        // 4) Commit work and wait.
        //So, in summary, the first fm is needed and the first fm changes some fields in the "goodsmovements" internal table that you really need to get the posting to work in the second fm.
        //And one more thing, the exact function that an earlier posted referenced to find out that both of the functions in this note were called together is: PP_CATT_CONFBAPI_HDR.

        public string[] ProductionConfirmation(Confirmation timeTicket)
        {
            string[] confirmationInfo = new string[3];

            try
            {

                var orderId = timeTicket.WorkOrder.PadLeft(12, '0');
                var operation = timeTicket.Operation.PadLeft(4, '0');



                // Get Activity proposals and update time ticket fields
                var activityList =  ProductionOrderProposal(timeTicket);


                IRfcFunction rfcCreateConf = _ecc.Repository.CreateFunction("BAPI_PRODORDCONF_CREATE_TT");
            
                IRfcFunction funcCommit = _ecc.Repository.CreateFunction("BAPI_TRANSACTION_COMMIT");
                funcCommit.SetValue("WAIT", "X");
                                

                // Fill Export Structures for the FunctionModule
                IRfcTable ltTimeticket = rfcCreateConf.GetTable("TIMETICKETS");
                ltTimeticket.Insert();
                ltTimeticket.SetValue("ORDERID", orderId);
                ltTimeticket.SetValue("OPERATION", operation);
                //ltTimeticket.SetValue("PERS_NO", timeTicket.PersonnelNo);
                ltTimeticket.SetValue("NO_OF_EMPLOYEE", timeTicket.EmployeeCnt);
                //ltTimeticket.SetValue("TIMEID_NO", timeTicket.TimeId_No);
                ltTimeticket.SetValue("POSTG_DATE", Convert.ToDateTime(timeTicket.PostingDate));
                ltTimeticket.SetValue("PLANT", timeTicket.PlantCode);
                ltTimeticket.SetValue("CONF_QUAN_UNIT", timeTicket.ConfirmationUnits);
                ltTimeticket.SetValue("YIELD", timeTicket.Yield);
                ltTimeticket.SetValue("REWORK", timeTicket.Rework);
                ltTimeticket.SetValue("CONF_TEXT", timeTicket.ConfirmationTxt);


                // Don't send the Total Scrap Qty or Scrap reason on the first TT confirmation
                ltTimeticket.SetValue("SCRAP", timeTicket.Scrap);
                ltTimeticket.SetValue("DEV_REASON", timeTicket.ScrapReasonCode);


                // Final Confirmation 
                if (timeTicket.Final_Conf)
                {
                    ltTimeticket.SetValue("CLEAR_RES", "X");  // Clear open reservations
                    ltTimeticket.SetValue("FIN_CONF", "X");   // Set Final Confirmation 
                }

                ltTimeticket.SetValue("CONF_ACTIVITY1", activityList[0].Activity); // Machine Setup Time
                ltTimeticket.SetValue("CONF_ACTI_UNIT1", activityList[0].UOM);

                ltTimeticket.SetValue("CONF_ACTIVITY2", activityList[1].Activity);
                ltTimeticket.SetValue("CONF_ACTI_UNIT2", activityList[1].UOM);

                ltTimeticket.SetValue("CONF_ACTIVITY3", activityList[2].Activity);
                ltTimeticket.SetValue("CONF_ACTI_UNIT3", activityList[2].UOM);

                ltTimeticket.SetValue("CONF_ACTIVITY4", activityList[3].Activity);
                ltTimeticket.SetValue("CONF_ACTI_UNIT4", activityList[3].UOM);

                ltTimeticket.SetValue("CONF_ACTIVITY5", activityList[4].Activity);
                ltTimeticket.SetValue("CONF_ACTI_UNIT5", activityList[4].UOM);

                ltTimeticket.SetValue("CONF_ACTIVITY6", activityList[5].Activity);
                ltTimeticket.SetValue("CONF_ACTI_UNIT6", activityList[5].UOM);

                ltTimeticket.SetValue("EX_CREATED_BY", timeTicket.CreatedBy);
                ltTimeticket.SetValue("EX_CREATED_DATE", timeTicket.PostingDate);

                ltTimeticket.SetValue("EX_CREATED_TIME", timeTicket.PostingDate.GetDateTimeFormats()[113]); // hh:mm:ss

                ltTimeticket.SetValue("EXEC_FIN_DATE", timeTicket.PostingDate);
                ltTimeticket.SetValue("EXEC_FIN_TIME", timeTicket.PostingDate.GetDateTimeFormats()[113]); // hh:mm:ss

                ltTimeticket.SetValue("LOGDATE", Convert.ToDateTime(timeTicket.PostingDate));
                ltTimeticket.SetValue("LOGTIME", timeTicket.PostingDate.GetDateTimeFormats()[113]); // hh:mm:ss


                #region Link Goods Movements to Time Ticket ..................................................................
              
                IRfcTable movements = rfcCreateConf.GetTable("GOODSMOVEMENTS");
                IRfcTable links = rfcCreateConf.GetTable("LINK_CONF_GOODSMOV");

                // Just Test data ...
                var componentList = new[]
                {
                    new {Material ="8650-W", Quantity="3.000", Unit ="EA", Plant = "1200", StorageLocation = "1010", Batch = "NB",  whStype="116", whSBin ="" },
                    new {Material ="8710-L", Quantity="2.000", Unit ="EA", Plant = "1200", StorageLocation = "1010", Batch = "NB", whStype="116", whSBin ="" },
                };


                foreach (var component in componentList)
                {
                    movements.Append();
                    IRfcStructure movement = movements[movements.RowCount - 1];

                    // Fill Export Structures for the FunctionModule
                    movement.SetValue("MATERIAL", component.Material);
                    movement.SetValue("PLANT", component.Plant);
                    movement.SetValue("STGE_LOC", component.StorageLocation);
                    movement.SetValue("BATCH", component.Batch);
                    movement.SetValue("MOVE_TYPE", "261"); // Goods Issue for Order.
                    movement.SetValue("MVT_IND", "");      // Blank for goods issue
                    movement.SetValue("ENTRY_QNT", component.Quantity);
                    movement.SetValue("ENTRY_UOM", component.Unit);
                    movement.SetValue("STGE_TYPE", component.whStype);
                    movement.SetValue("STGE_BIN", component.whSBin);
                    movement.SetValue("ORDERID", orderId);

                    // Set WITHRAWN = X for all components to indicate that they are withdrawn from stock
                    if (timeTicket.Final_Conf)
                    {
                        movement.SetValue("WITHDRAWN", "X");
                    }

                    links.Append();  // Now append the link table for the goods movement
                    IRfcStructure link = links[links.RowCount - 1];

                    link.SetValue("INDEX_CONFIRM", 1);  // The single TIMETICKETS row
                    link.SetValue("INDEX_GOODSMOV", movements.RowCount);  // The current row in the GOODSMOVEMENTS table
                }

                #endregion


                RfcSessionManager.BeginContext(_ecc);
                rfcCreateConf.Invoke(_ecc);
                funcCommit.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                try
                {
                    IRfcTable retTable = rfcCreateConf.GetTable("DETAIL_RETURN");

  
                    // Check return table for confirmation number
                    if (retTable.RowCount > 0)
                    {
                        // Type will be I = Information or E = Error
                        if (retTable[0].GetString("TYPE") == "I")
                        {
                            confirmationInfo[0] = string.Empty;
                            confirmationInfo[1] = $"{retTable[0].GetString("CONF_NO")}";
                            confirmationInfo[2] = $"{retTable[0].GetString("CONF_CNT")}";
                        }
                        else
                        {
                            throw new Exception($"{retTable[0].GetString("MESSAGE")}");
                        }

                    }
                }
                catch (RfcInvalidStateException e)
                {
                    // The function module returned an ABAP exception, an ABAP message
                    // or an ABAP class-based exception...
                    throw new Exception($"RfcAbapBaseException: {e.Message}");

                }

            }
            catch (RfcCommunicationException ex)
            {
                confirmationInfo[0] = "ERROR";
                confirmationInfo[1] = $"RfcCommunicationException: {ex.Message}";
                confirmationInfo[2] = string.Empty;
            }
            catch (RfcLogonException ex)
            {
                confirmationInfo[0] = "ERROR";
                confirmationInfo[1] = $"RfcLogonException: {ex.Message}";
                confirmationInfo[2] = string.Empty;
            }
            catch (RfcAbapRuntimeException ex)
            {
                // serious problem on ABAP system side...
                confirmationInfo[0] = "ERROR";
                confirmationInfo[1] = $"RfcAbapRuntimeException: {ex.Message}";
                confirmationInfo[2] = string.Empty;
            }
            catch (RfcAbapBaseException ex)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...

                confirmationInfo[0] = "ERROR";
                confirmationInfo[1] = $"RfcAbapBaseException: {ex.Message}";
                confirmationInfo[2] = string.Empty;
            }

            catch (Exception ex)
            {
                confirmationInfo[0] = "ERROR";
                confirmationInfo[1] = $"RfcException: {ex.Message}";
                confirmationInfo[2] = string.Empty;
            }
        

            return confirmationInfo;
        }
        
        /// <summary>
        /// Get_Prod_Order_Detail
        /// </summary>
        /// <param name="orderNumber"></param>
        /// <returns></returns>
        public ProductionOrderDetail GetProductionOrderDetail(string orderNumber)
        {
            ProductionOrderDetail prdOrderData = null;

            try
            {


                IRfcFunction funcBapi = _ecc.Repository.CreateFunction("BAPI_PRODORD_GET_DETAIL");
                funcBapi.SetValue("NUMBER", orderNumber);

                // Determine what tables to return
                IRfcStructure structHeader = funcBapi.GetStructure("ORDER_OBJECTS");
                structHeader.SetValue("HEADER", 'X');
                structHeader.SetValue("POSITIONS", 'X');
                structHeader.SetValue("COMPONENTS", 'X');
                //structHeader.SetValue("TRIGGER_POINTS", 'X');
                //structHeader.SetValue("BAPI_ORDER_ITEM", 'X');
                // structHeader.SetValue("SEQUENCES", 'X');
                structHeader.SetValue("OPERATIONS", 'X');
                // structHeader.SetValue("PROD_REL_TOOLS", 'X');

                funcBapi.SetValue("ORDER_OBJECTS", structHeader);
                funcBapi.SetValue("COLLECTIVE_ORDER", 'X');

                // Execute function
                RfcSessionManager.BeginContext(_ecc);
                funcBapi.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                IRfcStructure Return = funcBapi.GetStructure("RETURN");

                IRfcTable header = funcBapi.GetTable("HEADER");            // HEADER TABLE
                IRfcTable position = funcBapi.GetTable("POSITION");        // POSITIONS TABLE
                IRfcTable components = funcBapi.GetTable("COMPONENT");     // COMPONENTS TABLE
                IRfcTable operations = funcBapi.GetTable("OPERATION");     // OPERATIONS TABLE

                // Header
                prdOrderData = new ProductionOrderDetail()
                {
                        AUFNR = header.GetString("ORDER_NUMBER"),
                        WERKS = header.GetString("PRODUCTION_PLANT"),
                        PLNBEZ = header.GetString("MATERIAL"),
                        GLTRP = header.GetString("FINISH_DATE"),
                        GSTRP = header.GetString("START_DATE"),
                        GAMNG = header.GetString("TARGET_QUANTITY"),
                        GMEIN = header.GetString("UNIT"),
                        MATXT = header.GetString("MATERIAL_TEXT"),
                        CHARG = header.GetString("BATCH"),
                        IGMNG = header.GetString("CONFIRMED_QUANTITY"),
                        LGORT = position.GetString("STORAGE_LOCATION"),
                        AUFART = position.GetString("ORDER_TYPE"),
                        ComponentList = new CompList(),
                        OperationList = new OpList()
                };

                // Load Components
                foreach (var c in components.Select(comp => new Component()
                {
                    OPER = comp.GetString("OPERATION"),
                    MATNR = comp.GetString("MATERIAL"),
                    MAKTX = comp.GetString("MATERIAL_DESCRIPTION"),
                    ENTRY_QUANTITY = Convert.ToDouble(comp.GetString("ENTRY_QUANTITY")),
                    REQ_QUAN = Convert.ToDouble(comp.GetString("REQ_QUAN")),
                    BASE_UOM = comp.GetString("BASE_UOM"),
                    STORAGE_LOCATION = comp.GetString("STORAGE_LOCATION"),
                    RSNUM = comp.GetString("RESERVATION_NUMBER"),
                    RSPOS = comp.GetString("RESERVATION_ITEM"),
                    SOBKZ = comp.GetString("SPECIAL_STOCK"),
                    BACKFLUSH = comp.GetString("BACKFLUSH"),
                    BATCH = comp.GetString("BATCH")
                }))
                {
                    prdOrderData.ComponentList.Add(c);
                }

                // Load Operations
                foreach (var c in operations.Select(op => new Operation()
                {
                    Routing_No = op.GetString("ROUTING_NO"),
                    Counter = op.GetString("COUNTER"),
                    Sequence_No = op.GetString("SEQUENCE_NO"),
                    Conf_No = op.GetString("CONF_NO"),
                    Operation_No = op.GetString("OPERATION_NUMBER"),
                    Description = op.GetString("DESCRIPTION"),
                    Unit = op.GetString("UNIT"),
                    Quantity = op.GetString("QUANTITY"),
                    Scrap = op.GetString("SCRAP"),
                    Work_Center = op.GetString("WORK_CENTER"),
                    Work_Center_Text = op.GetString("WORK_CENTER_TEXT")
                 }))
                {
                    prdOrderData.OperationList.Add(c);
                }



            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }



            return prdOrderData;
        }
        
        /// <summary>
        /// GetWorkcenterFormulaCalc
        /// </summary>
        public void GetWorkcenterFormulaCalc()
        {
            //TODO Does not work

            // Work center formulas: calculate costing quantity structure 
            IRfcFunction materialApi = _ecc.Repository.CreateFunction("CR_WORKCENTER_FORMULA_CALC");

            materialApi.SetValue("ARBID", "CL-FEMUR");  // WorkCenter
            materialApi.SetValue("OP", "25");           // Operation
            materialApi.SetValue("VGW", "4");           // Index of the confirmation (1-6)
            materialApi.SetValue("DATE", "04/26/2021"); // Date

            RfcSessionManager.BeginContext(_ecc);
            materialApi.Invoke(_ecc);
            RfcSessionManager.EndContext(_ecc);

            IRfcStructure Return = materialApi.GetStructure("RETURN");
          
        }
           

        /// <summary>
        ///  GetProductionOrder
        /// </summary>
        /// <param name="aufnr">The Production Order Number</param>
        /// <returns></returns>
        public ProductionOrderHeader GetProductionOrderHeader(string aufnr)
        {

            ProductionOrderHeader prdOrderData = null;

            try
            {
 
                IRfcFunction materialApi = _ecc.Repository.CreateFunction("RFC_READ_TABLE");

                materialApi.SetValue("QUERY_TABLE", "ENT5233");
                materialApi.SetValue("DELIMITER", ",");
                materialApi.SetValue("NO_DATA", " ");

                IRfcTable options = materialApi.GetTable("OPTIONS");
                IRfcTable data = materialApi.GetTable("DATA");
                IRfcTable fields = materialApi.GetTable("FIELDS");


                options.Append();
                options[0].SetValue("TEXT", $"(AUFNR EQ '{aufnr}')");


                fields.Append();
                fields[0].SetValue("FIELDNAME", "WERKS");     // Plant

                fields.Append();
                fields[1].SetValue("FIELDNAME", "AUFNR");     // Order Number

                fields.Append();
                fields[2].SetValue("FIELDNAME", "PLNBEZ");     // Material Number

                fields.Append();
                fields[3].SetValue("FIELDNAME", "GAMNG");     // Planned Qty

                fields.Append();
                fields[4].SetValue("FIELDNAME", "GMEIN");     // Uom

                fields.Append();
                fields[5].SetValue("FIELDNAME", "GSTRP");     // Start Date

                fields.Append();
                fields[6].SetValue("FIELDNAME", "GLTRP");     // End Date

                fields.Append();
                fields[7].SetValue("FIELDNAME", "IGMNG");     // Confirmed Qty

                RfcSessionManager.BeginContext(_ecc);
                materialApi.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

 
                string[] rowData = data.GetString(0).Split(',');

                prdOrderData = new ProductionOrderHeader()
                {
                    WERKS = rowData[0],
                    AUFNR = rowData[1],
                    PLNBEZ = rowData[2],
                    GAMNG = rowData[3],
                    GMEIN = rowData[4],
                    GSTRP = Convert.ToDateTime($"{rowData[5].Substring(4, 2)}/{rowData[5].Substring(6, 2)}/{rowData[5].Substring(0, 4)} 00:00:00"),
                    GLTRP = Convert.ToDateTime($"{rowData[6].Substring(4, 2)}/{rowData[6].Substring(6, 2)}/{rowData[6].Substring(0, 4)} 00:00:00"),
                    IGMNG = rowData[7]
                };

                //  $"{rowData[5].Substring(4, 2)}/{rowData[5].Substring(6, 2)}/{rowData[5].Substring(0, 4)}",
                // $"{rowData[6].Substring(4, 2)}/{rowData[6].Substring(6, 2)}/{rowData[6].Substring(0, 4)}",



            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }


            return prdOrderData;

        }
        
        /// <summary>
        /// GetOperationProcessingTime 
        /// Returns OP runtime
        /// </summary>
        /// <param name="aufnr">The Production Order Number</param>
        /// <param name="vornr">The Operation Number</param>
        /// <returns></returns>
        public OrderOperationData GetOperationProcessingData(string aufnr, string vornr)
        {

            OrderOperationData orderOperationData = null;

            try
            {

                IRfcFunction materialApi = _ecc.Repository.CreateFunction("RFC_READ_TABLE");

                materialApi.SetValue("QUERY_TABLE", "S022");
                materialApi.SetValue("DELIMITER", ",");
                materialApi.SetValue("NO_DATA", " ");

                IRfcTable options = materialApi.GetTable("OPTIONS");
                IRfcTable data = materialApi.GetTable("DATA");
                IRfcTable fields = materialApi.GetTable("FIELDS");

                options.Append();
                options[0].SetValue("TEXT", $"(AUFNR EQ '{aufnr}' AND VORNR EQ '{vornr}')");

                fields.Append();
                fields[0].SetValue("FIELDNAME", "MATNR");     // Material 

                fields.Append();
                fields[1].SetValue("FIELDNAME", "WERKS");     // Plant
                
                fields.Append();
                fields[2].SetValue("FIELDNAME", "ARBPL");     // Work Center

                fields.Append();
                fields[3].SetValue("FIELDNAME", "BEARZ");     // Operation Processing Time

                fields.Append();
                fields[4].SetValue("FIELDNAME", "BEAZE");     // Operation Processing Time UOM

                fields.Append();
                fields[5].SetValue("FIELDNAME", "S_DFZ");     // Target execution time

                fields.Append();
                fields[6].SetValue("FIELDNAME", "I_DFZ");     // Actual execution time


                RfcSessionManager.BeginContext(_ecc);
                materialApi.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                string[] rowData = data.GetString(0).Split(',');

                orderOperationData = new OrderOperationData()
                {
                   Matnr = rowData[0],
                   Werks = rowData[1],
                   Arbpl = rowData[2],
                   Bearz = rowData[3],
                   Beaze = rowData[4]
                };


            }
            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }

            return orderOperationData;

        }

        
        /// <summary>
        /// GoodsReciept
        /// </summary>
        /// <param name="header"></param>
        /// <param name="item"></param>
        /// <param name="mvType"></param>
        /// <returns></returns>
        public string GoodsReciept(GoodsMvt_Header header, GoodsMvt_Item item, GM_Movement_Type mvType)
        {
            string matDocNumber = String.Empty;

            try
            {
                // Goods movement code 01
                var gmCode = $"{(int)Enums.GM_Transaction_Code.MB31:0#}";  // Needs to be MB1A for Goods Issue

                // Goods Movement Type 101 or 102
                var mvtType = $"{(int)mvType}";


                IRfcFunction funcBapi = _ecc.Repository.CreateFunction("BAPI_GOODSMVT_CREATE");

                IRfcFunction funcCommit = _ecc.Repository.CreateFunction("BAPI_TRANSACTION_COMMIT");
                funcCommit.SetValue("WAIT", "X");


                // Fill Export Structures for the FunctionModule
                IRfcStructure structHeader = funcBapi.GetStructure("GOODSMVT_HEADER");
                structHeader.SetValue("DOC_DATE", header.bldat);       // Document Date 
                structHeader.SetValue("PSTNG_DATE", header.budat);     // Posting Date
                structHeader.SetValue("HEADER_TXT", header.bktxt);     // HeaderText 
                structHeader.SetValue("REF_DOC_NO", header.xblnr);     // Reference Document number 
                structHeader.SetValue("PR_UNAME", header.usname);      // UserName


                IRfcStructure structCode = funcBapi.GetStructure("GOODSMVT_CODE");
                structCode.SetValue("GM_CODE", gmCode);                //  Use MB1B Transfer posting

                // Fill Table Items   
                IRfcTable table = funcBapi.GetTable("GOODSMVT_ITEM");
                table.Insert();
                table.SetValue("MATERIAL", item.matnr);                //  Material
                table.SetValue("PLANT", item.werks);                   //  Plant code 
                table.SetValue("STGE_LOC", item.lgort_dest);           //  Storage Location 
                table.SetValue("ORDERID", item.aufnr);                 //  Order No
                table.SetValue("BATCH", item.charg);                   //  Batch No
                table.SetValue("MOVE_TYPE", mvtType);                  //  Movement type 
                table.SetValue("ENTRY_QNT", item.erfmg);               //  Qty      
                table.SetValue("ENTRY_UOM", item.erfme);               //  Units     
                table.SetValue("MVT_IND", item.kzbew);                 //  Movement indicator "F" = production order
                table.SetValue("PROD_DATE", header.budat);             //  Production Date. Set equal to header posting date                                  
                                                                       //   table.SetValue("EXPIRYDATE", item.sled);          //  Shelf Life Expiration Date


                RfcSessionManager.BeginContext(_ecc);
                funcBapi.Invoke(_ecc);
                funcCommit.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                // Get the Return table
                IRfcTable retTable = funcBapi.GetTable("RETURN");

                // Check return table for po number
                if (retTable.RowCount > 0)
                {

                    if (retTable[0].GetString("TYPE") == "E")
                    {
                        throw new Exception($"{retTable[0].GetString("MESSAGE")}");
                    }

                }
                else
                {
                    // Get the material document number
                    IRfcStructure headRetorno = funcBapi.GetStructure("GOODSMVT_HEADRET");
                    matDocNumber = headRetorno.GetString("MAT_DOC");
                }

            }

            catch (RfcCommunicationException e)
            {
                throw new Exception($"RfcCommunicationException: {e.Message}");

            }
            catch (RfcLogonException e)
            {
                throw new Exception($"RfcLogonException: {e.Message}");

            }
            catch (RfcAbapRuntimeException e)
            {
                // serious problem on ABAP system side...
                throw new Exception($"RfcAbapRuntimeException: {e.Message}");

            }
            catch (RfcAbapBaseException e)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                throw new Exception($"RfcAbapBaseException: {e.Message}");

            }

            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }



            return matDocNumber;
        }

        /// <summary>
        /// GoodsIssue
        /// </summary>
        /// <param name="header"></param>
        /// <param name="item"></param>
        /// <param name="mvType"></param>
        /// <returns></returns>
        public string[] GoodsIssue(GoodsMvt_Header header, GoodsMvt_Item item, GM_Movement_Type mvType)
        {
            string[] confirmationInfo = new string[3];

            //Goods movement code 01
            var gmCode = $"{(int)Enums.GM_Transaction_Code.MB1A:0#}";  //  MB1A for Goods Issue

            // Goods Movement Type 261 or 262
            var mvtType = $"{(int)mvType}";


            try
            {
  
                IRfcFunction funcBapi = _ecc.Repository.CreateFunction("BAPI_GOODSMVT_CREATE");

                IRfcFunction funcCommit = _ecc.Repository.CreateFunction("BAPI_TRANSACTION_COMMIT");
                funcCommit.SetValue("WAIT", "X");

                // Fill Export Structures for the FunctionModule
                IRfcStructure structHeader = funcBapi.GetStructure("GOODSMVT_HEADER");
                structHeader.SetValue("DOC_DATE", header.bldat);       // Document Date 
                structHeader.SetValue("PSTNG_DATE", header.budat);     // Posting Date
                structHeader.SetValue("HEADER_TXT", header.bktxt);     // HeaderText 
                structHeader.SetValue("REF_DOC_NO", header.xblnr);     // Reference Document number  (ie order number?)
                structHeader.SetValue("PR_UNAME", header.usname);      // UserName


                IRfcStructure structCode = funcBapi.GetStructure("GOODSMVT_CODE");
                structCode.SetValue("GM_CODE", gmCode);                //  Use MB1A Goods Issues

                // Fill Table Items   
                IRfcTable table = funcBapi.GetTable("GOODSMVT_ITEM");
                table.Insert();
                  
                table.SetValue("MATERIAL", item.matnr);                //  Material
                table.SetValue("PLANT", item.werks);                   //  Plant code 
                table.SetValue("STGE_LOC", item.lgort_orgin);          //  Storage Location 
                table.SetValue("ORDERID", item.aufnr);                 //  Order No
                table.SetValue("BATCH", item.charg);                   //  Batch No
                table.SetValue("MOVE_TYPE", mvtType);                  //  Movement type 
                table.SetValue("ENTRY_QNT", item.erfmg);               //  Qty      
                table.SetValue("ENTRY_UOM", item.erfme);               //  Units     
                //table.SetValue("MVT_IND", item.kzbew);               //  Movement indicator "F" = production order
                table.SetValue("PROD_DATE", header.budat);             //  Production Date. Set equal to header posting date                                  
            //  table.SetValue("EXPIRYDATE", item.sled);               //  Shelf Life Expiration Date


                RfcSessionManager.BeginContext(_ecc);
                funcBapi.Invoke(_ecc);
                funcCommit.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);

                // Get the Return table
                IRfcTable retTable = funcBapi.GetTable("RETURN");

                // Check return table for errors 
                if (retTable.RowCount > 0)
                {
                    if (retTable[0].GetString("TYPE") == "E")
                    {
                        throw new Exception($"{retTable[0].GetString("MESSAGE")}");
                    }
                }
                else
                {
                    // Get the material document number
                    IRfcStructure retStruc = funcBapi.GetStructure("GOODSMVT_HEADRET");

                    confirmationInfo[0] = string.Empty;
                    confirmationInfo[1] = retStruc.GetString("MAT_DOC");
                    confirmationInfo[2] = string.Empty;
                }

            }

            catch (RfcCommunicationException ex)
            {
                confirmationInfo[0] = "ERROR";
                confirmationInfo[1] = $"RfcCommunicationException: {ex.Message}\n Goods Issue {mvtType}";
                confirmationInfo[2] = string.Empty;
            }
            catch (RfcLogonException ex)
            {
                confirmationInfo[0] = "ERROR";
                confirmationInfo[1] = $"RfcLogonException: {ex.Message}\n Goods Issue {mvtType}";
                confirmationInfo[2] = string.Empty;
            }
            catch (RfcAbapRuntimeException ex)
            {
                // serious problem on ABAP system side...
                confirmationInfo[0] = "ERROR";
                confirmationInfo[1] = $"RfcAbapRuntimeException: {ex.Message}\n Goods Issue {mvtType}";
                confirmationInfo[2] = string.Empty;
            }
            catch (RfcAbapBaseException ex)
            {
                // The function module returned an ABAP exception, an ABAP message
                // or an ABAP class-based exception...
                
                confirmationInfo[0] = "ERROR";
                confirmationInfo[1] = $"RfcAbapBaseException: {ex.Message}\n Goods Issue {mvtType}";
                confirmationInfo[2] = string.Empty;
            }

            catch (Exception ex)
            {
                confirmationInfo[0] = "ERROR";
                confirmationInfo[1] = $"RfcException: {ex.Message}\n Goods Issue {mvtType}";
                confirmationInfo[2] = string.Empty;
            }

            return confirmationInfo;
        }

        #endregion


        #region DMS .............................................................................................................






        /// <summary>
        /// GetDocumentList
        /// </summary>
        public void GetDocumentList()
        {
            IRfcFunction funcBapi = _ecc.Repository.CreateFunction("BAPI_DOCUMENT_GETLIST");


            // Fill Export Structures for the FunctionModule
            //IRfcStructure structHeader = funcBapi.GetStructure("DOCNUMBERSELECTION");
            //structHeader.SetValue("SIGN","");                    // Inclusion/exclusion criterion SIGN for range tables 
            //structHeader.SetValue("OPTION", "");                 // Selection operator OPTION for range tables 
            //structHeader.SetValue("DOCUMENTNUMBER_LOW", "");     // Document number
            //structHeader.SetValue("DOCUMENTNUMBER_HIGH", "");    // Document number



            
            // Fill Export Structures for the FunctionModule
            IRfcStructure structHeader = funcBapi.GetStructure("BAPI_DOC_DRAW");
            structHeader.SetValue("DOCUMENTNUMBER", "");         // Document number
            structHeader.SetValue("DESCRIPTION", "");            // Selection operator OPTION for range tables 



        }


        public void GetDocument()
        {
            var documentNumber = "0000000000000010000001042";
            var documentPart = "000";
            var documentVersion = "00";
            var documentType = "IPS";

            try
            {
                IRfcFunction funcBapi = _ecc.Repository.CreateFunction("ZBAPI_DOCUMENT_GETDETAIL2");

                IRfcFunction funcCommit = _ecc.Repository.CreateFunction("BAPI_TRANSACTION_COMMIT");
                funcCommit.SetValue("WAIT", "X");

                funcBapi.SetValue("DOCUMENTTYPE", documentType);
                funcBapi.SetValue("DOCUMENTNUMBER", documentNumber);
                funcBapi.SetValue("DOCUMENTPART", documentPart);
                funcBapi.SetValue("DOCUMENTVERSION", documentVersion);
                funcBapi.SetValue("GETACTIVEFILES", 'X');
                funcBapi.SetValue("GETDOCFILES", 'X');
                //funcBapi.SetValue("GETLONGTEXTS", 'X');
                //funcBapi.SetValue("GETOBJECTLINKS", 'X');
                //funcBapi.SetValue("GETCOMPONENTS", 'X');
                funcBapi.SetValue("GETDOCDESCRIPTIONS", 'X');
                //funcBapi.SetValue("GETCLASSIFICATION", 'X');

                RfcSessionManager.BeginContext(_ecc);
                funcBapi.Invoke(_ecc);
                funcCommit.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);


                // Check, whether ZBAPI_DOCUMENT_GETDETAIL2 found our document.
                var bapiReturn = funcBapi.GetStructure("RETURN");
                var type = bapiReturn.GetString("TYPE");

                if (type.Equals("E") || type.Equals("A") || type.Equals("X"))
                {

                    throw new Exception("Error while executing BAPI_DOCUMENT_GETDETAIL2: " + type +
                                        bapiReturn.GetString("ID") + "-" +
                                        bapiReturn.GetString("NUMBER") + ": " + bapiReturn.GetString("MESSAGE"));

                }

                // Now we take all the document details from BAPI_DOCUMENT_GETDETAIL2. Further down they will be used as inputs for BAPI_DOCUMENT_CHECKOUTVIEW2:
                IRfcTable docFiles = funcBapi.GetTable("DOCUMENTFILES");




            }
            catch (Exception ex)
            {
                var msg = ex.Message;
            }

        }


        /// <summary>
        /// GetDocument
        /// </summary>
        public void GetDocumentOld()
        {
            var documentNumber = "0000000000000010000001042";
            var documentPart = "000";
            var documentVersion = "00";
            var documentType = "IPS";


            try
            {
                IRfcFunction funcBapi = _ecc.Repository.CreateFunction("BAPI_DOCUMENT_GETDETAIL2");

                IRfcFunction funcCommit = _ecc.Repository.CreateFunction("BAPI_TRANSACTION_COMMIT");
                funcCommit.SetValue("WAIT", "X");

                funcBapi.SetValue("DOCUMENTTYPE", documentType);
                funcBapi.SetValue("DOCUMENTNUMBER", documentNumber);
                funcBapi.SetValue("DOCUMENTPART", documentPart);
                funcBapi.SetValue("DOCUMENTVERSION", documentVersion);
                funcBapi.SetValue("GETACTIVEFILES", 'X');
                funcBapi.SetValue("GETDOCFILES", 'X');
                funcBapi.SetValue("GETLONGTEXTS", 'X');
                funcBapi.SetValue("GETOBJECTLINKS", 'X');
                funcBapi.SetValue("GETCOMPONENTS", 'X');
                funcBapi.SetValue("GETDOCDESCRIPTIONS", 'X');
                funcBapi.SetValue("GETCLASSIFICATION", 'X');



                RfcSessionManager.BeginContext(_ecc);
                funcBapi.Invoke(_ecc);
                funcCommit.Invoke(_ecc);
                RfcSessionManager.EndContext(_ecc);


                // Check, whether BAPI_DOCUMENT_GETDETAIL2 found our document.
                var bapiReturn = funcBapi.GetStructure("RETURN");
                var type = bapiReturn.GetString("TYPE");
                
                if (type.Equals("E") || type.Equals("A") || type.Equals("X"))
                {

                    throw new Exception("Error while executing BAPI_DOCUMENT_GETDETAIL2: " + type +
                                        bapiReturn.GetString("ID") + "-" +
                                        bapiReturn.GetString("NUMBER") + ": " + bapiReturn.GetString("MESSAGE"));

                }

                // Now we take all the document details from BAPI_DOCUMENT_GETDETAIL2. Further down they will be used as inputs for BAPI_DOCUMENT_CHECKOUTVIEW2:
                IRfcTable docFiles = funcBapi.GetTable("DOCUMENTFILES");

                // Finally prepare the actual call to BAPI_DOCUMENT_CHECKOUTVIEW2.
                IRfcFunction bapiDocCheckoutView = _ecc.Repository.CreateFunction("BAPI_DOCUMENT_CHECKOUTVIEW2");


                // Need an RFC destination configured as defined in SM59 

                bapiDocCheckoutView.SetValue("PF_HTTP_DEST", "vartotndb.arthrex.local");
                            // Or ?
                //bapiDocCheckoutView.SetValue("PF_FTP_DEST", "DMS_SERVER");

                bapiDocCheckoutView.SetValue("DOCUMENTTYPE", documentType);
                bapiDocCheckoutView.SetValue("DOCUMENTNUMBER", documentNumber);
                bapiDocCheckoutView.SetValue("DOCUMENTPART", documentPart);
                bapiDocCheckoutView.SetValue("DOCUMENTVERSION", documentVersion);

                // Path on CNC IIS Server. This will be where the files will be downloaded and processed by CPDU
                bapiDocCheckoutView.SetValue("ORIGINALPATH", "C:\\somepath\\");

                // Details (GUIDs, creation time, creator, etc.) we got from BAPI_DOCUMENT_GETDETAIL2.
                // Set them as inputs for BAPI_DOCUMENT_CHECKOUTVIEW2:
                bapiDocCheckoutView.SetValue("DOCUMENTFILES", docFiles);

                bapiDocCheckoutView.Invoke(_ecc);

                // Close connection
                RfcSessionManager.EndContext(_ecc);

                // Now we check, whether BAPI_DOCUMENT_CHECKOUTVIEW2 executed successfully:
                bapiReturn = bapiDocCheckoutView.GetStructure("RETURN");
                type = bapiReturn.GetString("TYPE");
                if (type.Equals("E") || type.Equals("A") || type.Equals("X"))
                {
                    // Business problem (incorrect inputs, missing user permission, etc.)
                    throw new Exception("Error while executing BAPI_DOCUMENT_CHECKOUTVIEW2: " + type +
                                        bapiReturn.GetString("ID") + "-" +
                                        bapiReturn.GetString("NUMBER") + ": " + bapiReturn.GetString("MESSAGE"));
                }

                //else Console.WriteLine("Document downloaded successfully");



                             

                // Get the Return table
                // IRfcTable retTable = funcBapi.GetTable("DOCUMENTDATA");






                // NEXT: BAPI_DOCUMENT_CHECKOUTVIEW2

                // NEXT: SCMS_DOC_READ


                // IRfcTable retTable = funcBapi.GetTable("DOCUMENTDATA");







            }
            catch (Exception ex)
            {

                var msg = ex.Message;

                // The function module that you invoke in ABAP does execute a so - called callback via CALL FUNCTION 'A_FUNCTION_MODULE' DESTINATION 
                // 'BACK'.For NCo 3.0, it was decided not to support this feature.Hence, you cannot invoke function modules that try to use this functionality,
                // because NCo will reject the callback invocation.

                throw;
            }


      





        }


        #endregion



        /// <summary>
        /// Dispose
        /// </summary>
        public void Dispose()
        {
            try
            {
                if (_dest != null)
                    RfcDestinationManager.UnregisterDestinationConfiguration(_dest);
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred when trying to unregister sessionProvider. Exception: {ex.Message}");
            }

            GC.SuppressFinalize(this);
        }

      
    }
}
