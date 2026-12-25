using Arthrex.MOS.Core.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Arthrex.MOS.Data.Repository
{
    public class OperatorStatusLogMgr
    {
        /// <summary>
        /// GetOperatorStatusLogById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<OperatorStatusLog> GetOperatorStatusLogById(long id)
        {
            OperatorStatusLog result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    var q = context.OperatorStatusLog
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
        /// GetOperatorStatusLogsByUsernameAsync
        /// </summary>
        /// <param name="workCenter"></param>
        /// <param name="machine"></param>
        /// <returns></returns>
        public async Task<IEnumerable<OperatorStatusLog>> GetOperatorStatusLogsByUsernameAsync(string username)
        {
            List<OperatorStatusLog> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.OperatorStatusLog.ToList().FindAll(c => c.User == username));
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;

        }

        /// <summary>
        /// GetOperatorStatusLogsByWO
        /// </summary>
        /// <param name="workCenter"></param>
        /// <param name="machine"></param>
        /// <returns></returns>
        public async Task<IEnumerable<OperatorStatusLog>> GetOperatorStatusLogsByWO(string workorder)
        {
            List<OperatorStatusLog> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = context.
                        OperatorStatusLog.ToList()
                        .FindAll(c => c.WorkOrder.Equals(workorder));
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;

        }


        public async Task<dynamic> GetEntryUsingExactDates(int? id = null, DateTime? loginDate = null, string logoutDate = null, string user = null, string status = null, string workOrder = null, string machineId = null)
        {
            //Create array of all args
            dynamic[] args = { id, loginDate, logoutDate, user, status, workOrder, machineId };

            //Check if arg-array if fully null
            if (args.All(x => x == null)) return @"Need more information";

            //Poll table for results
            var Results = (await GetOperatorStatusLogListAsync()).ToList().FindAll
            (
                x =>
                    id.HasValue ? x.Id == id : true &
                        loginDate.HasValue ? x.LoginDate == loginDate : true &
                        logoutDate != null
                            ? (logoutDate?.ToLower() == "null")
                                ? x.LogoutDate == null
                                : x.LogoutDate == DateTime.Parse(logoutDate)
                            : true &
                    user != null ? x.User == user : true &
                    status != null ? x.Status == status : true &
                    workOrder != null ? x.WorkOrder == workOrder : true &
                    machineId != null ? x.MachineID == machineId : true
            );

            //Check if any matches returned
            return Results.Count > 0 ? (dynamic)Results : @"No matching data";
        }
        

        public async Task<dynamic> GetOperatorStatusLogUsingDateSpans(int? id = null, DateTime? loginDateStart = null, DateTime? loginDateEnd = null, DateTime? logoutDateStart = null, DateTime? logoutDateEnd = null, string user = null, string status = null, string workOrder = null, string machineId = null)
        {
            //Create array of all args
            dynamic[] args = { id, loginDateStart, loginDateEnd, logoutDateStart, logoutDateEnd, user, status, workOrder, machineId };

            //Check if arg-array if fully null OR
            //if one of the pairs datespans are null
            if
            (
                args.All(x => x == null)
            //(!loginDateStart.HasValue | !loginDateEnd.HasValue) |
            //(!logoutDateStart.HasValue | !logoutDateEnd.HasValue)
            )
                return @"Need more information";

            //Poll table for results
            var Results = (await GetOperatorStatusLogListAsync()).ToList().FindAll
            (
                x =>
                    id.HasValue ? x.Id == id : true &
                    //loginDateStart.HasValue & loginDateEnd.HasValue ? loginDateStart <= x.LoginDate & x.LoginDate <= loginDateEnd : true &
                    //logoutDateStart.HasValue & logoutDateEnd.HasValue ? logoutDateStart <= x.LogoutDate & x.LogoutDate <= logoutDateEnd : true &

                    loginDateStart.HasValue
                    ?
                        loginDateEnd.HasValue
                        ?
                            //both are defined, so keep within "finite" range
                            loginDateStart <= x.LoginDate & x.LoginDate <= loginDateEnd
                        :
                            //only start is defined, so get everything after
                            loginDateStart <= x.LoginDate
                    :
                        loginDateEnd.HasValue
                        ?
                            //only end is defined, so get everything before
                            x.LoginDate <= loginDateEnd
                        : true &

                    logoutDateStart.HasValue
                    ?
                        logoutDateEnd.HasValue
                        ?
                            //both are defined, so keep within "finite" range
                            logoutDateStart <= x.LogoutDate & x.LogoutDate <= logoutDateEnd
                        :
                            //only start is defined, so get everything after
                            logoutDateStart <= x.LogoutDate
                    :
                        logoutDateEnd.HasValue
                        ?
                            //only end is defined, so get everything before
                            x.LogoutDate <= logoutDateEnd
                        : true &

                    user != null ? x.User == user : true &
                    status != null ? x.Status == status : true &
                    workOrder != null ? x.WorkOrder == workOrder : true &
                    machineId != null ? x.MachineID == machineId : true
            );

            //Check if any matches returned
            return Results.Count > 0 ? (dynamic)Results : @"No matching data";
        }

        /// <summary>
        /// GetOperatorStatusLogListAsync
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<OperatorStatusLog>> GetOperatorStatusLogListAsync()
        {
            IEnumerable<OperatorStatusLog> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.OperatorStatusLog.ToList());
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;
        }


        /// <summary>
        /// DeleteOperatorStatusLog - pass a number to delete by ID, or a name to delete by Name
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task DeleteOperatorStatusLog(long id)
        {
            

            try
            {
                using (var context = new ERPContext())
                {
                    var record = await Task.FromResult(context.OperatorStatusLog.FirstOrDefault(c => c.Id.Equals(id)));

                    if (record != null)
                    {
                        context.OperatorStatusLog.Remove(record);
                        await context.SaveChangesAsync();
                    }
                    else
                        throw new Exception($"No OperatorStatusLog record found for Id = {id}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            
        }

        /// <summary>
        /// _UpdateOperatorStatusLogAsync - Pushes update from UpdateOperatorStatusLogAsync
        /// </summary>
        /// <param name="OSL"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task<long> _UpdateOperatorStatusLogAsync(OperatorStatusLog OSL)
        {
            long Id = 0;

            try
            {
                using (var context = new ERPContext())
                {
                    // Edit existing record
                    if (OSL.Id > 0)
                    {
                        // Get the record
                        var existingOSL = context.OperatorStatusLog.SingleOrDefault(c => c.Id == OSL.Id);

                        if (existingOSL != null)
                        {
                            //get array of fields in type
                            var fields = typeof(OperatorStatusLog)
                                .GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
                                .Concat(typeof(OperatorStatusLog).BaseType?.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static) 
                                        ?? new List<FieldInfo>().ToArray());
                            
                            //move all values from 
                            foreach(var field in fields)
                                field.SetValue(existingOSL, field.Name.ToLower() == "id" ? field.GetValue(existingOSL) : field.GetValue(OSL));

                        }
                        else
                        {
                            throw new Exception($"No OperatorStatusLog record for Id {existingOSL.Id} found to update!");
                        }
                    }
                    else
                    {
                        // Create new Data Record
                        context.OperatorStatusLog.Add(OSL);
                    }

                    await context.SaveChangesAsync();
                    Id = OSL.Id;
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
        /// UpdateOperatorStatusLogAsync
        /// </summary>
        /// <param name="machID"></param>
        /// <param name="user"></param>
        /// <param name="workOrder"></param>
        /// <returns></returns>
        public async Task<List<OperatorStatusLog>> UpdateOperatorStatusLogAsync(string machID, string user, string workOrder)
        {
            OperatorStatusLog NewEntry = new OperatorStatusLog();

            try
            {
                List<OperatorStatusLog> OSLList = (await GetOperatorStatusLogListAsync()).ToList();

                //update to status 1
                //USER LOGGED IN ON OTHER MACHINE
                if (OSLList.Any(x => x.User == user & x.Status == "Login" & x.MachineID != machID))
                {
                    //update old entry
                    var UpdatedOldEntry =
                        OSLList.First(x => x.User == user & x.Status == "Login" & x.MachineID != machID & x.LogoutDate == null);
                    UpdatedOldEntry.Status = "Forced Logout - Login on Other Machine";
                    //OSLList.First(x => x.User == user & x.Status == "Forced Logout - Login on Other Machine" & x.MachineID != machID & x.LogoutDate == null)
                    UpdatedOldEntry.LogoutDate = DateTime.Now;

                    //prepare new entry
                    NewEntry =
                        new OperatorStatusLog()
                        {
                            MachineID = machID,
                            User = user,
                            LoginDate = DateTime.Now,
                            LogoutDate = null,
                            WorkOrder = workOrder,
                            Status = "Login"
                        };

                    await _UpdateOperatorStatusLogAsync(NewEntry);

                    return new List<OperatorStatusLog>() { UpdatedOldEntry, NewEntry };
                }
                //update to status 2
                //OTHER USER LOGGED IN
                else if (OSLList.Any(x => x.User != user & x.Status == "Login" & x.MachineID == machID))
                {
                    //update old entry
                    var UpdatedOldEntry =
                        OSLList.First(x => x.User != user & x.Status == "Login" & x.MachineID == machID & x.LogoutDate == null);
                    UpdatedOldEntry.Status = $"Forced Logout - {user} Login";
                    //OSLList.First(x => x.User != user & x.Status == $"Forced Logout - {user} Login" & x.MachineID == machID & x.LogoutDate == null)
                    UpdatedOldEntry.LogoutDate = DateTime.Now;

                    //prepare new entry
                    NewEntry =
                        new OperatorStatusLog
                        {
                            MachineID = machID,
                            User = user,
                            LoginDate = DateTime.Now,
                            LogoutDate = null,
                            WorkOrder = workOrder,
                            Status = "Login"
                        };

                    await _UpdateOperatorStatusLogAsync(NewEntry);

                    //return list containing old updated entry and the new entry
                    return new List<OperatorStatusLog>() { UpdatedOldEntry, NewEntry };
                }
                //update to status 0
                //NORMAL LOGOUT
                else if (OSLList.Any(x => x.User == user & x.Status == "Login" & x.MachineID == machID))
                {
                    //update old entry
                    NewEntry =
                        OSLList.First(x => x.User == user & x.Status == "Login" & x.MachineID == machID & x.LogoutDate == null);
                    NewEntry.Status = "Logout";
                    //OSLList.First(x => x.User == user & x.Status == "Logout" & x.MachineID == machID & x.LogoutDate == null )
                    NewEntry.LogoutDate = DateTime.Now;

                    await _UpdateOperatorStatusLogAsync(NewEntry);

                    return new List<OperatorStatusLog>() { NewEntry };
                }
                //LOGIN
                else
                {

                    //prepare new entry
                    NewEntry =
                        new OperatorStatusLog
                        {
                            MachineID = machID,
                            User = user,
                            LoginDate = DateTime.Now,
                            LogoutDate = null,
                            WorkOrder = workOrder,
                            Status = "Login"
                        };

                    await _UpdateOperatorStatusLogAsync(NewEntry);
                }


            }
            catch (Exception ex)
            {
                return null;
            }
            return new List<OperatorStatusLog>() { NewEntry };
        }
    }
}
