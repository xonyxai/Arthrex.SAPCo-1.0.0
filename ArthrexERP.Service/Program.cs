using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace ArthrexERP.ConfirmationService
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main()
        {
            //ServiceBase[] ServicesToRun;
            //ServicesToRun = new ServiceBase[]
            //{
            //    new ConfirmationService()
            //};
            //ServiceBase.Run(ServicesToRun);

            var tester = new Tester();
            tester.ShowDialog();
        }
    }
}
