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
    public class EquipmentTypeMgr
    {
        /// <summary>
        /// GetMachineById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public MachineType GetEquipmentTypeById(int id)
        {
            MachineType result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    var q = context.EquipmentTypes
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


        public async Task<IEnumerable<MachineType>> GetEquipmentTypeListAsync()
        {
            IEnumerable<MachineType> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.EquipmentTypes.ToList());
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;
        }

        /// <summary>
        /// GetMachineByNameAsync
        /// </summary>
        /// <param name="workCenter"></param>
        /// <param name="machine"></param>
        /// <returns></returns>
        public async Task<MachineType> GetEquipmentTypeByNameAsync(string departmentCode, string equipmentTypeName)
        {
            MachineType result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.EquipmentTypes.
                        SingleOrDefault(c => c.Code.Equals(departmentCode) && c.Name.Equals(equipmentTypeName)));
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;

        }

        /// <summary>
        /// GetMachineWithDepartmentAsync
        /// </summary>
        /// <param name="workCenter"></param>
        /// <param name="machine"></param>
        /// <returns></returns>
        public MachineType GetEquipmentTypeWithDepartmentAsync(string equipmentTypeName)
        {
            MachineType result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = context.
                        EquipmentTypes.
                        Include("Department").
                        SingleOrDefault(c => c.Name.Equals(equipmentTypeName));
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;

        }


        //public async Task<IEnumerable<MachineType>> GetEquipmentTypeListAsync()
        //{
        //    IEnumerable<MachineType> result = null;

        //    try
        //    {
        //        using (var context = new ERPContext())
        //        {
        //            result = await Task.FromResult(context.EquipmentTypes.ToList());
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }

        //    return result;
        //}


        //public async Task<IEnumerable<MachineType>> GetEquipmentTypeListAsync()
        //{
        //    IEnumerable<MachineType> result = null;

        //    try
        //    {
        //        using (var context = new ERPContext())
        //        {
        //            result = await Task.FromResult(context.EquipmentTypes.ToList());
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }

        //    return result;
        //}

        /// <summary>
        /// pass a number to delete by ID, or a name to delete by Name
        /// </summary>
        /// <param "></param>
        public async Task DeleteEquipmentType(string nameOrId)
        {
            if (nameOrId.All(char.IsDigit))
            {

                long id = long.Parse(nameOrId);

                try
                {
                    using (var context = new ERPContext())
                    {
                        var record = await Task.FromResult(context.EquipmentTypes.FirstOrDefault(c => c.Id.Equals(id)));

                        if (record != null)
                        {
                            context.EquipmentTypes.Remove(record);
                            await context.SaveChangesAsync();
                        }
                        else
                            throw new Exception($"No MachineType record found for Id={id}");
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
                        var record = await Task.FromResult(context.EquipmentTypes.FirstOrDefault(c => c.Name.Equals(nameOrId)));

                        if (record != null)
                        {
                            context.EquipmentTypes.Remove(record);
                            await context.SaveChangesAsync();
                        }
                        else
                            throw new Exception($"No MachineType record found for Name={nameOrId}");
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }

        public async Task<long> SaveEquipmentTypeAsync(MachineType equipmentType)
        {
            long Id = 0;

            try
            {
                using (var context = new ERPContext())
                {
                    // Edit existing record
                    if (equipmentType.Id > 0)
                    {
                        // Get the record
                        var equipmentTypeUpdate = context.EquipmentTypes.SingleOrDefault(c => c.Id == equipmentType.Id);

                        if (equipmentTypeUpdate != null)
                        {
                            equipmentTypeUpdate.Code = equipmentType.Code;
                            equipmentTypeUpdate.Name = equipmentType.Name;

                        }
                        else
                        {
                            throw new Exception($"No Job Event record for Id {equipmentTypeUpdate.Id} found to update!");
                        }
                    }
                    else
                    {
                        // Create new Data Record
                        context.EquipmentTypes.Add(equipmentType);
                    }

                    await context.SaveChangesAsync();
                    Id = equipmentType.Id;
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
