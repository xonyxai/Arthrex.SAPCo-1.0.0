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
    public class JobSetupMgr
    {
        /// <summary>
        /// GetJobById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public JobSetup GetJobSetupById(int id)
        {
            JobSetup result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    var q = context.JobSetups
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
        /// GetJobSetupByWorkOrder
        /// </summary>
        /// <param name="workOrder"></param>
        /// <returns></returns>
        public async Task<JobSetup> GetJobSetupByWorkOrderOpMachine(string workOrder, string operation, string machine)
        {
            JobSetup result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.JobSetups
                         .FirstOrDefault(c => c.WorkOrder.Equals(workOrder) && c.Operation.Equals(operation) && c.Machine.Equals(machine)));
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;
        }

        /// <summary>
        /// SaveJobSetup
        /// </summary>
        /// <param name="jobsetup"></param>
        public long SaveJobSetup(JobSetup jobsetup)
        {

            long Id = 0;

            try
            {
                using (var context = new ERPContext())
                {
                    // Edit existing record
                    if (jobsetup.Id > 0)
                    {
                        // Get the record
                        var jobsetupUpdate = context.JobSetups.SingleOrDefault(c => c.Id == jobsetup.Id);

                        if (jobsetupUpdate != null)
                        {
                            jobsetupUpdate.Status = jobsetup.Status;

                            jobsetupUpdate.PlantCode = jobsetup.PlantCode;
                            jobsetupUpdate.Department = jobsetup.Department;
                            jobsetupUpdate.WorkCenter = jobsetup.WorkCenter;
                            jobsetupUpdate.WorkOrder = jobsetup.WorkOrder;
                            jobsetupUpdate.Operation = jobsetup.Operation;
                            jobsetupUpdate.Component = jobsetup.Component;
                            jobsetupUpdate.BatchNo = jobsetup.BatchNo;
                            jobsetupUpdate.Machine = jobsetup.Machine;
                            jobsetupUpdate.PlannedQty = jobsetup.PlannedQty;
                            jobsetupUpdate.UOM = jobsetup.UOM;
                            jobsetupUpdate.PlannedSetupTime = jobsetup.PlannedSetupTime;
                            jobsetupUpdate.Status = jobsetup.Status;
                        }
                        else
                        {
                            throw new Exception($"No Job Setup record for Id {jobsetup.Id} found to update!");
                        }
                    }
                    else
                    {
                        // Get Current date time
                        jobsetup.CreateDate = DateTime.Now;

                        // Create new Data Record
                        context.JobSetups.Add(jobsetup);
                    }

                    context.SaveChanges();
                    Id = jobsetup.Id;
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
