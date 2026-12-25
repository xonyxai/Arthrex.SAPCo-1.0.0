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
    public class DefectMgr
    {
        /// <summary>
        /// GetDefectById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Defect> GetDefectById(long id)
        {
            Defect result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    var q = await Task.FromResult(context.Defects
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

        ///// <summary>
        ///// GetDefectByCode
        ///// </summary>
        ///// <param name="code"></param>
        ///// <returns></returns>
        //public async Task<Defect> GetDefectByCode(string code, DefectType defectType)
        //{
        //    Defect result = null;

        //    try
        //    {
        //        using (var context = new ERPContext())
        //        {
        //            var q = await Task.FromResult(context.Defects
        //                .SingleOrDefault(c => c.Id.Equals(code)));

        //            result = q;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }

        //    return result;
        //}

        /// <summary>
        /// GetDefectListByDefectTypeAsync
        /// </summary>
        /// <param name="defectType"></param>
        /// <returns></returns>
        public async Task<IEnumerable<Defect>> GetDefectsDropdownAsync()
        {
            List<Defect> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.Defects.ToList());
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;
        }

        /// <summary>
        /// GetDefectListByDefectGroupAsync
        /// </summary>
        /// <param name="defectGroup"></param>
        /// <returns></returns>
        public async Task<List<Defect>> GetDefectListByDefectGroupAsync(string defectGroup)
        {
            List<Defect> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(
                                   context.Defects
                                  .Include("DefectType")
                                  .Where(c => c.DefectType.Group.Equals(defectGroup)).ToList());
                }
            }
            catch (Exception)
            {

                throw;
            }

            return result;
        }

        /// <summary>
        /// GetDefectListByDefectTypeAsync
        /// </summary>
        /// <param name="defectType"></param>
        /// <returns></returns>
        public async Task<List<Defect>> GetDefectListByDefectTypeAsync(long defectTypeId)
        {
            List<Defect> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.Defects
                        .Where(c => c.DefectTypeId.Equals(defectTypeId)).ToList());
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;
        }

        /// <summary>
        /// GetDefectsAsync
        /// </summary>
        /// <param name="defectType"></param>
        /// <returns></returns>
        public async Task<List<Defect>> GetDefectsAsync()
        {
            List<Defect> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.Defects
                        .Include("DefectType")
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
