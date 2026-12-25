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
    public class ScrapReasonMgr
    {
        /// <summary>
        /// GetScrapReasonById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ScrapReason GetScrapReasonById(int id)
        {
            ScrapReason result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    var q = context.ScrapReasons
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
        public void Update(List<ScrapReason> scrapReasons)
        {

            try
            {
                using (var context = new ERPContext())
                {
                    context.Database.ExecuteSqlCommand("DELETE ScrapReasons");

                    // Get all departments
                    var departments = context.Departments.ToList();

                    // Assign scrap reasons for each department
                    foreach (var dept in departments)
                    {

                        foreach (var reason in scrapReasons)
                        {
                            // update department Id 
                            reason.DepartmentId = dept.Id;

                            // Create new Data Record
                            context.ScrapReasons.Add(reason);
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
        /// For updating scrap reason without copying to all departments
        /// </summary>
        /// <param name="scrapReason"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<long> UpdateSingle(ScrapReason scrapReason)
        {
            long Id = 0;

            try
            {
                using (var context = new ERPContext())
                {
                    // Edit existing record
                    if (scrapReason.Id > 0)
                    {
                        // Get the record
                        var scrapReasonUpdate = context.ScrapReasons.SingleOrDefault(c => c.Id == scrapReason.Id);

                        if (scrapReasonUpdate != null)
                        {
                            scrapReasonUpdate.Code = scrapReason.Code;
                            scrapReasonUpdate.Name = scrapReason.Name;
                            scrapReasonUpdate.DepartmentId = scrapReason.DepartmentId;

                        }
                        else
                        {
                            throw new Exception($"No Scrap Reason record for Id {scrapReasonUpdate.Id} found to update!");
                        }
                    }
                    else
                    {
                        // Create new Data Record
                        context.ScrapReasons.Add(scrapReason);
                    }

                    await context.SaveChangesAsync();
                    Id = scrapReason.Id;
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
        /// pass a numeric string to delete by ID, or anything else to delete by Name
        /// </summary>
        /// <param "></param>
        public async Task DeleteScrapReason(string nameOrId)
        {
            if (nameOrId.All(char.IsDigit))
            {

                long id = long.Parse(nameOrId);

                try
                {
                    using (var context = new ERPContext())
                    {
                        var record = await Task.FromResult(context.ScrapReasons.FirstOrDefault(c => c.Id.Equals(id)));

                        if (record != null)
                        {
                            context.ScrapReasons.Remove(record);
                            await context.SaveChangesAsync();
                        }
                        else
                            throw new Exception($"No Scrap Reason record found for Id = {id}");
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
                        var record = await Task.FromResult(context.ScrapReasons.FirstOrDefault(c => c.Name.Equals(nameOrId)));

                        if (record != null)
                        {
                            context.ScrapReasons.Remove(record);
                            await context.SaveChangesAsync();
                        }
                        else
                            throw new Exception($"No Scrap Reason record found for Name = {nameOrId}");
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }


        /// <summary>
        /// GetScrapReasonDropdownListAsync
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<ScrapReason>> GetScrapReasonDropdownListAsync()
        {
            IEnumerable<ScrapReason> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.ScrapReasons.ToList().OrderBy(c => c.Code));
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;
        }

        /// <summary>
        /// GetScrapReasonDropdownListAsync
        /// </summary>
        /// <param name="departmentName"></param>
        /// <returns></returns>
        public async Task<IEnumerable<ScrapReason>> GetScrapReasonDropdownListByDepartmentAsync(string departmentName)
        {
            IEnumerable<ScrapReason> result = null;

            try
            {
                using (var context = new ERPContext())
                {

                    result = await Task.FromResult(context.ScrapReasons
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


    }
}
 