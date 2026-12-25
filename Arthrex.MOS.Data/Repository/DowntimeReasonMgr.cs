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
    public class DowntimeReasonMgr
    {
        /// <summary>
        /// GetDowntimeReasonById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public DowntimeReason GetDowntimeReasonById(int id)
        {
            DowntimeReason result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    var q = context.DowntimeReasons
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
        /// Update
        /// </summary>
        public void Update(List<DowntimeReason> downtimeReasons)
        {
            try
            {
                using (var context = new ERPContext())
                {
                    context.Database.ExecuteSqlCommand("DELETE DowntimeReasons");

                    // Get all departments
                    var departments = context.Departments.ToList();

                    // Assign downtime reasons for each department
                    foreach (var dept in departments)
                    {

                        foreach (var reason in downtimeReasons)
                        {
                            // update department Id 
                            reason.DepartmentId = dept.Id;

                            // Create new Data Record
                            context.DowntimeReasons.Add(reason);
                        }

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
        /// pass a numeric string to delete by ID, or anything else to delete by Description
        /// </summary>
        /// <param "></param>
        public async Task DeleteDowntimeReason(string descOrId)
        {
            if (descOrId.All(char.IsDigit))
            {

                long id = long.Parse(descOrId);

                try
                {
                    using (var context = new ERPContext())
                    {
                        var record = await Task.FromResult(context.DowntimeReasons.FirstOrDefault(c => c.Id.Equals(id)));

                        if (record != null)
                        {
                            context.DowntimeReasons.Remove(record);
                            await context.SaveChangesAsync();
                        }
                        else
                            throw new Exception($"No Downtime Reason record found for Id = {id}");
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            //deleting by description
            else
            {

                try
                {
                    using (var context = new ERPContext())
                    {
                        var record = await Task.FromResult(context.DowntimeReasons.FirstOrDefault(c => c.Description.Equals(descOrId)));

                        if (record != null)
                        {
                            context.DowntimeReasons.Remove(record);
                            await context.SaveChangesAsync();
                        }
                        else
                            throw new Exception($"No Downtime Reason record found for Description = {descOrId}");
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }


        /// <summary>
        /// For updating downtime reason without copying to all departments
        /// </summary>
        /// <param name="downtimeReason"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<long> UpdateSingle(DowntimeReason downtimeReason)
        {
            long Id = 0;

            try
            {
                using (var context = new ERPContext())
                {
                    // Edit existing record
                    if (downtimeReason.Id > 0)
                    {
                        // Get the record
                        var DowntimeReasonUpdate = context.DowntimeReasons.SingleOrDefault(c => c.Id == downtimeReason.Id);

                        if (DowntimeReasonUpdate != null)
                        {
                            DowntimeReasonUpdate.Code = downtimeReason.Code;
                            DowntimeReasonUpdate.Description = downtimeReason.Description;
                            DowntimeReasonUpdate.DepartmentId = downtimeReason.DepartmentId;

                        }
                        else
                        {
                            throw new Exception($"No Downtime Reason record for Id {DowntimeReasonUpdate.Id} found to update!");
                        }
                    }
                    else
                    {
                        // Create new Data Record
                        context.DowntimeReasons.Add(downtimeReason);
                    }

                    await context.SaveChangesAsync();
                    Id = downtimeReason.Id;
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


        /// <summary>
        /// GetDowntimeReasonDropdownListAsync
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<DowntimeReason>> GetDowntimeReasonDropdownListAsync()
        {
            IEnumerable<DowntimeReason> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.DowntimeReasons.ToList().OrderBy(c => c.Code));
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;
        }


        /// <summary>
        /// GetDowntimeReasonDropdownListAsync
        /// </summary>
        /// <param name="departmentName"></param>
        /// <returns></returns>
        public async Task<IEnumerable<DowntimeReason>> GetDowntimeReasonDropdownListByDepartmentAsync(string departmentName)
        {
            IEnumerable<DowntimeReason> result = null;

            try
            {
                using (var context = new ERPContext())
                {

                    //result = await Task.FromResult(context.DowntimeReasons
                    //    .Include("Department")
                    //    .Where(c => c.Department.Name.Equals(departmentName)).ToList()
                    //    .Select(p => new DowntimeReason() {
                    //            Id = p.Id,
                    //            Code = p.Code,
                    //            Description = p.Description
                    //    }));


                    result = await Task.FromResult(context.DowntimeReasons
                        .Include("Department")
                        .Where(c => c.Department.Name.Equals(departmentName)).ToList());
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;
        }

        /// <summary>
        /// GetDowntimeReasonDropdownListAsync
        /// </summary>
        /// <param name="departmentName"></param>
        /// <returns></returns>
        public async Task<IEnumerable<DowntimeReason>> GetDowntimeListByDepartmentIdAsync(long deptId)
        {
            IEnumerable<DowntimeReason> result = null;

            try
            {
                using (var context = new ERPContext())
                {

                    result = await Task.FromResult(context.DowntimeReasons
                        .Where(c => c.DepartmentId.Equals(deptId)).ToList());
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;
        }

    }
}
