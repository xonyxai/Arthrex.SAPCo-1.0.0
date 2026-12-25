using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace ArthrexERP.ConfirmationService
{
    public class AppHelper
    {
        /// <summary>
        /// WriteEventLog
        /// </summary>
        /// <param name="message"></param>
        /// <param name="eventType"></param>
        /// <param name="eventID"></param>
        public static void WriteEventLog(string message, EventLogEntryType eventType, int eventID)
        {

            if (!EventLog.SourceExists(Constants.AppName))
                EventLog.CreateEventSource(Constants.AppName, "APPLICATION");

            else
            {
                EventLog.WriteEntry(Constants.AppName, message, eventType, eventID);
            }

        }

    }
}
