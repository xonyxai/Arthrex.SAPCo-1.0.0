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
    public class DepartmentMgr
    {
        /// <summary>
        /// GeDepartmentById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Department GetDepartmentById(int id)
        {
            Department result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    var q = context.Departments
                        .SingleOrDefault(c => c.Id.Equals(id));

                    result = q;
                }
            }
            catch (Exception ex)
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
        public long GetDepartmentIdByName(string name)
        {
            Department result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    var q = context.Departments
                        .SingleOrDefault(c => c.Name.Equals(name));

                    result = q;
                }
            }
            catch (Exception)
            {
                return -1;
            }

            return result.Id;
        }

        /// <summary>
        /// GetDepartmentIdByName
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        //public async Task<long> GetDepartmentIdByName(string name)
        //{
        //    long result = 0;

        //    try
        //    {
        //        using (var context = new ERPContext())
        //        {
        //            var q = context.Departments
        //                .SingleOrDefault(c => c.Name.Equals(name)).Id;

        //            result = q;
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        return -1;
        //    }

        //    return result;
        //}

        /// <summary>
        /// GetDepartmentsDropdownListAsync
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<Department>> GetDepartmentDropdownListAsync(string plantCode)
        {
            IEnumerable<Department> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.Departments.Where(c => c.Plant.Code.Equals(plantCode)).ToList());
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;
        }

        /// <summary>
        /// GetDepartmentList
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<Department>> GetDepartmentList()
        {
            IEnumerable<Department> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.Departments.ToList());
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
