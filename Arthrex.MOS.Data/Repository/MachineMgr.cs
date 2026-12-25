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
    public class MachineMgr
    {
        /// <summary>
        /// GetMachineById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Machine GetMachineById(int id)
        {
            Machine result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    var q = context.Machines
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
        /// GetMachineByNameAsync
        /// </summary>
        /// <param name="workCenter"></param>
        /// <param name="machine"></param>
        /// <returns></returns>
        public async Task<Machine> GetMachineByNameAsync(string departmentCode, string machineName)
        {
            Machine result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.Machines.
                        SingleOrDefault(c => c.Department.Code.Equals(departmentCode) && c.Name.Equals(machineName)));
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
        public Machine GetMachineWithDepartmentAsync(string machineName)
        {
            Machine result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = context.
                        Machines.
                        Include("Department").
                        SingleOrDefault(c => c.Name.Equals(machineName));
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;

        }

        /// <summary>
        /// GetMachienListAsync
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<Machine>> GetMachineListAsync()
        {
            IEnumerable<Machine> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.Machines.ToList());
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;
        }

        /// <summary>
        /// GetMachineTypeListAsync - 
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<MachineType>> GetMachineTypeListAsync()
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
        /// DeleteMachine - pass a number to delete by ID, or a name to delete by Name
        /// </summary>
        /// <param "></param>
        public async Task DeleteMachine(string nameOrId)
        {
            if (nameOrId.All(char.IsDigit))
            {

                long id = long.Parse(nameOrId);

                try
                {
                    using (var context = new ERPContext())
                    {
                        var record = await Task.FromResult(context.Machines.FirstOrDefault(c => c.Id.Equals(id)));

                        if (record != null)
                        {
                            context.Machines.Remove(record);
                            await context.SaveChangesAsync();
                        }
                        else
                            throw new Exception($"No Machine record found for Id = {id}");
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
                        var record = await Task.FromResult(context.Machines.FirstOrDefault(c => c.Name.Equals(nameOrId)));

                        if (record != null)
                        {
                            context.Machines.Remove(record);
                            await context.SaveChangesAsync();
                        }
                        else
                            throw new Exception($"No Machine record found for Name = {nameOrId}");
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }

        /// <summary>
        /// SaveMachineAsync - Update and New Data function
        /// </summary>
        /// <param name="machine"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<long> SaveMachineAsync(Machine machine)
        {
            long Id = 0;

            try
            {
                using (var context = new ERPContext())
                {
                    // Edit existing record
                    if (machine.Id > 0)
                    {
                        // Get the record
                        var machineUpdate = context.Machines.SingleOrDefault(c => c.Id == machine.Id);

                        if (machineUpdate != null)
                        {
                            machineUpdate.Code = machine.Code;
                            machineUpdate.Name = machine.Name;
                            machineUpdate.Description = machine.Description;
                            machineUpdate.Casper = machine.Casper;
                            machineUpdate.Cavities = machine.Cavities;
                            machineUpdate.Sap_EquipmentId = machine.Sap_EquipmentId;
                            machineUpdate.Sap_MeasurePt = machine.Sap_MeasurePt;
                            machineUpdate.DepartmentId = machine.DepartmentId;
                            machineUpdate.EquipmentTypeId = machine.EquipmentTypeId;
                            machineUpdate.PhtPort = machine.PhtPort;
                            //machineUpdate.BadgeReader_MAC_Address = machine.BadgeReader_MAC_Address;
                        }
                        else
                        {
                            throw new Exception($"No Machine record for Id {machineUpdate.Id} found to update!");
                        }
                    }
                    else
                    {
                        // Create new Data Record
                        context.Machines.Add(machine);
                    }

                    await context.SaveChangesAsync();
                    Id = machine.Id;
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
