using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using wcfSAPConnectorLib;
using Enums = Arthrex.MOS.Core.Enums;

namespace ArthrexERP.ConfirmationService
{
    public partial class Tester : Form
    {

        private bool _run = false;

        private wcfSAPConnectorLib.SapRfcLib _sapConnector = new SapRfcLib();

        private IErpService _erpService = new ErpService();

        //private bool _enableConfirmationMonitor = Constants.EnableConfirmationMonitor;

        //private DowntimeReasonMgr DowntimeReasonMgr = new DowntimeReasonMgr();

        //private ConfirmationMgr _confirmationMgr = new ArthrexERP.Data.Repository.ConfirmationMgr();

        public Tester()
        {
            InitializeComponent();
        }

        private void Tester_Load(object sender, EventArgs e)
        {

            //_confirmationMgr.GeUnprocessedTimeTickets();


           // GetDispatchOrderList();

            //var d = new DateTime(2016,11,8,10,42,0);


            //var c = Convert.ToDateTime(d);

            //var s = d.ToShortDateString();

        }


        private void GetDispatchOrderList()
        {
            // Open SAP Session
            _sapConnector.OpenSession();

            // Create SAP Confirmation for each time ticket record
            _sapConnector.GetProdSchedule("1200", "120112-01");




            // Close SAP Session
            _sapConnector.CloseSession();



        }


        /// <summary>
        /// ProcessConfirmationTickets
        /// </summary>
        private void ProcessConfirmationTickets()
        {
            try
            {

/*
               // if (_enableConfirmationMonitor)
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
                                    ticket.ConfirmationCnt = confInfo[2];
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
                        else
                            AppHelper.WriteEventLog("Warning in Procedure ProcessConfirmationTickets().\nReason: No records exists in Confirmations table.",
                              EventLogEntryType.Warning, 106);
                    }

                }

*/

            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog("Handled Exception in Procedure ProcessConfirmationTickets(). Reason: " + ex.Message,
                    EventLogEntryType.Error, 105);
            }

        }



        private void Start()
        {

            var minEventComplete = false;

            while (_run)
            {
                try
                {
                    var current = DateTime.Now;
                    Thread.Sleep(1000);

                    // Minute execution
                    if ((current.Second >= 0 && current.Second <= 5) && !minEventComplete)
                    {
                        minEventComplete = true;

                        // Scan (default = 1 minute)
                        if (current.Minute % 1 == 0)
                        {
                            var task = new Thread(new ThreadStart(ProcessConfirmationTickets));
                            task.Start();
                        }

                    }
                    // Reset minEventComplete Flag
                    if (current.Second > 5)
                    {
                        minEventComplete = false;
                    }

                }
                catch (Exception ex)
                {
                    AppHelper.WriteEventLog("Handled Exception in Procedure Start(). Reason: " + ex.Message, EventLogEntryType.Error, 105);
                }
            } // while

        }




        private void btnReadV_TRUG_Click(object sender, EventArgs e)
        {

             var r =  _erpService.GetReasonForVariances();


          

            _sapConnector.OpenSession();

            var reasons = _sapConnector.GetReasonForVariances("1200");

            _sapConnector.CloseSession();
            
            cboVarianceReasons.DataSource = reasons.Select(c => c.Reason + "  " + c.Description).ToList();
            //cboVarianceReasons.DisplayMember = reasons.Select(c => c.Reason + c.Description).ToList();
                
            //    "eason";
            //cboVarianceReasons.ValueMember = "Description";

        }

        private void btnC011n_Click(object sender, EventArgs e)
        {


            try
            {
                Arthrex.MOS.Core.Models.Confirmation timeTicket = new Arthrex.MOS.Core.Models.Confirmation()
                {
                    PostingDate = DateTime.Now,
                    WorkOrder = "1399413",
                    Operation = "0010",
                    UserName = null,
                    EmployeeCnt = 3,
                    PlantCode = "1200",
                    ConfirmationUnits = "EA",
                    Yield = 5,
                    Scrap = 0,
                    Rework = 0,
                    ScrapReasonCode = null,
                    CreatedBy = "harrist",
                    ConfirmationTxt = "This is a test",
                    Final_Conf = true,
                    Backflush = false
                };

                var result = _erpService.ProcessConfirmationTicket(timeTicket);


                // await _erpServiceClient.SaveConfirmationAsync(timeTicket);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }











         //   ProcessConfirmationTickets();


            //_run = true;
            //this.Start();
            
        }

        private void Tester_FormClosing(object sender, FormClosingEventArgs e)
        {
            _run = false;
        }

        private void btnEdmx_Click(object sender, EventArgs e)
        {
            var baseEntityMgr = new BaseEntityMgr();
            baseEntityMgr.GenerateEntityDiagram();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            _sapConnector.OpenSession();

            var order =  _sapConnector.GetProductionOrderDetail("000001399413");

            _sapConnector.CloseSession();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            IErpService b = new ErpService();


           //  Enums.ConfirmationStatus[] recStatusList = { Enums .ConfirmationStatus.Error, Enums.ConfirmationStatus.OrderQtyExceeded };
            

           // var s = b.GetTimeTicketByStats(recStatusList, "AMOS");


        }

        private void button3_Click(object sender, EventArgs e)
        {
            // var headerInfo = _erpService.GetProductionOrderHeader("000001394297");

           var headerInfo = _erpService.GetWorkOrderDetail("000001351312", "0010");


           //   _sapConnector.GetProductionOrderHeader("000001394297");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            _sapConnector.OpenSession();
            _sapConnector.GetWorkcenterFormulaCalc();
            _sapConnector.CloseSession();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            _sapConnector.OpenSession();
            var l =  _sapConnector.GetProdSchedule("1200","120112-01");
            _sapConnector.CloseSession();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // var userInfo = _erpService.GetUserById("tharris");

            // var userInfo = _erpService.GetUserById("DS10391");

            // var p = LDAPHelper.EmployeeNumber("Destin Stewart");

            //var p = LDAPHelper.GetUser("Saeed Khan");

            //var p = LDAPHelper.GetUser("Tim Harris");

            //var p = LDAPHelper.EmployeeNumber("Tim Harris");


            //var p = LDAPHelper.ValidateUserByBadge("6830");

            var p = LDAPHelper.ValidateADUser("tharris", "Arthrex!2345");



        }

        private void button7_Click(object sender, EventArgs e)
        {
            var c = _erpService.GetComputerNameByIp("10.99.7.134");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            var r = _erpService.GetDepartmentDropdownListAsync("1200");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            //var r = _erpService.GetWorkCenterDropdownListAsync("005");

        }

        private void button10_Click(object sender, EventArgs e)
        {
           // var r = _erpService.GetMachineByNameAsync("002", "M2177");


            var m = _erpService.GetMachineWithDepartmentAsync("M2177");

        }

        private void button11_Click(object sender, EventArgs e)
        {
            _sapConnector.OpenSession();

            var reasons = _sapConnector.GetReasonForVariances("1200");

            _sapConnector.CloseSession();

          //  var r = _erpService.GetScrapReasonDropdownListAsync();



        }

        private void button12_Click(object sender, EventArgs e)
        {

            _sapConnector.OpenSession();

            var result =  _sapConnector.CanceConfirmation("0002344655", "00000002");

            _sapConnector.CloseSession();
        }

        private void button13_Click(object sender, EventArgs e)
        {

            // var result = _erpService.GetProductionOrderDetail("000001399413");


            _sapConnector.OpenSession();

            var result = _sapConnector.GetProductionOrderDetail("000001399413");

            _sapConnector.CloseSession();

        }

        private void button14_Click(object sender, EventArgs e)
        {
            _sapConnector.OpenSession();

            DateTime postDate = DateTime.Now;

            var header = new GoodsMvt_Header()
            { 
                bldat = postDate,               // Document Date 
                budat = postDate,               // Posting Date
                bktxt = "Testing 261 Movement", // HeaderText
                xblnr = "000001399413",         // Reference Document number  (ie order number?)
                usname = "THARRIS"              // UserName 
            };

            var item = new GoodsMvt_Item()
            { 
               matnr = "P40-0024-01",           // Material
               werks = "1200",                  // Plant code 
               aufnr = "000001399413",          // Order No
               charg = "NB",                    // Batch No
               erfmg = "2",                     // Qty 
               erfme = "EA",                    // Units
               lgort_orgin = "1020"            // Storage Location      
            };

            var matdocument = _sapConnector.GoodsIssue(header, item, GM_Movement_Type.MT262);

            _sapConnector.CloseSession();

        }

        private async void button13_Click_1(object sender, EventArgs e)
        {
          //  var  result = _erpService.GetGoodsMovementsByConfirmationIdAsync(125);

            var result = await _erpService.GetGoodsMovementsByWorkOrderOpAsync("000001399413","0020");

        }

        private async void button15_Click(object sender, EventArgs e)
        {
           //var stock = await  _erpService.GetStockStatusBatchInfoAsync("1200", "P40-0007", "1010");


           // Get all Stock for Plant and Material
           var stock = await _erpService.GetStockStatusBatchInfoAsync("1200", "P40-0007", "");


           // Check to see if specific batch # is valid  
           var chargResult1 = stock.FirstOrDefault(c => c.Charg.Trim().Equals("10395071"));   //10395071


            // Give me all records where Qty > 0
            var availableStock = stock.Where(c => Convert.ToDouble(c.Clabs.Trim()) > 0);


           // var clabs = stock.FirstOrDefault(c =>  Convert.ToDouble(c.Clabs.Trim()) > 0)//;   






            var chargResult2 = stock.FirstOrDefault(c => c.Charg.Trim().Equals("11113-A7"));   //11113-A7



        }

        private void button16_Click(object sender, EventArgs e)
        {
            //_sapConnector.OpenSession();

            //_sapConnector.ProductionOrderProposal();
            
            //_sapConnector.CloseSession();

        }

        private async void button17_Click(object sender, EventArgs e)
        {
            //_sapConnector.OpenSession();

            //var result = _sapConnector.GetDowntimeReasons();

            //_sapConnector.CloseSession();

            //var r = await DowntimeReasonMgr.GetDowntimeReasonDropdownListAsync();


        }

        private void button18_Click(object sender, EventArgs e)
        {
            //var r = _erpService.GetJobsEventsByWorkOrderOpAsync("000001399413", "0010");

            var r = _erpService.GetJobsEventsByJobSetupIdAsync(16);


        }

        private void button19_Click(object sender, EventArgs e)
        {

            _sapConnector.OpenSession();

            var result =  _sapConnector.GetStockStatusBatchInfo("1200", "RM-ABS-0002", "");


            _sapConnector.CloseSession();
        }

        private void button20_Click(object sender, EventArgs e)
        {
            _sapConnector.OpenSession();

            _sapConnector.GetDocument();
            
            _sapConnector.CloseSession();
        }
    }
}
