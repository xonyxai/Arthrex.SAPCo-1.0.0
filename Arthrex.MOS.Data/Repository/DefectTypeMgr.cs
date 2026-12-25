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
    public class DefectTypeMgr
    {
        /// <summary>
        /// GetDefectTypeById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<DefectType> GetDefectTypeById(long id)
        {
            DefectType result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    var q = await Task.FromResult(context.DefectTypes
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
        /// GetDefectTypeByGroup
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<DefectType> GetDefectTypeByGroup(string group)
        {
            DefectType result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.DefectTypes
                        .SingleOrDefault(c => c.Group == group));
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
        public async Task<List<string>> GetDefectTypeDropdownListAsync()
        {
            List<string> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.DefectTypes
                        .Select(c => c.Group)
                        .ToList());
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
