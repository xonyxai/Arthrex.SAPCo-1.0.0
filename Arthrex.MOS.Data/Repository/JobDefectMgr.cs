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
    public class JobDefectMgr
    {

        /// <summary>
        /// GetSetupTypeById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<JobDefect> GetJobDefectById(long id)
        {
            JobDefect result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    var q = await Task.FromResult(context.JobDefects
                        .SingleOrDefault(c => c.Id.Equals(id)));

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
        /// SaveJobEvent
        /// </summary>
        /// <param name="jobevent"></param>
        public long SaveJobDefect(JobDefect jobDefect)
        {
            long Id = 0;
            try
            {
                using (var context = new ERPContext())
                {
                    // Edit existing record
                    if (jobDefect.Id > 0)
                    {
                        // Get the record
                        var jobDefectUpdate = context.JobDefects.SingleOrDefault(c => c.Id == jobDefect.Id);

                        if (jobDefectUpdate != null)
                        {
                            jobDefectUpdate.Operator = jobDefect.Operator;
                            jobDefectUpdate.DefectDateTime = DateTime.Now;
                            jobDefectUpdate.Count = jobDefect.Count;
                            jobDefectUpdate.Comment = jobDefect.Comment;
                            jobDefectUpdate.JobSetupId = jobDefect.JobSetupId;
                            jobDefectUpdate.DefectId = jobDefect.DefectId;
                        }
                        else
                        {
                            throw new Exception($"No Job Defect record for Id {jobDefectUpdate.Id} found to update!");
                        }
                    }
                    else
                    {
                        // Create new Data Record
                        context.JobDefects.Add(jobDefect);
                    }

                    context.SaveChanges();
                    Id = jobDefect.Id;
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
