using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Threading.Tasks;


namespace ArthrexERP.ConfirmationService
{
    public partial class ConfirmationService : ServiceBase
    {

        private Thread _thrMonitor;

        private bool _run = false;

        private bool _enableConfirmationMonitor = Constants.EnableConfirmationMonitor;

        private ErpService _erpService = new ErpService();

        internal static System.ServiceModel.ServiceHost MyServiceHost = null;

       
        
        /// <summary>
        /// Constructor
        /// </summary>
        public ConfirmationService()
        {
            InitializeComponent();

            // Sets the current directory to the same directory as your windows service. 
            System.IO.Directory.SetCurrentDirectory(System.AppDomain.CurrentDomain.BaseDirectory);
            
            this.ServiceName = ConfigurationManager.AppSettings.Get("ServiceName");

            MyServiceHost?.Close();
            MyServiceHost = new System.ServiceModel.ServiceHost(typeof(ErpService));
            MyServiceHost.Open();
        }


        /// <summary>
        /// Start
        /// </summary>
        private void Monitor()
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
                        if (current.Minute%1 == 0)
                        {
                            if (_enableConfirmationMonitor)
                            {
                                var task = new Thread(new ThreadStart(_erpService.ProcessConfirmationTickets));
                                task.Start();
                            }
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
                    AppHelper.WriteEventLog("Handled Exception in Procedure Start(). Reason: " + ex.Message,
                        EventLogEntryType.Error, 105);
                }
               
            } // while

        }

        /// <summary>
        /// OnStart
        /// </summary>
        /// <param name="args"></param>
        protected override void OnStart(string[] args)
        {
            try
            {
                _run = true;
  
                AppHelper.WriteEventLog("Service Starting...", EventLogEntryType.Information, 101);

                _thrMonitor = new Thread(Monitor);
                _thrMonitor.Start();

            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog(ex.Message, EventLogEntryType.Error, 105);
            }

        }

        /// <summary>
        /// OnStop
        /// </summary>
        protected override void OnStop()
        {
            try
            {
                _run = false;

                AppHelper.WriteEventLog("Service Shutting Down...", EventLogEntryType.Information, 101);
            }
            catch (Exception ex)
            {
                AppHelper.WriteEventLog(ex.Message, EventLogEntryType.Error, 105);
            }

        }
    }
}
