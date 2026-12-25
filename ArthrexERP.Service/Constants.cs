using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArthrexERP.ConfirmationService
{
    public static class Constants
    {
        /// <summary>
        /// Application Name
        /// </summary>
        public static string AppName = ConfigurationManager.AppSettings.Get("ServiceName");

        public static string SapAppServerHost = ConfigurationManager.AppSettings.Get("AppServerHost");

        public static string SapSystemNumber = ConfigurationManager.AppSettings.Get("SystemNumber");

        public static string SapSystemID = ConfigurationManager.AppSettings.Get("SystemID");

        public static string SapClient = ConfigurationManager.AppSettings.Get("Client");

        public static readonly string LdapPath = ConfigurationManager.AppSettings["LdapPath"];

        public static readonly bool EnableConfirmationMonitor = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableConfirmationMonitor"]);
    }
}
