// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Utilities.cs" company="Arthrex">
//   2015
// Arthrex SAP Connector Service Host
// </copyright>
// <summary>
//   Defines the helper methods 
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using SAP.Middleware.Connector;

namespace wcfSAPConnectorLib
{
    public class Utilities
    {
        /// <summary>
        /// WriteEventLog
        /// </summary>
        /// <param name="source"></param>
        /// <param name="message"></param>
        /// <param name="eventType"></param>
        /// <param name="eventId"></param>
        public static void WriteEventLog(string source, string message, EventLogEntryType eventType, int eventId)
        {

            // eventcreate /ID 1 /L APPLICATION /T INFORMATION  /SO MYEVENTSOURCE /D "My first log"

            if (!EventLog.SourceExists(source))
                EventLog.CreateEventSource(source, "APPLICATION");
            else
            {
                EventLog.WriteEntry(source, message, eventType, eventId);
            }
        }

        /// <summary>
        /// BuildMatAbapQuery
        /// </summary>
        /// <param name="plantCode"></param>
        /// <param name="matnr"></param>
        /// <param name="sLoc"></param>
        /// <returns></returns>
        public static string BuildMatAbapQuery(string plantCode, string matnr, string sLoc)
        {

            string query = $"(WERKS EQ '{plantCode}'";

            // Plant
            if (!string.IsNullOrEmpty(matnr))
            {
                query += $" AND MATNR EQ '{matnr}'";
            }
 
            // Storage Location
            if (!string.IsNullOrEmpty(sLoc))
            {
                query += $" AND LGORT EQ '{sLoc}'";
            }


            query += ")";

            return query;

        }

        /// <summary>
        /// GetDataTableFromRFCTable
        /// </summary>
        /// <param name="lrfcTable"></param>
        /// <returns></returns>
        public static DataTable GetDataTableFromRFCTable(IRfcTable lrfcTable)
        {
            //sapnco_util            
            DataTable loTable = new DataTable();

            //... Create ADO.Net table.            
            for (int liElement = 0; liElement < lrfcTable.ElementCount; liElement++)
            {
                RfcElementMetadata metadata = lrfcTable.GetElementMetadata(liElement);
                loTable.Columns.Add(metadata.Name);
            }

            //... Transfer rows from lrfcTable to ADO.Net table.            
            foreach (IRfcStructure row in lrfcTable)
            {
                DataRow ldr = loTable.NewRow();
                for (int liElement = 0; liElement < lrfcTable.ElementCount; liElement++)
                {
                    RfcElementMetadata metadata = lrfcTable.GetElementMetadata(liElement);
                    ldr[metadata.Name] = row.GetString(metadata.Name);
                }

                loTable.Rows.Add(ldr);
            }

            return loTable;
        }

   
        /// <summary>
        /// GetDataTableFromRFCTable
        /// </summary>
        /// <param name="lrfcTable"></param>
        /// <param name="fieldNames"></param>
        /// <returns></returns>
        public static DataTable GetDataTableFromRFCTable(IRfcTable lrfcTable, string[] fieldNames)
        {
            //sapnco_util            
            DataTable loTable = new DataTable();

            //... Create ADO.Net table.            
            foreach (var field in fieldNames)
            {
                loTable.Columns.Add(field);
            }

            //... Transfer rows from lrfcTable to ADO.Net table.            
            foreach (IRfcStructure row in lrfcTable)
            {
                DataRow ldr = loTable.NewRow();

                string[] rowData = row.GetString(0).Split(',');
                foreach (var col in loTable.Columns)
                {
                    ldr[col.ToString()] = rowData[((DataColumn)col).Ordinal];
                }
                loTable.Rows.Add(ldr);
            }

            return loTable;
        }


    }
}
