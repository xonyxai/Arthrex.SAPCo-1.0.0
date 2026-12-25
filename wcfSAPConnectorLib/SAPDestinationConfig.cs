
// --------------------------------------------------------------------------------------------------------------------
// <copyright file=" DestinationConfig.cs" company="Arthrex">
//   2015
// Arthrex SAP Connector Service Host
// </copyright>
// <summary>
//   Defines the SAP Connection Paramters 
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System.Configuration;
using SAP.Middleware.Connector;

namespace wcfSAPConnectorLib
{
    public class DestinationConfig : IDestinationConfiguration
    {

        public event RfcDestinationManager.ConfigurationChangeHandler ConfigurationChanged;

        public RfcConfigParameters GetParameters(string destinationName)
        {


            
            RfcConfigParameters parms = new RfcConfigParameters
            {
                {RfcConfigParameters.AppServerHost, ConfigurationManager.AppSettings["AppServerHost"]},
                {RfcConfigParameters.SystemNumber, ConfigurationManager.AppSettings["SystemNumber"]},
                {RfcConfigParameters.SystemID, ConfigurationManager.AppSettings["SystemID"]},
                {RfcConfigParameters.User, ConfigurationManager.AppSettings["User"]},
                {RfcConfigParameters.Password, ConfigurationManager.AppSettings["Password"]},
                {RfcConfigParameters.Client, ConfigurationManager.AppSettings["Client"]},
                {RfcConfigParameters.Language, ConfigurationManager.AppSettings["Language"]},
                {RfcConfigParameters.PoolSize, ConfigurationManager.AppSettings["PoolSize"]},
                {RfcConfigParameters.PeakConnectionsLimit, ConfigurationManager.AppSettings["PeakConnectionsLimit"]},
                {RfcConfigParameters.ConnectionIdleTimeout, ConfigurationManager.AppSettings["ConnectionIdleTimeout"]}
            };



            return parms;
        }

        public void OnConfigurationChanged(string destinationName, RfcConfigurationEventArgs args)
        {
            // If the client(s) list is not empty
            // Dispatch the event to the client(s)
            ConfigurationChanged?.Invoke(destinationName, args);
        }
        

        public bool ChangeEventsSupported()
        {
            return false;
        }

     }
}
