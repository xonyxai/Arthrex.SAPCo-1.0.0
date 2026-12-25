using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using ArthrexERP.ConfirmationService.SAPWorkOrder;
using ArthrexERP.Core.Models;
using ArthrexERP.Data.Repository;
using wcfSAPConnectorLib;
using Enums = ArthrexERP.Core.Enums;

namespace ArthrexERP.ConfirmationService
{
    public class ErpService : IErpService
    {

        private readonly DepartmentMgr _departmentMgr = new DepartmentMgr();

        private readonly MachineMgr _machineMgr = new MachineMgr();

        private readonly GoodsMovementMgr _goodsMovementMgr = new GoodsMovementMgr();

        private readonly ConfirmationMgr _confirmationMgr = new ConfirmationMgr();

        private readonly ScrapReasonMgr _scrapReasonMgr = new ScrapReasonMgr();

        private readonly DowntimeReasonMgr _downtimeReasonMgr = new DowntimeReasonMgr();

        private readonly JobSetupMgr _jobSetupMgr = new JobSetupMgr();

        private readonly JobEventMgr _jobEventMgr = new JobEventMgr();

        private readonly JobEventTypeMgr _jobEventTypeMgr = new JobEventTypeMgr();

        private readonly SetupTypeMgr _setupTypeMgr = new SetupTypeMgr();


        private readonly wcfSAPConnectorLib.SapRfcLib _sapConnector = new SapRfcLib();

        private readonly GetWorkOrderDetailSIPReqABCSImplClient _sapClient = new GetWorkOrderDetailSIPReqABCSImplClient();

        /// <summary>
        /// About
        /// </summary>
        /// <returns></returns>
        public string[] About()
        {
            string[] about = new[]
            {
                Constants.AppName, Constants.SapAppServerHost, Constants.SapClient, Constants.SapSystemID,
                Constants.SapSystemNumber
            };

            return about;
        }

        /// <summary>
        /// GetComputerNameByIp
        /// </summary>
        /// <param name="ipAddress"></param>
        /// <returns></returns>
        public string GetComputerNameByIp(string ipAddress)
        {
            var result = string.Empty;

            try
            {
                var ip = IPAddress.Parse(ipAddress);

                result = System.Net.Dns.GetHostEntry(IPAddress.Parse(ipAddress)).HostName;
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog($"Handled Exception in Procedure GetComputerNameByIp(). Reason: {ex.Message}\nIP Address = {ipAddress}",
                    EventLogEntryType.Error, 105);
            }

            return result;
        }

        #region Production Confirmation .................................................................................................


        /// <summary>
        /// GetConfirmationById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Confirmation GetConfirmationById(long id)
        {
            Confirmation result = null;

            try
            {
                result =  _confirmationMgr.GetConfirmationById(id);
            }
            catch (Exception ex)
            {
               AppHelper.WriteEventLog("Handled Exception in Procedure GetConfirmationById().\nReason: " + ex.Message,
                EventLogEntryType.Error, 105);
            }

            return result;
        }

        /// <summary>
        /// SaveConfirmation
        /// </summary>
        /// <param name="confirmation"></param>
        public long SaveConfirmation(Confirmation confirmation)
        {
            long Id = 0;

            try
            {
                Id =_confirmationMgr.SaveConfirmation(confirmation);
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog("Handled Exception in Procedure SaveConfirmation().\nReason: " + ex.Message,
                    EventLogEntryType.Error, 105);
            }

            return Id;
        }

        /// <summary>
        /// GetTimeTicketByStats
        /// </summary>
        /// <param name="recStatus"></param>
        /// <param name="extSystem"></param>
        /// <returns></returns>
        public TimeTicketList GetTimeTicketByStats(Enums.ConfirmationStatus[] recStatus, string extSystem)
        {
            TimeTicketList result = null;

            try
            {
                var timeTickets = _confirmationMgr.GeTicketByStatusList(recStatus);

                if (timeTickets != null)
                {
                    result = new TimeTicketList();
                    result.AddRange(timeTickets.Select(tt => new TimeTicket()
                    {
                        Id = tt.Id,
                        Status = tt.Status,
                        ConfirmationType = tt.ConfirmationType,
                        BackFlush = tt.Backflush,
                        PlantCode = tt.PlantCode,
                        WorkCenter = tt.WorkCenter,
                        PostingDate = tt.PostingDate,
                        ConfirmationNo = tt.ConfirmationNo,
                        ConfirmationCnt = tt.ConfirmationCnt,
                        EmployeeCnt = tt.EmployeeCnt != null ? Convert.ToInt32(tt.EmployeeCnt) : 0,
                        WorkOrder = tt.WorkOrder,
                        Operation = tt.Operation,
                        PersonnelNo = tt.UserName,
                        Yield = tt.Yield,
                        Scrap = tt.Scrap,
                        Rework = tt.Rework,
                        ConfirmationUnits = tt.ConfirmationUnits,
                        ScrapReasonCode = tt.ScrapReasonCode,
                        ConfirmationTxt = tt.ConfirmationTxt,
                        CreatedBy = tt.CreatedBy,
                        Final_Conf = tt.Final_Conf,
                        BAPI_Error_Message = tt.BAPI_Error_Message
                    }));
                }
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog("Handled Exception in Procedure GetTimeTicketByStats().\nReason: " + ex.Message,
                    EventLogEntryType.Error, 105);
            }

            return result;
        }

        /// <summary>
        /// GetTimeTicketByType
        /// </summary>
        /// <param name="recStatus"></param>
        /// <param name="extSystem"></param>
        /// <returns></returns>
        public TimeTicketList GetConfirmations(string workOrder, string operation, Enums.ConfirmationStatus[] recStatus, Enums.ConfirmationType[] confirmationType, string extSystem)
        {

            TimeTicketList result = null;

            try
            {
                var timeTickets = _confirmationMgr.GetConfirmations(workOrder,operation, recStatus, confirmationType);

                if (timeTickets != null)
                {
                    result = new TimeTicketList();
                    result.AddRange(timeTickets.Select(tt => new TimeTicket()
                    {
                        Id = tt.Id,
                        Status = tt.Status,
                        ConfirmationType = tt.ConfirmationType,
                        BackFlush = tt.Backflush,
                        PlantCode = tt.PlantCode,
                        WorkCenter = tt.WorkCenter,
                        PostingDate = tt.PostingDate,
                        ConfirmationNo = tt.ConfirmationNo,
                        ConfirmationCnt = tt.ConfirmationCnt,
                        EmployeeCnt = tt.EmployeeCnt != null ? Convert.ToInt32(tt.EmployeeCnt) : 0,
                        WorkOrder = tt.WorkOrder,
                        Operation = tt.Operation,
                        PersonnelNo = tt.UserName,
                        Yield = tt.Yield,
                        Scrap = tt.Scrap,
                        Rework = tt.Rework,
                        ConfirmationUnits = tt.ConfirmationUnits,
                        ScrapReasonCode = tt.ScrapReasonCode,
                        ConfirmationTxt = tt.ConfirmationTxt,
                        CreatedBy = tt.CreatedBy,
                        Final_Conf = tt.Final_Conf,
                        BAPI_Error_Message = tt.BAPI_Error_Message
                    }));
                }
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog("Handled Exception in Procedure GetTimeTicketByType().\nReason: " + ex.Message,
                     EventLogEntryType.Error, 105);
            }

            return result;
        }
               
        /// <summary>
        /// GetReasonForVariances
        /// </summary>
        /// <returns></returns>
        public string[] GetReasonForVariances()
        {

            string[] result = null;

            try
            {

                _sapConnector.OpenSession();

                var reasons = _sapConnector.GetReasonForVariances("1200");

                result = reasons.Select(c => c.Reason + "|" + c.Description).ToArray();

                _sapConnector.CloseSession();

            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog("Handled Exception in Procedure GetReasonForVariances(). Reason: " + ex.Message,
                    EventLogEntryType.Error, 105);
            }


            return result;
        }

        /// <summary>
        /// GetProductionOrderHeader
        /// </summary>
        /// <param name="aufnr"></param>
        /// <returns></returns>
        public async Task<ProductionOrderHeader>GetProductionOrderHeader(string aufnr)
        {

            ProductionOrderHeader result = null;

            try
            {
                _sapConnector.OpenSession();

                result = await Task.FromResult(_sapConnector.GetProductionOrderHeader(aufnr));

                _sapConnector.CloseSession();
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog("Handled Exception in Procedure GetProductionOrderHeader(). Reason: " + ex.Message,
                    EventLogEntryType.Error, 105);
            }

            return result;

        }

        /// <summary>
        /// GetProductionOrderDetail
        /// </summary>
        /// <param name="aufnr"></param>
        /// <returns></returns>
        public async Task<ProductionOrderDetail> GetProductionOrderDetail(string aufnr)
        {

            ProductionOrderDetail result = null;

            try
            {
                _sapConnector.OpenSession();

                result = await Task.FromResult(_sapConnector.GetProductionOrderDetail(aufnr));

                _sapConnector.CloseSession();
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog("Handled Exception in Procedure GetProductionOrderDetail(). Reason: " + ex.Message,
                    EventLogEntryType.Error, 105);
            }

            return result;
        }

        /// <summary>
        /// GetProdSchedule
        /// </summary>
        /// <param name="plantCode"></param>
        /// <param name="matnr"></param>
        /// <returns></returns>
        public IEnumerable<ProductionOrderHeader> GetProdSchedule(string plantCode, string matnr)
        {

            IEnumerable<ProductionOrderHeader> result = null;

            try
            {
                _sapConnector.OpenSession();

                result = _sapConnector.GetProdSchedule(plantCode, matnr);

                _sapConnector.CloseSession();
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog("Handled Exception in Procedure GetProdSchedule(). Reason: " + ex.Message,
                    EventLogEntryType.Error, 105);
            }

            return result;
        }

        /// <summary>
        /// ProcessConfirmationTickets
        /// </summary>
        public void ProcessConfirmationTickets()
        {
            try
            {
                // Get any unprocessed time ticket records
                var timeTickets = _confirmationMgr.GeTicketByStatus(Enums.ConfirmationStatus.Unprocessed);
                var processedCnt = 0;

                if (timeTickets != null)
                {
                    if (timeTickets.Count > 0)
                    {

                        // Open SAP Session
                        _sapConnector.OpenSession();

                        foreach (var ticket in timeTickets)
                        {
                            // Create SAP Confirmation for each time ticket record
                            var confInfo = _sapConnector.ProductionConfirmation(ticket);

                            // If no error was reported by Confirmation BAPI
                            if (confInfo[0] == string.Empty)
                            {
                                ticket.Status = Enums.ConfirmationStatus.Processed;
                                ticket.ConfirmationNo = confInfo[1];
                                ticket.ConfirmationNo = confInfo[2];
                                ticket.BAPI_Error_Message = string.Empty;
                                _confirmationMgr.UpdateConfNumber(ticket);
                                // Increment Good Records Processed.
                                processedCnt++;
                            }
                            else
                            {
                                //Error executing Confirmation
                                ticket.Status = Enums.ConfirmationStatus.Error;
                                ticket.BAPI_Error_Message = confInfo[1];
                                // Log the BAPI error 
                                _confirmationMgr.UpdateConfNumber(ticket);
                                AppHelper.WriteEventLog("Confirmation Error\n" + confInfo[1], EventLogEntryType.Error, 105);
                            }
                        }

                        // Close SAP Session
                        _sapConnector.CloseSession();

                        // Report total number of successful transactions.
                        AppHelper.WriteEventLog($"Processed {processedCnt} of {timeTickets.Count} records.",
                            EventLogEntryType.Information, 101);
                    }
                }
                else
                    AppHelper.WriteEventLog("Warning in Procedure ProcessConfirmationTickets().\nReason: No records exists in Confirmations table.",
                        EventLogEntryType.Warning, 106);
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog("Handled Exception in Procedure ProcessConfirmationTickets(). Reason: " + ex.Message,
                    EventLogEntryType.Error, 105);
            }
        }

        /// <summary>
        /// CancelConfirmation
        /// </summary>
        /// <param name="confirmationNumber"></param>
        /// <param name="confirmationCounter"></param>
        /// <returns></returns>
        public async Task<SapConfirmationResult> CancelConfirmation(string confirmationNumber, string confirmationCounter)
        {
            SapConfirmationResult sapConfirmationResult = null;

            try
            {
                // Open SAP Session
                _sapConnector.OpenSession();

                // Cancel SAP Confirmation 
                var confInfo = await Task.FromResult(_sapConnector.CanceConfirmation(confirmationNumber, confirmationCounter));

                sapConfirmationResult = new SapConfirmationResult();

                // If no error was reported by Confirmation BAPI
                if (confInfo[0] == string.Empty)
                {
                    sapConfirmationResult.ConfirmationNumber = confInfo[1];
                    sapConfirmationResult.ConfirmationCounter = confInfo[2];
                    sapConfirmationResult.BapiMessage = string.Empty;
                }
                else
                {
                    //Error executing Confirmation
                    sapConfirmationResult.ConfirmationNumber = string.Empty;
                    sapConfirmationResult.ConfirmationCounter = string.Empty;
                    sapConfirmationResult.BapiMessage = confInfo[0];
                    sapConfirmationResult.BapiErrorDetail = confInfo[1];
                    AppHelper.WriteEventLog("Confirmation Error\n" + confInfo[0], EventLogEntryType.Error, 105);
                }
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog($"Warning in Procedure CancelConfirmation().\nReason:{ex.Message}",
                      EventLogEntryType.Warning, 106);
            }
            finally {
                // Close SAP Session
                _sapConnector.CloseSession();
            }

            return sapConfirmationResult;
        }

        /// <summary>
        /// ProcessConfirmationTickets
        /// </summary>
        /// <param name="confirmation"></param>
        public async Task<SapConfirmationResult> ProcessConfirmationTicket(Confirmation confirmation)
        {
            SapConfirmationResult sapConfirmationResult = null;
               
            try
            {
                // Open SAP Session
                _sapConnector.OpenSession();


                // Create SAP Confirmation 
                var confInfo = await Task.FromResult(_sapConnector.ProductionConfirmation(confirmation));

                sapConfirmationResult = new SapConfirmationResult();

                // If no error was reported by Confirmation BAPI
                if (confInfo[0] == string.Empty)
                {
                    sapConfirmationResult.ConfirmationNumber = confInfo[1];
                    sapConfirmationResult.ConfirmationCounter = confInfo[2];
                    sapConfirmationResult.BapiMessage = string.Empty;
                }
                else
                {
                    //Error executing Confirmation
                    sapConfirmationResult.ConfirmationNumber = string.Empty;
                    sapConfirmationResult.ConfirmationCounter = string.Empty;
                    sapConfirmationResult.BapiMessage = confInfo[0];
                    sapConfirmationResult.BapiErrorDetail = confInfo[1];
                    AppHelper.WriteEventLog("Confirmation Error\n" + confInfo[1], EventLogEntryType.Error, 105);
                }
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog($"Warning in Procedure ProcessConfirmationTickets().\nReason:{ex.Message}",
                      EventLogEntryType.Warning, 106);
            }
            finally {

                // Close SAP Session
                _sapConnector.CloseSession();
            }

            return sapConfirmationResult;
        }

        /// <summary>
        /// PostGoodsIssus
        /// </summary>
        /// <param name="header"></param>
        /// <param name="item"></param>
        /// <param name="mvType"></param>
        /// <returns></returns>
        public async Task<SapGoodsMvmtResult> PostGoodsIssus(GoodsMvt_Header header, GoodsMvt_Item item, GM_Movement_Type mvType)
        {
            SapGoodsMvmtResult sapGoodsMvmtResult = null;

            try
            {
                // Open SAP Session
                _sapConnector.OpenSession();

                // Create SAP Confirmation 
                var goodsIssueInfo = await Task.FromResult(_sapConnector.GoodsIssue(header, item, mvType));

                sapGoodsMvmtResult = new SapGoodsMvmtResult();

                // If no error was reported by Confirmation BAPI
                if (goodsIssueInfo[0] == string.Empty)
                {
                    sapGoodsMvmtResult.DocumentNumber = goodsIssueInfo[1];
                    sapGoodsMvmtResult.BapiMessage = string.Empty;
                    sapGoodsMvmtResult.BapiErrorDetail = string.Empty;
                }
                else
                {
                    //Error executing Confirmation
                    sapGoodsMvmtResult.DocumentNumber = string.Empty;
                    sapGoodsMvmtResult.BapiMessage = goodsIssueInfo[1];
                    sapGoodsMvmtResult.BapiErrorDetail = goodsIssueInfo[2];
                    AppHelper.WriteEventLog("Goods Issue Error\n" + goodsIssueInfo[1], EventLogEntryType.Error, 105);
                }

            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog($"Warning in Procedure PostGoodsIssus().\nReason:{ex.Message}",
                      EventLogEntryType.Warning, 106);
            }
            finally
            {

                // Close SAP Session
                _sapConnector.CloseSession();
            }

            return sapGoodsMvmtResult;
        }

        #endregion

        #region Goods Movements .........................................................................................................


        /// <summary>
        /// GetStockStatusBatchInfo
        /// </summary>
        /// <param name="plantCode"></param>
        /// <param name="matnr"></param>
        /// <param name="sloc"></param>
        /// <returns></returns>
        public async Task<IEnumerable<BatchInfo>> GetStockStatusBatchInfoAsync(string plantCode, string matnr, string sloc)
        {
            IEnumerable<BatchInfo> result = null;

            try
            {
                // Open SAP Session
                _sapConnector.OpenSession();

                result = ((IEnumerable<BatchInfo>)await Task.FromResult(_sapConnector.GetStockStatusBatchInfo(plantCode, matnr, sloc)));
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog("Handled Exception in Procedure GetStockStatusBatchInfo(). Reason: " + ex.Message,
                      EventLogEntryType.Error, 105);
            }
            finally
            {
                // Close SAP Session
                _sapConnector.CloseSession();
            }

            return result;
        }


        /// <summary>
        /// GetGoodsMovementsByWorkOrderOpAsync
        /// </summary>
        /// <param name="workOrder"></param>
        /// <param name="operation"></param>
        /// <returns></returns>
        public async Task<IEnumerable<GoodsMovement>> GetGoodsMovementsByWorkOrderOpAsync(string workOrder, string operation)
        {
            IEnumerable<GoodsMovement> result = null;

            try
            {
                result = (await _goodsMovementMgr.GetGoodsMovementsByWorkOrderOpAsync(workOrder, operation));

            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog("Handled Exception in Procedure GetProdSchedule(). Reason: " + ex.Message,
                    EventLogEntryType.Error, 105);
            }

            return result;
        }

        /// <summary>
        /// SaveGoodsMovement
        /// </summary>
        /// <param name="goodsMovement"></param>
        /// <returns></returns>
        public void SaveGoodsMovement(GoodsMovement goodsMovement)
        {
            try
            {
                _goodsMovementMgr.SaveGoodsMovement(goodsMovement);
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog("Handled Exception in Procedure SaveGoodsMovement(). Reason: " + ex.Message,
                      EventLogEntryType.Error, 105);
            }
        }

        /// <summary>
        /// GetGoodsMovementsByConfirmationIdAsync
        /// </summary>
        /// <param name="confirmationId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<GoodsMovement>> GetGoodsMovementsByConfirmationIdAsync(long confirmationId)
        {
            IEnumerable<GoodsMovement> result = null;

            try
            {
                result = (await _goodsMovementMgr.GetGoodsMovementsByConfirmationIdAsync(confirmationId));
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog("Handled Exception in Procedure GetGoodsMovementsByConfirmationIdAsync(). Reason: " + ex.Message,
                    EventLogEntryType.Error, 105);
            }

            return result;
        }



        #endregion

        #region SAP SOA Interface .......................................................................................................

        /// <summary>
        /// GetWorkOrderDetail
        /// </summary>
        /// <param name="workOrderId"></param>
        /// <param name="operation"></param>
        /// <returns></returns>
        public WorkOrderDetailSerializer GetWorkOrderDetail(string workOrderId, string operation)
        {

            WorkOrderDetailSerializer woDetails = null;

            try
            {
                var workOrderRequest = new WorkOrderRequest { WorkOrderNumber = workOrderId.PadLeft(12, '0') };
                var result = _sapClient.process(workOrderRequest);

                if (result.Response.Status == "SUCCESS")
                {

                    var opNumber = operation.PadLeft(4, '0');

                    //Pull specific operation number
                    var operationDetail = result.WorkOrderDetail.Operations.SingleOrDefault(c => c.OpNumber == opNumber);
                    if (operationDetail != null)
                    {
                        // Build return structure
                        woDetails = new WorkOrderDetailSerializer()
                        {
                            WorkOrderNumber = result.WorkOrderDetail.OrderNumber,
                            MaterialNumber = result.WorkOrderDetail.Material,
                            TargetQty = result.WorkOrderDetail.TargetQuantity,
                            Batch = result.WorkOrderDetail.Batch,
                            OpNumber = operationDetail.OpNumber,
                            OpShortText = operationDetail.OpShortText,
                            OpConfirmedQty = operationDetail.OpConfirmedQty.ToString(),
                            OpStandardCrewSize = operationDetail.OpCrewSize.ToString(),
                            OpStandardLabor = operationDetail.OpLabor.ToString(),
                            OpStandardMct = operationDetail.OpMCT.ToString(),
                            OpStandardRuntime = operationDetail.OpRuntime.ToString(),
                            OpStandardSetupTime = operationDetail.OpSetupTime.ToString()
                        };
                    }
                }
                else
                {
                    throw new Exception(result.Response.StatusDetail);
                }
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog("Handled Exception in Procedure GetWorkOrderDetail(). Reason: " + ex.Message,
                    EventLogEntryType.Error, 105);
            }

            return woDetails;
        }

        #endregion
        
        #region AD Security .............................................................................................................

        /// <summary>
        /// GetUserById
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public string[] GetUserById(string userId)
        {
            string[] UserInfo = null;

            try
            {
                UserInfo = LDAPHelper.GetUserById(userId);
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog("Handled Exception in Procedure GetUserById(). Reason: " + ex.Message,
                    EventLogEntryType.Error, 105);
            }

            return UserInfo;

        }

        /// <summary>
        /// GetADGroupList
        /// </summary>
        /// <param name="groupName"></param>
        /// <returns></returns>
        public string[] GetADGroupList(string groupName)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// GetUserByEmployeeBadge
        /// </summary>
        /// <param name="badgeNumber"></param>
        /// <returns></returns>
        public string[] GetUserByEmployeeBadge(string badgeNumber)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// ValidateUserByBadge
        /// </summary>
        /// <param name="badgeNumber"></param>
        /// <returns></returns>
        public string[] ValidateUserByBadge(string badgeNumber)
        {
            string[] UserInfo = null;

            try
            {
               UserInfo = LDAPHelper.ValidateUserByBadge(badgeNumber);
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog("Handled Exception in Procedure GetUserById(). Reason: " + ex.Message,
                    EventLogEntryType.Error, 105);
            }

            return UserInfo;
        }

        /// <summary>
        /// ValidateADUser
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="userPassword"></param>
        /// <returns></returns>
        public string[] ValidateADUser(string userId, string userPassword)
        {
            string[] UserInfo = null;

            try
            {
                UserInfo = LDAPHelper.ValidateADUser(userId, userPassword);
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog("Handled Exception in Procedure ValidateADUser(). Reason: " + ex.Message,
                    EventLogEntryType.Error, 105);
            }

            return UserInfo;
        }

        #endregion

        #region Department ..............................................................................................................

        /// <summary>
        /// GetDepartmentsDropdownListAsync
        /// </summary>
        /// <returns></returns>
        public async Task<Dictionary<string, string>> GetDepartmentDropdownListAsync(string plantCode)
        {
            Dictionary<string, string> result = null;

            try
            {
                var depts = await _departmentMgr.GetDepartmentDropdownListAsync(plantCode);

                result = new Dictionary<string, string>();

                foreach (var item in depts)
                {
                    result.Add(item.Code, item.Name);
                }
            }

            catch (Exception ex)
            {
                AppHelper.WriteEventLog($"Handled Exception in Procedure GetDepartmentDropdownListAsync().\nReason: {ex.Message}",
                    EventLogEntryType.Error, 105);
            }

            return result;
        }



        #endregion

        #region Machine .................................................................................................................

        /// <summary>
        /// GetMachineByNameAsync
        /// </summary>
        /// <param name="workCenter"></param>
        /// <param name="machineName"></param>
        /// <returns></returns>

        public async Task<Machine> GetMachineByNameAsync(string workCenterCode, string machineName)
        {
            Machine result = null;

            try
            {
               result = await _machineMgr.GetMachineByNameAsync(workCenterCode, machineName);
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog($"Handled Exception in Procedure GetMachineByNameAsync().\nReason: {ex.Message}",
                     EventLogEntryType.Error, 105);
            }

            return result;
        }

        /// <summary>
        /// GetMachineWithDepartmentAsync
        /// </summary>
        /// <param name="machineName"></param>
        /// <returns></returns>
        public MachineInfo GetMachineWithDepartmentAsync(string machineName)
        {
            MachineInfo result = null;

            try
            {
                var machine = _machineMgr.GetMachineWithDepartmentAsync(machineName);

                if (machine != null)
                {
                    result = new MachineInfo()
                    {
                        Id = machine.Id,
                        Code = machine.Code,
                        Name = machine.Name,
                        Description = machine.Description,
                        Casper = machine.Casper,
                        Cavities = machine.Cavities,
                        Sap_EquipmentId = machine.Sap_EquipmentId,
                        Sap_MeasurePt = machine.Sap_MeasurePt,
                        DepartmentName = machine.Department.Name
                    };
                }
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog($"Handled Exception in Procedure GetMachineWithDepartmentAsync().\nReason: {ex.Message}",
                      EventLogEntryType.Error, 105);
            }

            return result;
        }



        #endregion

        #region ScrapReason .............................................................................................................

        public async Task<Dictionary<string, string>> GetScrapReasonDropdownListAsync()
        {


         

            Dictionary<string, string> result = null;

            try
            {
                var scrapReasons = await _scrapReasonMgr.GetScrapReasonDropdownListAsync();

                result = new Dictionary<string, string>();

                if (scrapReasons != null)
                {
                    foreach (var item in scrapReasons)
                    {
                        result.Add(item.Code, item.Name);
                    }
                }
            }

            catch (Exception ex)
            {
                AppHelper.WriteEventLog($"Handled Exception in Procedure GetScrapReasonDropdownListAsync().\nReason: {ex.Message}",
                    EventLogEntryType.Error, 105);
            }

            return result;
        }

        #endregion

        #region DowntimeReason ..........................................................................................................

        public async Task<Dictionary<string, string>> GetDowntimeReasonDropdownListAsync()
        {
            Dictionary<string, string> result = null;

            try
            {
                var downtimeReasons = await _downtimeReasonMgr.GetDowntimeReasonDropdownListAsync();

                result = new Dictionary<string, string>();

                if (downtimeReasons != null)
                {
                    foreach (var item in downtimeReasons)
                    {
                        result.Add(item.Code, item.Description);
                    }
                }
            }

            catch (Exception ex)
            {
                AppHelper.WriteEventLog($"Handled Exception in Procedure GetDowntimeReasonDropdownListAsync().\nReason: {ex.Message}",
                    EventLogEntryType.Error, 105);
            }

            return result;
        }



        #endregion

        #region JobSetup ................................................................................................................

        /// <summary>
        /// GetJobSetupByWorkOrderOp
        /// </summary>
        /// <param name="workOrder"></param>
        /// <param name="operation"></param>
        /// <returns></returns>
        public async Task<JobSetup> GetJobSetupByWorkOrderOpMachine(string workOrder, string operation, string machine)
        {
            JobSetup result = null;

            try
            {
                result = await _jobSetupMgr.GetJobSetupByWorkOrderOpMachine(workOrder, operation, machine);
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog($"Handled Exception in Procedure GetJobSetupByWorkOrderOp().\nReason: {ex.Message}",
                     EventLogEntryType.Error, 105);
            }

            return result;
        }

        /// <summary>
        /// SaveJobSetup
        /// </summary>
        /// <param name="jobsetup"></param>
        /// <returns></returns>
        public void SaveJobSetup(JobSetup jobsetup)
        {
            try
            {
                _jobSetupMgr.SaveJobSetup(jobsetup);
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog($"Handled Exception in Procedure SaveJobSetup().\nReason: {ex.Message}",
                      EventLogEntryType.Error, 105);
            }
        }


        #endregion

        #region JobEvent ................................................................................................................

        /// <summary>
        /// GetJobsEventsByJobSetup
        /// </summary>
        /// <param name="jobSetup"></param>
        /// <returns></returns>
        public async Task<IEnumerable<JobEvent>> GetJobsEventsByJobSetup(JobSetup jobSetup)
        {
            IEnumerable<JobEvent> result = null;

            try
            {
               result = await _jobEventMgr.GetJobsEventsByJobSetupAsync(jobSetup);
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog($"Handled Exception in Procedure GetJobsEventsByJobSetup().\nReason: {ex.Message}",
                      EventLogEntryType.Error, 105);
            }

            return result;
        }

        /// <summary>
        /// SaveJobEvent
        /// </summary>
        /// <param name="jobEvent"></param>
        public void SaveJobEvent(JobEvent jobEvent)
        {
            try
            {
                _jobEventMgr.SaveJobEvent(jobEvent);
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog($"Handled Exception in Procedure SaveJobEvent().\nReason: {ex.Message}",
                       EventLogEntryType.Error, 105);
            }
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="workOrder"></param>
        /// <param name="operation"></param>
        /// <returns></returns>
        public async Task<List<JobEvent>> GetJobsEventsByWorkOrderOpAsync(string workOrder, string operation)
        {
            List<JobEvent> result = null;

            try
            {
                var results = await _jobEventMgr.GetJobsEventsByWorkOrderOpAsync(workOrder, operation);

                if (results != null)
                {
                    result = new List<JobEvent>();
                }

            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog($"Handled Exception in Procedure GetJobsEventsByWorkOrderOpAsync().\nReason: {ex.Message}",
                          EventLogEntryType.Error, 105);
            }

            return result;

        }

        /// <summary>
        /// GetJobsEventsByJobSetupIdAsync
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<List<JobEventInfo>> GetJobsEventsByJobSetupIdAsync(long id)
        {
            List<JobEventInfo> result = null;

            try
            {
                // Get all job events by job Id
                var jobEventList = await _jobEventMgr.GetJobsEventsByJobSetupIdAsync(id);

                if(jobEventList != null) 
                {
                    result = new List<JobEventInfo>();
                    foreach (var item in jobEventList)
                    {
                        result.Add(new JobEventInfo(){
                            Id = item.Id,
                            EventDateTime = item.EventDateTime,
                            Operator = item.Operator,
                            Value = item.Value,
                            ReasonCode = item.ReasonCode,
                            Comment = item.Comment,
                            EventCode = item.JobEventType.Code,
                            EventDescription = item.JobEventType.Description,
                            EventUOM = item.JobEventType.UOM
                        });
                    };
                }
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog($"Handled Exception in Procedure GetJobsEventsByJobSetupIdAsync().\nReason: {ex.Message}",
                            EventLogEntryType.Error, 105);
            }

            return result;
        }


        /// <summary>
        /// IsJobsSetupAvailableAsync
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> IsJobsSetupAvailableAsync(long id)
        {
            bool result = false;

            try
            {
                result = await _jobEventMgr.IsJobSetupAvailabledAsync(id);
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog($"Handled Exception in Procedure IsJobsSetupAvailableAsync().\nReason: {ex.Message}",
                              EventLogEntryType.Error, 105);
            }

            return result;
        }


        #endregion

        #region JobEventType .............................................................................................................

        /// <summary>
        /// GetJobEventTypeByCodeAync
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public async Task<JobEventType> GetJobEventTypeByCodeAync(string code)
        {
            JobEventType result = null;

            try
            {
                result = await _jobEventTypeMgr.GetJobEventTypeByCode(code);
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog($"Handled Exception in Procedure GetJobEventTypeByCodeAync().\nReason: {ex.Message}",
                     EventLogEntryType.Error, 105);
            }

            return result;
        }

        /// <summary>
        /// GetJobEventTypesAync
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public async Task<List<JobEventType>> GetJobEventTypesAync(string code)
        {
            List<JobEventType> result = null;

            try
            {
                var results = await _jobEventTypeMgr.GetJobEventTypeDropdownListAsync();

            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog($"Handled Exception in Procedure GetJobEventTypesAync().\nReason: {ex.Message}",
                     EventLogEntryType.Error, 105);
            }

            return result;
        }

        /// <summary>
        /// GetJobEventTypesDropdownListAsync
        /// </summary>
        /// <returns></returns>
        public async Task<Dictionary<string, string>> GetJobEventTypesDropdownListAsync()
        {
            Dictionary<string, string> result = null;

            try
            {
                var jobeventTypes = await _jobEventTypeMgr.GetJobEventTypeDropdownListAsync();

                if (jobeventTypes != null)
                {
                    result = new Dictionary<string, string>();

                    foreach (var item in jobeventTypes)
                    {
                        result.Add(item.Code, item.Description);
                    }
                }
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog($"Handled Exception in Procedure GetJobEventTypesDropdownListAsync().\nReason: {ex.Message}",
                       EventLogEntryType.Error, 105);
            }

            return result;
        }

        /// <summary>
        /// GetJobEventTypeById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<JobEventType> GetJobEventTypeById(long id)
        {
            JobEventType result = null;

            try
            {
                result = await _jobEventTypeMgr.GetJobEventTypeById(id);
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog($"Handled Exception in Procedure GetJobEventTypeById().\nReason: {ex.Message}",
                         EventLogEntryType.Error, 105);
            }

            return result;
        }


        #endregion

        #region SetupType ...............................................................................................................
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<Dictionary<string, string>> GetSetupTypeDropdownListAsync()
        {
            Dictionary<string, string> result = null;

            try
            {
                var downtimeReasons = await _setupTypeMgr.GetSetupTypeDropdownListAsync();

                result = new Dictionary<string, string>();

                if (downtimeReasons != null)
                {
                    foreach (var item in downtimeReasons)
                    {
                        result.Add(item.Code, item.Description);
                    }
                }
            }

            catch (Exception ex)
            {
                AppHelper.WriteEventLog($"Handled Exception in Procedure GetSetupTypeDropdownListAsync().\nReason: {ex.Message}",
                    EventLogEntryType.Error, 105);
            }

            return result;
        }

        #endregion

    }
}
