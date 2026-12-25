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
    public class JobEventMgr
    {
        /// <summary>
        /// GetJobEventById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public JobEvent GetJobEventById(int id)
        {
            JobEvent result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    var q = context.JobEvents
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
        /// GetIncompleteJobEvent
        /// </summary>
        /// <returns></returns>
        public async Task<JobEvent> GetIncompleteJobEvent(long jobSetupId)
        {
            JobEvent result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    // Return incomplete JobEvent record (ie EventStopTime = null) for the Job where event type is Setup or Downtime.
                    result = await Task.FromResult(context.JobEvents
                        .Include("JobEventType")
                        .FirstOrDefault(c =>
                            c.JobSetupId.Equals(jobSetupId) && 
                            c.EventStopTime == null &&                 
                            (c.JobEventType.Code.Equals("0001") ||    // Code 0001 = Setup Event
                            c.JobEventType.Code.Equals("0005"))));    // Code 0005 = Downtime Event
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;
        }

        /// <summary>
        /// GetIncompleteJobEvent
        /// </summary>
        /// <returns></returns>
        public async Task<JobEvent> GetIncompleteBreakLunchJobEvent(long jobSetupId)
        {
            JobEvent result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    // Return incomplete JobEvent record (ie EventStopTime = null) for the Job where event type is Setup or Downtime.
                    result = await Task.FromResult(context.JobEvents
                        .Include("JobEventType")
                        .FirstOrDefault(c =>
                            c.JobSetupId.Equals(jobSetupId) &&
                            c.EventStopTime == null &&
                            (c.JobEventType.Code.Equals("0010") ||    // Code 0010 = Lunch Event
                            c.JobEventType.Code.Equals("0011"))));    // Code 0011 = Break Event
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;
        }

        /// <summary>
        /// GetJobsEventsByWorkOrderOp
        /// </summary>
        /// <param name="workOrder"></param>
        /// <param name="operation"></param>
        /// <returns></returns>
        public async Task<IEnumerable<JobEvent>> GetJobsEventsByWorkOrderOpAsync(string workOrder, string operation)
        {
            IEnumerable<JobEvent> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    var q = await Task.FromResult(context.JobEvents
                        .Include("JobSetup")
                        .Where(c => c.JobSetup.WorkOrder.Equals(workOrder) && c.JobSetup.Operation.Equals(operation)).ToList());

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
        /// GetJobsEventsByJobSetup
        /// </summary>
        /// <returns></returns>
        public async Task<List<JobEvent>> GetJobsEventsByJobSetupAsync(JobSetup jobSetup)
        {
            List<JobEvent> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.JobEvents
                        .Include("JobSetup")
                        .Where(c => c.JobSetup.WorkOrder.Equals(jobSetup.WorkOrder) && c.JobSetup.Operation.Equals(jobSetup.Operation))
                        .OrderByDescending(c => c.EventStartTime)
                        .ToList());
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;
        }

        /// <summary>
        /// GetJobsEventsByJobSetupIdAsync
        /// </summary>
        /// <returns></returns>
        public async Task<List<JobEvent>> GetJobsEventsByJobSetupIdAsync(long id)
        {
            List<JobEvent> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.JobEvents
                        .Include("JobEventType")
                        .Where(c => c.JobSetupId.Equals(id)).ToList());
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;
        }

        /// <summary>
        /// GetJobsEventsByJobSetupIdAsync
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> IsJobSetupAvailabledAsync(long id)
        {
            bool result = false;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.JobEvents
                               .Include("JobEventType")
                               .Any(c => c.JobSetupId.Equals(id) && c.JobEventType.Code.Equals("0001")));
                }
            }
            catch (Exception)
            {
                return false;
            }

            return result;
        }
        
        /// <summary>
        /// DeleteJobEvent
        /// </summary>
        /// <param name="id"></param>
        public async Task DeleteJobEvent(long id)
        {
            try
            {
                using (var context = new ERPContext())
                {
                    var record = await Task.FromResult(context.JobEvents.FirstOrDefault(c => c.Id.Equals(id)));
                    if (record != null)
                    {
                        context.JobEvents.Remove(record);
                        await context.SaveChangesAsync();
                    }
                    else
                        throw new Exception($"No JobEvent record found for Id={id}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        /// <summary>
        /// SaveJobEvent
        /// </summary>
        /// <param name="jobevent"></param>
        public async Task<long> SaveJobEvent(JobEvent jobevent)
        {
            long Id = 0;

            try
            {
                using (var context = new ERPContext())
                {
                    // Edit existing record
                    if (jobevent.Id > 0)
                    {
                        // Get the record
                        var jobeventUpdate = context.JobEvents.SingleOrDefault(c => c.Id == jobevent.Id);

                        if (jobeventUpdate != null)
                        {
                            jobeventUpdate.EventStartTime = jobevent.EventStartTime;
                            jobeventUpdate.EventStopTime = jobevent.EventStopTime;
                            jobeventUpdate.Operator = jobevent.Operator;
                            jobeventUpdate.JobEventTypeId = jobevent.JobEventTypeId;
                            jobeventUpdate.Value = jobevent.Value;
                            jobeventUpdate.ReasonCode = jobevent.ReasonCode;
                            jobeventUpdate.Comment = jobevent.Comment;
                            jobeventUpdate.JobSetupId = jobevent.JobSetupId;
                        }
                        else
                        {
                            throw new Exception($"No Job Event record for Id {jobeventUpdate.Id} found to update!");
                        }
                    }
                    else
                    {
                        // Create new Data Record
                        context.JobEvents.Add(jobevent);
                    }

                    await context.SaveChangesAsync();
                    Id = jobevent.Id;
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

            return Id;
        }
    }
}
