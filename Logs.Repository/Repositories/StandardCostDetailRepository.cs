using Logs.Entities.DbModel;
using Logs.Repository.Interfaces;
using Logs.Entities.DBModels;
using Microsoft.EntityFrameworkCore;

namespace Logs.Repository.Repositories
{
    public class StandardCostDetailRepository : IStandardCostDetailRepository
    {
        private readonly LogsDbContext _context;

        public StandardCostDetailRepository(LogsDbContext context)
        {
            _context = context;
        }

        public async Task<DataResponse> GetDetailsByMasterId(int masterId)
        {
            var response = new DataResponse();
            
            try
            {
                var details = await _context.StandardCostDetails
                    .Where(d => d.ScmId == masterId)
                    .ToListAsync();
                
                response.DataValue = details;
                response.Status.IsSuccess = true;
                response.Status.Message = "Standard cost details retrieved successfully from database.";
                response.Status.TotalRecordCount = details.Count;
                response.Status.OperationName = "GetDetailsByMasterId";
                response.Status.ErrorCode = ErrorTypes.NoError.ToString();
            }
            catch (Exception ex)
            {
                response.Status.IsSuccess = false;
                response.Status.Message = "Error retrieving standard cost details from database.";
                response.Status.ErrorCode = ErrorTypes.DBError.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "GetDetailsByMasterId";
                response.Errors.Add($"Database Error: {ex.Message}");
            }

            return response;
        }

        public async Task<DataResponse> DeleteDetail(int detailId)
        {
            var response = new DataResponse();
            
            try
            {
                var detail = await _context.StandardCostDetails
                    .FirstOrDefaultAsync(d => d.ScdDetailId == detailId);

                if (detail == null)
                {
                    response.Status.IsSuccess = false;
                    response.Status.Message = "Standard cost detail not found for deletion.";
                    response.Status.ErrorCode = ErrorTypes.NotFound.ToString();
                    response.Status.OperationName = "DeleteDetail";
                    return response;
                }

                _context.StandardCostDetails.Remove(detail);
                await _context.SaveChangesAsync();

                response.Status.IsSuccess = true;
                response.Status.Message = "Standard cost detail deleted successfully.";
                response.Status.OperationName = "DeleteDetail";
                response.Status.ErrorCode = ErrorTypes.NoError.ToString();
            }
            catch (Exception ex)
            {
                response.Status.IsSuccess = false;
                response.Status.Message = "Error deleting standard cost detail from database.";
                response.Status.ErrorCode = ErrorTypes.DBError.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "DeleteDetail";
                response.Errors.Add($"Database Error: {ex.Message}");
            }

            return response;
        }
    }
}
