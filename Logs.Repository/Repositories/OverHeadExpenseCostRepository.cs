using Logs.Entities.DbModel;
using Logs.Repository.Interfaces;
using Logs.Entities.DBModels;
using Microsoft.EntityFrameworkCore;

namespace Logs.Repository.Repositories
{
    public class OverHeadExpenseCostRepository : IOverHeadExpenseCostRepository
    {
        private readonly LogsDbContext _context;

        public OverHeadExpenseCostRepository(LogsDbContext context)
        {
            _context = context;
        }

        public async Task<DataResponse> GetCostsByMasterId(int masterId)
        {
            var response = new DataResponse();
            
            try
            {
                var costs = await _context.OverheadExpenseCosts
                    .Where(c => c.OverheadExpenseMasterId == masterId)
                    .ToListAsync();
                
                response.DataValue = costs;
                response.Status.IsSuccess = true;
                response.Status.Message = "Overhead expense costs retrieved successfully from database.";
                response.Status.TotalRecordCount = costs.Count;
                response.Status.OperationName = "GetCostsByMasterId";
                response.Status.ErrorCode = ErrorTypes.NoError.ToString();
            }
            catch (Exception ex)
            {
                response.Status.IsSuccess = false;
                response.Status.Message = "Error retrieving overhead expense costs from database.";
                response.Status.ErrorCode = ErrorTypes.DBError.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "GetCostsByMasterId";
                response.Errors.Add($"Database Error: {ex.Message}");
            }

            return response;
        }

        public async Task<DataResponse> DeleteCost(int costId)
        {
            var response = new DataResponse();
            
            try
            {
                var cost = await _context.OverheadExpenseCosts
                    .FirstOrDefaultAsync(c => c.OverheadExpenseCostsId == costId);

                if (cost == null)
                {
                    response.Status.IsSuccess = false;
                    response.Status.Message = "Overhead expense cost not found for deletion.";
                    response.Status.ErrorCode = ErrorTypes.NotFound.ToString();
                    response.Status.OperationName = "DeleteCost";
                    return response;
                }

                _context.OverheadExpenseCosts.Remove(cost);
                await _context.SaveChangesAsync();

                response.Status.IsSuccess = true;
                response.Status.Message = "Overhead expense cost deleted successfully.";
                response.Status.OperationName = "DeleteCost";
                response.Status.ErrorCode = ErrorTypes.NoError.ToString();
            }
            catch (Exception ex)
            {
                response.Status.IsSuccess = false;
                response.Status.Message = "Error deleting overhead expense cost from database.";
                response.Status.ErrorCode = ErrorTypes.DBError.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "DeleteCost";
                response.Errors.Add($"Database Error: {ex.Message}");
            }

            return response;
        }
    }
}
