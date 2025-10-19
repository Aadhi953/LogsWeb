using Logs.Entities.DbModel;
using Logs.Repository.Interfaces;
using Logs.Entities.DBModels;
using Microsoft.EntityFrameworkCore;

namespace Logs.Repository.Repositories
{
    public class StandardCostMasterRepository : IStandardCostMasterRepository
    {
        private readonly LogsDbContext _context;

        public StandardCostMasterRepository(LogsDbContext context)
        {
            _context = context;
        }

        public async Task<DataResponse> GetAllStandardCostMasters()
        {
            var response = new DataResponse();
            
            try
            {
                var masters = await _context.StandardCostMasters
                    .Include(m => m.StandardCostDetails)
                    .ToListAsync();
                
                response.DataValue = masters;
                response.Status.IsSuccess = true;
                response.Status.Message = "Standard cost masters retrieved successfully from database.";
                response.Status.TotalRecordCount = masters.Count;
                response.Status.OperationName = "GetAllStandardCostMasters";
                response.Status.ErrorCode = ErrorTypes.NoError.ToString();
            }
            catch (Exception ex)
            {
                response.Status.IsSuccess = false;
                response.Status.Message = "Error retrieving standard cost masters from database.";
                response.Status.ErrorCode = ErrorTypes.DBError.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "GetAllStandardCostMasters";
                response.Errors.Add($"Database Error: {ex.Message}");
            }

            return response;
        }

        public async Task<DataResponse> GetStandardCostMasterById(int id)
        {
            var response = new DataResponse();
            
            try
            {
                var master = await _context.StandardCostMasters
                    .Include(m => m.StandardCostDetails)
                    .FirstOrDefaultAsync(m => m.ScmId == id);
                
                if (master == null)
                {
                    response.Status.IsSuccess = false;
                    response.Status.Message = "Standard cost master not found.";
                    response.Status.ErrorCode = ErrorTypes.NotFound.ToString();
                    response.Status.OperationName = "GetStandardCostMasterById";
                    return response;
                }

                response.DataValue = master;
                response.Status.IsSuccess = true;
                response.Status.Message = "Standard cost master retrieved successfully.";
                response.Status.TotalRecordCount = 1;
                response.Status.OperationName = "GetStandardCostMasterById";
                response.Status.ErrorCode = ErrorTypes.NoError.ToString();
            }
            catch (Exception ex)
            {
                response.Status.IsSuccess = false;
                response.Status.Message = "Error retrieving standard cost master from database.";
                response.Status.ErrorCode = ErrorTypes.DBError.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "GetStandardCostMasterById";
                response.Errors.Add($"Database Error: {ex.Message}");
            }

            return response;
        }

        public async Task<DataResponse> SaveOrUpdateStandardCostMaster(StandardCostMaster master, List<StandardCostDetail> details)
        {
            var response = new DataResponse();
            
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                bool isInsert = master.ScmId == 0;

                if (isInsert)
                {
                    // Insert Master
                    master.EntryDate = DateTime.Now;
                    _context.StandardCostMasters.Add(master);
                    await _context.SaveChangesAsync();
                    
                    response.Status.InsertedCount = 1;
                }
                else
                {
                    // Update Master
                    var existingMaster = await _context.StandardCostMasters
                        .Include(m => m.StandardCostDetails)
                        .FirstOrDefaultAsync(m => m.ScmId == master.ScmId);

                    if (existingMaster == null)
                    {
                        response.Status.IsSuccess = false;
                        response.Status.Message = "Standard cost master not found for update.";
                        response.Status.ErrorCode = ErrorTypes.NotFound.ToString();
                        response.Status.OperationName = "SaveOrUpdateStandardCostMaster";
                        return response;
                    }

                    existingMaster.ScmDocNo = master.ScmDocNo;
                    existingMaster.ScmDocDate = master.ScmDocDate;
                    existingMaster.ScmFromDate = master.ScmFromDate;
                    existingMaster.ScmToDate = master.ScmToDate;
                    existingMaster.ModiUser = master.ModiUser;
                    existingMaster.ModiDate = DateTime.Now;

                    // Remove existing details
                    _context.StandardCostDetails.RemoveRange(existingMaster.StandardCostDetails);
                    
                    response.Status.UpdatedCount = 1;
                }

                // Insert/Update details
                foreach (var detail in details)
                {
                    detail.ScmId = master.ScmId;
                    _context.StandardCostDetails.Add(detail);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                response.DataValue = master.ScmId;
                response.Status.IsSuccess = true;
                response.Status.Message = isInsert 
                    ? "Standard cost master created successfully." 
                    : "Standard cost master updated successfully.";
                response.Status.OperationName = "SaveOrUpdateStandardCostMaster";
                response.Status.ErrorCode = ErrorTypes.NoError.ToString();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                
                response.Status.IsSuccess = false;
                response.Status.Message = "Error saving standard cost master to database.";
                response.Status.ErrorCode = ErrorTypes.DBError.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "SaveOrUpdateStandardCostMaster";
                response.Errors.Add($"Database Error: {ex.Message}");
            }

            return response;
        }

        public async Task<DataResponse> DeleteStandardCostMaster(int id)
        {
            var response = new DataResponse();
            
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                var master = await _context.StandardCostMasters
                    .Include(m => m.StandardCostDetails)
                    .FirstOrDefaultAsync(m => m.ScmId == id);

                if (master == null)
                {
                    response.Status.IsSuccess = false;
                    response.Status.Message = "Standard cost master not found for deletion.";
                    response.Status.ErrorCode = ErrorTypes.NotFound.ToString();
                    response.Status.OperationName = "DeleteStandardCostMaster";
                    return response;
                }

                // Delete all child records first
                _context.StandardCostDetails.RemoveRange(master.StandardCostDetails);
                
                // Delete master record
                _context.StandardCostMasters.Remove(master);
                
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                response.Status.IsSuccess = true;
                response.Status.Message = "Standard cost master and related details deleted successfully.";
                response.Status.OperationName = "DeleteStandardCostMaster";
                response.Status.ErrorCode = ErrorTypes.NoError.ToString();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                
                response.Status.IsSuccess = false;
                response.Status.Message = "Error deleting standard cost master from database.";
                response.Status.ErrorCode = ErrorTypes.DBError.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "DeleteStandardCostMaster";
                response.Errors.Add($"Database Error: {ex.Message}");
            }

            return response;
        }
    }
}
