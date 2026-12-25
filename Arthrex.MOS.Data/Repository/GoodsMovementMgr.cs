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
    public class GoodsMovementMgr
    {

        /// <summary>
        /// Get All Goods Movements from database
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<GoodsMovement>> GetGoodsMovementListAsync()
        {
            IEnumerable<GoodsMovement> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.GoodsMovements.ToList());
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;
        }
        


        /// <summary>
        /// GetGoodsMovementById
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<GoodsMovement> GetGoodsMovementByIdAsync(int id)
        {
            GoodsMovement result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    var q = await Task.FromResult( context.GoodsMovements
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
        /// GetGoodsMovementsByWorkOrderOpAsync
        /// </summary>
        /// <param name="workOrder"></param>
        /// <param name="operation"></param>
        /// <returns></returns>
        public async Task<IEnumerable<GoodsMovement>> GetGoodsMovementsByWorkOrderOpAsync(string workOrder, string operation)
        {
            IEnumerable<GoodsMovement> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.GoodsMovements
                           .Where(c => c.WorkOrder.Equals(workOrder) && c.Operation.Equals(operation)).ToList());
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;
        }

        /// <summary>
        /// GetGoodsMovementsByConfirmationIdAsync
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<GoodsMovement>> GetGoodsMovementsByConfirmationIdAsync(long confirmationId)
        {
            IEnumerable<GoodsMovement> result = null;

            try
            {
                using (var context = new ERPContext())
                {
                    result = await Task.FromResult(context.GoodsMovements
                           .Where(c => c.ConfirmationId.Equals(confirmationId)).ToList());
                }
            }
            catch (Exception)
            {
                return null;
            }

            return result;
        }


        /// <summary>
        /// pass a number to delete by ID, or a formatted string (more than numbers) to delete by DateTime
        /// String will be parsed to DateTime, so no specific format required
        /// (If current formatted string isn't working, use "yyyy-MM-dd hh:mm:ss.fff")
        /// </summary>
        /// <param "></param>
        public async Task DeleteGoodsMovement(string DateTimeOrID)
        {
            if (DateTimeOrID.All(char.IsDigit))
            {

                long id = long.Parse(DateTimeOrID);

                try
                {
                    using (var context = new ERPContext())
                    {
                        var record = await Task.FromResult(context.GoodsMovements.FirstOrDefault(c => c.Id.Equals(id)));

                        if (record != null)
                        {
                            context.GoodsMovements.Remove(record);
                            await context.SaveChangesAsync();
                        }
                        else
                            throw new Exception($"No Goods Movement record found for Id = {id}");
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
                        var record = await Task.FromResult(context.GoodsMovements.FirstOrDefault(c => c.PostingDate.Equals(DateTime.Parse(DateTimeOrID))));

                        if (record != null)
                        {
                            context.GoodsMovements.Remove(record);
                            await context.SaveChangesAsync();
                        }
                        else
                            throw new Exception($"No Goods Movement record found for Posting Date = {DateTimeOrID}");
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }



        /// <summary>
        /// SaveGoodsMovement
        /// </summary>
        /// <param name="timeTicket"></param>
        public void SaveGoodsMovement(GoodsMovement goodsMovement)
        {
            try
            {
                using (var context = new ERPContext())
                {
                    // Edit existing record
                    if (goodsMovement.Id > 0)
                    {
                        // Get the record
                        var goodsMovementUpdate = context.GoodsMovements.SingleOrDefault(c => c.Id == goodsMovement.Id);

                        if (goodsMovementUpdate != null)
                        {
                            goodsMovementUpdate.PlantCode = goodsMovement.PlantCode;
                            goodsMovementUpdate.PostingDate = goodsMovement.PostingDate;
                            goodsMovementUpdate.WorkOrder = goodsMovement.WorkOrder;
                            goodsMovementUpdate.Operation = goodsMovement.Operation;
                            goodsMovementUpdate.MvmtType = goodsMovement.MvmtType;
                            goodsMovementUpdate.Component = goodsMovement.Component;
                            goodsMovementUpdate.BatchNo = goodsMovement.BatchNo;
                            goodsMovementUpdate.EntryQuantity = goodsMovement.EntryQuantity;
                            goodsMovementUpdate.UOM = goodsMovement.UOM;
                            goodsMovementUpdate.StorageLocation = goodsMovement.StorageLocation;
                            goodsMovementUpdate.MaterialDoc = goodsMovement.MaterialDoc;
                            goodsMovementUpdate.ReservationNo = goodsMovement.ReservationNo;
                            goodsMovementUpdate.ReservationPos = goodsMovement.ReservationPos;
                            goodsMovementUpdate.BAPI_Error_Message = goodsMovement.BAPI_Error_Message;
                            goodsMovementUpdate.ConfirmationId = goodsMovement.ConfirmationId;
                            goodsMovementUpdate.StorageType = goodsMovement.StorageType;
                            goodsMovementUpdate.StorageBin = goodsMovement.StorageBin;
                        }
                        else
                        {
                            throw new Exception($"No goods movement record for {goodsMovement.WorkOrder} found to update!");
                        }
                    }
                    else
                    {
                        // Get Current date time
                        goodsMovement.PostingDate = DateTime.Now;

                        // Create new Tote Data Record
                        context.GoodsMovements.Add(goodsMovement);
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}