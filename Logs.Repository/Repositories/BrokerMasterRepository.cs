using Logs.Entities.DbModel;
using Logs.Repository.Interfaces;
using Logs.Entities.DBModels;
using Microsoft.EntityFrameworkCore;

namespace Logs.Repository.Repositories
{
    public class BrokerMasterRepository : IBrokerMasterRepository
    {
        private readonly LogsDbContext _context;

        public BrokerMasterRepository(LogsDbContext context)
        {
            _context = context;
        }

        public async Task<DataResponse> GetAllBrokerMasters()
        {
            var response = new DataResponse();
            
            try
            {
                var brokerMasters = await _context.BrokerMasters.ToListAsync();
                
                response.DataValue = brokerMasters;
                response.Status.IsSuccess = true;
                response.Status.Message = "Broker masters retrieved successfully from database.";
                response.Status.TotalRecordCount = brokerMasters.Count;
                response.Status.OperationName = "GetAllBrokerMasters";
                response.Status.ErrorCode = ErrorTypes.NoError.ToString();
            }
            catch (Exception ex)
            {
                response.Status.IsSuccess = false;
                response.Status.Message = "Error retrieving broker masters from database.";
                response.Status.ErrorCode = ErrorTypes.DBError.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "GetAllBrokerMasters";
                response.Errors.Add($"Database Error: {ex.Message}");
                
                // Log the exception if you have a logging framework
                // _logger.LogError(ex, "Error retrieving broker masters from database");
            }

            return response;
        }
    }
}