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
    public class ShiftMgr
    {
        /// <summary>
        /// Get shift by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Shift> GetShiftById(long id)
        {
            Shift result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    var q = await Task.FromResult(context.Shifts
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
        /// Find Shift /w closest name to seek
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Shift> GetShiftByNameSeek(string seek)
        {
            Shift result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    var q = await Task.FromResult(context.Shifts
                        .First(c => c.Name.Contains(seek.Trim(" \t\n\\\"".ToCharArray()))));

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
        public async Task<IEnumerable<Shift>> GetShiftsList()
        {
            IEnumerable<Shift> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.Shifts.ToList());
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
        public async Task DeleteShift(string NameOrID)
        {
            if (NameOrID.All(char.IsDigit))
            {

                long id = long.Parse(NameOrID);

                try
                {
                    using (var context = new ERPContext())
                    {
                        var record = await Task.FromResult(context.Shifts.FirstOrDefault(c => c.Id.Equals(id)));

                        if (record != null)
                        {
                            context.Shifts.Remove(record);
                            await context.SaveChangesAsync();
                        }
                        else
                            throw new Exception($"No Shift record found for Id = {id}");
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
                        var record = await Task.FromResult(context.Shifts.FirstOrDefault(c => c.Name.Equals(NameOrID)));

                        if (record != null)
                        {
                            context.Shifts.Remove(record);
                            await context.SaveChangesAsync();
                        }
                        else
                            throw new Exception($"No Shift record found for Name = {NameOrID}");
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }

        public async Task<long> SaveShiftAsync(Shift shift)
        {
            long Id = 0;

            try
            {
                using (var context = new ERPContext())
                {
                    // Edit existing record
                    if (shift.Id > 0)
                    {
                        // Get the record
                        var ShiftUpdate = context.Shifts.SingleOrDefault(c => c.Id == shift.Id);

                        if (ShiftUpdate != null)
                        {
                            ShiftUpdate.Name = shift.Name;
                            ShiftUpdate.StartTime = shift.StartTime;
                            ShiftUpdate.EndTime = shift.EndTime;
                            ShiftUpdate.ShiftLength = shift.ShiftLength;
                            ShiftUpdate.DepartmentId = shift.DepartmentId;

                        }
                        else
                        {
                            throw new Exception($"No Shift record for Id {ShiftUpdate.Id} found to update!");
                        }
                    }
                    else
                    {
                        // Create new Data Record
                        context.Shifts.Add(shift);
                    }

                    await context.SaveChangesAsync();
                    Id = shift.Id;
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
