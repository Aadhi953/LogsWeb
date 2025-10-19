using Logs.Entities.DbModel;
using Logs.Repository.Interfaces;
using Logs.Entities.DBModels;
using Microsoft.EntityFrameworkCore;

namespace Logs.Repository.Repositories
{
    public class OverHeadExpenseMasterRepository : IOverHeadExpenseMasterRepository
    {
        private readonly LogsDbContext _context;

        public OverHeadExpenseMasterRepository(LogsDbContext context)
        {
            _context = context;
        }

        public async Task<DataResponse> GetAllOverHeadExpenseMasters()
        {
            var response = new DataResponse();
            
            try
            {
                var masters = await _context.OverheadExpenseMasters
                    .Include(m => m.OverheadExpenseCosts)
                    .ToListAsync();
                
                response.DataValue = masters;
                response.Status.IsSuccess = true;
                response.Status.Message = "Overhead expense masters retrieved successfully from database.";
                response.Status.TotalRecordCount = masters.Count;
                response.Status.OperationName = "GetAllOverHeadExpenseMasters";
                response.Status.ErrorCode = ErrorTypes.NoError.ToString();
            }
            catch (Exception ex)
            {
                response.Status.IsSuccess = false;
                response.Status.Message = "Error retrieving overhead expense masters from database.";
                response.Status.ErrorCode = ErrorTypes.DBError.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "GetAllOverHeadExpenseMasters";
                response.Errors.Add($"Database Error: {ex.Message}");
            }

            return response;
        }

        public async Task<DataResponse> GetOverHeadExpenseMasterById(int id)
        {
            var response = new DataResponse();
            
            try
            {
                var master = await _context.OverheadExpenseMasters
                    .Include(m => m.OverheadExpenseCosts)
                    .FirstOrDefaultAsync(m => m.OverheadExpenseMasterId == id);
                
                if (master == null)
                {
                    response.Status.IsSuccess = false;
                    response.Status.Message = "Overhead expense master not found.";
                    response.Status.ErrorCode = ErrorTypes.NotFound.ToString();
                    response.Status.OperationName = "GetOverHeadExpenseMasterById";
                    return response;
                }

                response.DataValue = master;
                response.Status.IsSuccess = true;
                response.Status.Message = "Overhead expense master retrieved successfully.";
                response.Status.TotalRecordCount = 1;
                response.Status.OperationName = "GetOverHeadExpenseMasterById";
                response.Status.ErrorCode = ErrorTypes.NoError.ToString();
            }
            catch (Exception ex)
            {
                response.Status.IsSuccess = false;
                response.Status.Message = "Error retrieving overhead expense master from database.";
                response.Status.ErrorCode = ErrorTypes.DBError.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "GetOverHeadExpenseMasterById";
                response.Errors.Add($"Database Error: {ex.Message}");
            }

            return response;
        }

        public async Task<DataResponse> SaveOrUpdateOverHeadExpenseMaster(OverheadExpenseMaster master, List<OverheadExpenseCost> costs)
        {
            var response = new DataResponse();
            
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                bool isInsert = master.OverheadExpenseMasterId == 0;

                if (isInsert)
                {
                    // Insert Master
                    master.EntryDate = DateTime.Now;
                    _context.OverheadExpenseMasters.Add(master);
                    await _context.SaveChangesAsync();
                    
                    response.Status.InsertedCount = 1;
                }
                else
                {
                    // Update Master
                    var existingMaster = await _context.OverheadExpenseMasters
                        .Include(m => m.OverheadExpenseCosts)
                        .FirstOrDefaultAsync(m => m.OverheadExpenseMasterId == master.OverheadExpenseMasterId);

                    if (existingMaster == null)
                    {
                        response.Status.IsSuccess = false;
                        response.Status.Message = "Overhead expense master not found for update.";
                        response.Status.ErrorCode = ErrorTypes.NotFound.ToString();
                        response.Status.OperationName = "SaveOrUpdateOverHeadExpenseMaster";
                        return response;
                    }

                    existingMaster.DockNo = master.DockNo;
                    existingMaster.DockDate = master.DockDate;
                    existingMaster.ToDate = master.ToDate;
                    existingMaster.Branch = master.Branch;
                    existingMaster.FromDate = master.FromDate;
                    existingMaster.ModiUser = master.ModiUser;
                    existingMaster.ModiDate = DateTime.Now;

                    // Remove existing costs
                    _context.OverheadExpenseCosts.RemoveRange(existingMaster.OverheadExpenseCosts);
                    
                    response.Status.UpdatedCount = 1;
                }

                // Insert/Update costs
                foreach (var cost in costs)
                {
                    cost.OverheadExpenseMasterId = master.OverheadExpenseMasterId;
                    _context.OverheadExpenseCosts.Add(cost);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                response.DataValue = master.OverheadExpenseMasterId;
                response.Status.IsSuccess = true;
                response.Status.Message = isInsert 
                    ? "Overhead expense master created successfully." 
                    : "Overhead expense master updated successfully.";
                response.Status.OperationName = "SaveOrUpdateOverHeadExpenseMaster";
                response.Status.ErrorCode = ErrorTypes.NoError.ToString();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                
                response.Status.IsSuccess = false;
                response.Status.Message = "Error saving overhead expense master to database.";
                response.Status.ErrorCode = ErrorTypes.DBError.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "SaveOrUpdateOverHeadExpenseMaster";
                response.Errors.Add($"Database Error: {ex.Message}");
            }

            return response;
        }

        public async Task<DataResponse> DeleteOverHeadExpenseMaster(int id)
        {
            var response = new DataResponse();
            
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                var master = await _context.OverheadExpenseMasters
                    .Include(m => m.OverheadExpenseCosts)
                    .FirstOrDefaultAsync(m => m.OverheadExpenseMasterId == id);

                if (master == null)
                {
                    response.Status.IsSuccess = false;
                    response.Status.Message = "Overhead expense master not found for deletion.";
                    response.Status.ErrorCode = ErrorTypes.NotFound.ToString();
                    response.Status.OperationName = "DeleteOverHeadExpenseMaster";
                    return response;
                }

                // Delete all child records first
                _context.OverheadExpenseCosts.RemoveRange(master.OverheadExpenseCosts);
                
                // Delete master record
                _context.OverheadExpenseMasters.Remove(master);
                
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                response.Status.IsSuccess = true;
                response.Status.Message = "Overhead expense master and related costs deleted successfully.";
                response.Status.OperationName = "DeleteOverHeadExpenseMaster";
                response.Status.ErrorCode = ErrorTypes.NoError.ToString();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                
                response.Status.IsSuccess = false;
                response.Status.Message = "Error deleting overhead expense master from database.";
                response.Status.ErrorCode = ErrorTypes.DBError.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "DeleteOverHeadExpenseMaster";
                response.Errors.Add($"Database Error: {ex.Message}");
            }

            return response;
        }
    }
}
