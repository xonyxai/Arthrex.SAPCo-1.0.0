using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arthrex.MOS.Core
{
    public class Enums
    {

        /// <summary>
        /// Security groups
        /// </summary>
        public enum SecurityLevel
        {
            NotAuthorized,
            Administrator,
            Supervisor,
            Operator
        }

        public enum ConfirmationStatus
        {
            Unprocessed,     // Supervisor override error status
            Processed,       // Processed successfully. No errors
            Error            // BAPI error
        }

        public enum ConfirmationType
        {
            Create,
            Cancellation,
        }

        public enum SetupTypes
        {
            FullSetup,
            PartialSetup,
            BSBSetup
        }

        public enum JobSetupStatus
        {
            NewJob,
            Start,
            InSetup,
            Stopped,
            Complete
        }

        public enum JobEventType
        {
            JobStart,
            JobSetup,
            ConfYield,
            ConfRework,
            ConfScrap,
            Downtime,
            JobStop,
            MiscCommunication
        }
    }
}
