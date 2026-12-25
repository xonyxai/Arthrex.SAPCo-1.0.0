using Arthrex.MOS.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arthrex.MOS.Data.Repository
{
    public class SetupTypeMgr
    {
        /// <summary>
        /// GetSetupTypeById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public SetupType GetSetupTypeById(int id)
        {
            SetupType result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    var q = context.SetupTypes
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
        /// GetSetupTypeDropdownListAsync
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<SetupType>> GetSetupTypeDropdownListAsync()
        {
            IEnumerable<SetupType> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.SetupTypes.ToList());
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
