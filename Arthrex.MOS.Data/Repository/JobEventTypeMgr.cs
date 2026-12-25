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
    public class JobEventTypeMgr
    {
        /// <summary>
        /// GeDepartmentById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<JobEventType> GetJobEventTypeById(long id)
        {
            JobEventType result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    var q = await Task.FromResult(context.JobEventTypes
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
        /// GeDepartmentById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<JobEventType> GetJobEventTypeByCode(string code)
        {
            JobEventType result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    var q = await Task.FromResult(context.JobEventTypes
                        .SingleOrDefault(c => c.Code.Equals(code)));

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
        /// GetDepartmentsDropdownListAsync
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<JobEventType>> GetJobEventTypeDropdownListAsync()
        {
            IEnumerable<JobEventType> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.JobEventTypes.ToList());
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;
        }



        /// <summary>
        /// pass a number to delete by ID, or a name to delete by Name
        /// </summary>
        /// <param "></param>
        public async Task DeleteJobEventType(string DescriptionOrID)
        {
            if (DescriptionOrID.All(char.IsDigit))
            {

                long id = long.Parse(DescriptionOrID);

                try
                {
                    using (var context = new ERPContext())
                    {
                        var record = await Task.FromResult(context.JobEventTypes.FirstOrDefault(c => c.Id.Equals(id)));

                        if (record != null)
                        {
                            context.JobEventTypes.Remove(record);
                            await context.SaveChangesAsync();
                        }
                        else
                            throw new Exception($"No Job Event Type record found for Id={id}");
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            //deleting by name
            else
            {

                try
                {
                    using (var context = new ERPContext())
                    {
                        var record = await Task.FromResult(context.JobEventTypes.FirstOrDefault(c => c.Description.Equals(DescriptionOrID)));

                        if (record != null)
                        {
                            context.JobEventTypes.Remove(record);
                            await context.SaveChangesAsync();
                        }
                        else
                            throw new Exception($"No Job Event Type record found for Id={DescriptionOrID}");
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }

        public async Task<long> SaveJobEventTypeAsync(JobEventType JET)
        {
            long Id = 0;

            try
            {
                using (var context = new ERPContext())
                {
                    // Edit existing record
                    if (JET.Id > 0)
                    {
                        // Get the record
                        var JETUpdate = context.JobEventTypes.SingleOrDefault(c => c.Id == JET.Id);

                        if (JETUpdate != null)
                        {
                            JETUpdate.Code = JET.Code;
                            JETUpdate.Description = JET.Description;
                            JETUpdate.Description = JET.Description;
                            JETUpdate.UOM= JET.UOM;

                        }
                        else
                        {
                            throw new Exception($"No Job Event Type record for Id {JETUpdate.Id} found to update!");
                        }
                    }
                    else
                    {
                        // Create new Data Record
                        context.JobEventTypes.Add(JET);
                    }

                    await context.SaveChangesAsync();
                    Id = JET.Id;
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
