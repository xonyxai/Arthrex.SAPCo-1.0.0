using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Arthrex.MOS.Core;
using Arthrex.MOS.Core.Models;

namespace Arthrex.MOS.Data.Repository
{
    public class ConfirmationMgr
    {
        /// <summary>
        /// GeTimeTicket
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Confirmation GetConfirmationById(long id)
        {
            Confirmation result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    var q = context.Confirmations
                        .SingleOrDefault(c => c.Id.Equals(id));

                    result = q;
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;
        }

        /// <summary>
        /// GeTicketByStatus
        /// </summary>
        /// <param name="recStatus"></param>
        /// <param name="extSystem"></param>
        /// <returns></returns>
        public List<Confirmation> GeTicketByStatus(Core.Enums.ConfirmationStatus recStatus)
        {
            List<Confirmation> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    var q = context.Confirmations
                        .Where(c => c.Status == recStatus);

                    result = q.ToList<Confirmation>();
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;
        }

        /// <summary>
        /// GeTicketByType
        /// </summary>
        /// <param name="confirmationType"></param>
        /// <param name="extSystem"></param>
        /// <returns></returns>
        public List<Confirmation> GetConfirmations(string workOrder, string operation, Enums.ConfirmationStatus[] recStatus, Enums.ConfirmationType[] confirmationType)
        {
            List<Confirmation> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    var q = context.Confirmations
                        .Where(c => recStatus.Contains(c.Status) &&
                            confirmationType.Contains(c.ConfirmationType) &&
                            c.WorkOrder.Equals(workOrder) &&
                            c.Operation.Equals(operation));

                    result = q.ToList<Confirmation>();
                }
            }
            catch (Exception)
            {

                throw;
            }

            return result;
        }

        /// <summary>
        /// GeTicketByStatus
        /// </summary>
        /// <param name="recStatus"></param>
        /// <param name="extSystem"></param>
        /// <returns></returns>
        public List<Confirmation> GeTicketByStatusList(Enums.ConfirmationStatus[] recStatus)
        {
            List<Confirmation> result = null;

            try
            {

                using (var context = new ERPContext())
                {
                    var q = context.Confirmations
                        .Where(c => recStatus.Contains(c.Status));

                    result = q.ToList<Confirmation>();
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;
        }


        /// <summary>
        /// ErrorRecordsExist
        /// </summary>
        /// <param name="workOrder"></param>
        /// <param name="operation"></param>
        /// <returns></returns>
        public bool ErrorRecordsExist(string workOrder, string operation)
        {
            bool result = false;

            try
            {
                using (var context = new ERPContext())
                {
                    result  = context.Confirmations
                        .Any(c => c.Status == Enums.ConfirmationStatus.Error &&
                             c.WorkOrder.Equals(workOrder) && c.Operation.Equals(operation));
                }
            }
            catch (Exception)
            {
                throw;
            }

            return result;
        }


        /// <summary>
        /// UpdateConfNumber
        /// </summary>
        /// <param name="timeTicket"></param>
        public void UpdateConfNumber(Confirmation timeTicket)
        {
            try
            {
                using (var context = new ERPContext())
                {

                    var timeTicketupUpdate = context.Confirmations.FirstOrDefault(m => m.Id.Equals(timeTicket.Id));

                    if (timeTicketupUpdate != null)
                    {
                        // Update exisiting Job record
                        timeTicketupUpdate.ConfirmationNo = timeTicket.ConfirmationNo;
                        timeTicketupUpdate.ConfirmationCnt = timeTicket.ConfirmationCnt;
                        timeTicketupUpdate.Status = timeTicket.Status;
                        timeTicketupUpdate.ConfirmationTxt = timeTicket.ConfirmationTxt;
                        timeTicketupUpdate.BAPI_Error_Message = timeTicket.BAPI_Error_Message;

                        context.SaveChanges();
                    }
                }
            }
            catch (DbEntityValidationException dbEx)
            {
                var err = new StringBuilder();

                foreach (var validationErrors in dbEx.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        err.Append(string.Format("Property: {0} Error: {1}", validationError.PropertyName, validationError.ErrorMessage));
                    }
                }

                throw new Exception(err.ToString());
            }
        }

        /// <summary>
        /// SaveConfirmation
        /// </summary>
        /// <param name="timeTicket"></param>
        public long SaveConfirmation(Confirmation timeTicket)
        {

            long Id = 0;

            try
            {
                using (var context = new ERPContext())
                {
                    //Not sure what max can be. Only handle the first 220 characters of a BAPI Error Message. 
                    timeTicket.BAPI_Error_Message = timeTicket.BAPI_Error_Message.Length <= 220
                        ? timeTicket.BAPI_Error_Message
                        : timeTicket.BAPI_Error_Message.Substring(0, 220);

                    // Edit existing record
                    if (timeTicket.Id > 0)
                    {
                        // Get the record
                        var timeTicketUpdate = context.Confirmations.SingleOrDefault(c => c.Id == timeTicket.Id);

                        if (timeTicketUpdate != null)
                        {
                            timeTicketUpdate.Status = timeTicket.Status;
                            timeTicketUpdate.ConfirmationType = timeTicket.ConfirmationType;
                            timeTicketUpdate.Backflush = timeTicket.Backflush;
                            timeTicketUpdate.PlantCode = timeTicket.PlantCode;
                            timeTicketUpdate.WorkCenter = timeTicket.WorkCenter;
                            timeTicket.PostingDate = timeTicket.PostingDate;
                            timeTicketUpdate.ConfirmationNo = timeTicket.ConfirmationNo;
                            timeTicketUpdate.ConfirmationCnt = timeTicket.ConfirmationCnt;
                            timeTicketUpdate.EmployeeCnt = timeTicket.EmployeeCnt;
                            timeTicketUpdate.WorkOrder = timeTicket.WorkOrder;
                            timeTicketUpdate.Operation = timeTicket.Operation;
                            timeTicket.BatchNumber = timeTicket.BatchNumber;
                            timeTicketUpdate.Component = timeTicket.Component;
                            timeTicketUpdate.UserName = timeTicket.UserName;
                            timeTicketUpdate.Yield = timeTicket.Yield;
                            timeTicketUpdate.Scrap = timeTicket.Scrap;
                            timeTicketUpdate.Rework = timeTicket.Rework;
                            timeTicketUpdate.ConfirmationNo = timeTicket.ConfirmationNo;
                            timeTicketUpdate.ConfirmationCnt = timeTicket.ConfirmationCnt;
                            timeTicketUpdate.ConfirmationUnits = timeTicket.ConfirmationUnits;
                            timeTicketUpdate.ScrapReasonCode = timeTicket.ScrapReasonCode;
                            timeTicketUpdate.ConfirmationTxt = timeTicket.ConfirmationTxt;
                            timeTicketUpdate.CreatedBy = timeTicket.CreatedBy;
                            timeTicketUpdate.Final_Conf = timeTicket.Final_Conf;
                            timeTicketUpdate.BAPI_Error_Message = timeTicket.BAPI_Error_Message;
                        }
                        else
                        {
                            throw new Exception($"No confirmation record for Order Id {timeTicket.WorkOrder} found to update!");
                        }
                    }
                    else
                    {
                        // Create new confirmation record
                        context.Confirmations.Add(timeTicket);
                    }

                    context.SaveChanges();
                    Id = timeTicket.Id;
                }
            }
            catch (Exception)
            {
                throw;
            }

            return Id;
        }
    }
}
