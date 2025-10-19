using Logs.Repository.Interfaces;
using Logs.Entities.DbModel;
using Logs.Entities.DBModels;

namespace Logs.Services
{
    public class BrokerMasterService
    {
        private readonly IBrokerMasterRepository _repository;

        public BrokerMasterService(IBrokerMasterRepository repository)
        {
            _repository = repository;
        }

        public async Task<DataResponse> FetchBrokerMasterDetails()
        {
            var response = new DataResponse();
            
            try
            {
                var repositoryResponse = await _repository.GetAllBrokerMasters();
                
                if (repositoryResponse.Status.IsSuccess)
                {
                    response.DataValue = repositoryResponse.DataValue;
                    response.Status.IsSuccess = true;
                    response.Status.Message = "Broker master details fetched successfully.";
                    response.Status.TotalRecordCount = repositoryResponse.Status.TotalRecordCount;
                    response.Status.OperationName = "FetchBrokerMasterDetails";
                    response.Status.ErrorCode = ErrorTypes.NoError.ToString();
                }
                else
                {
                    response.Status.IsSuccess = false;
                    response.Status.Message = "Failed to fetch broker master details.";
                    response.Status.ErrorCode = repositoryResponse.Status.ErrorCode;
                    response.Status.ErrorTechnicalDetails = repositoryResponse.Status.ErrorTechnicalDetails;
                    response.Status.OperationName = "FetchBrokerMasterDetails";
                    response.Errors = repositoryResponse.Errors;
                }
            }
            catch (Exception ex)
            {
                response.Status.IsSuccess = false;
                response.Status.Message = "Error in BrokerMasterService while fetching broker details.";
                response.Status.ErrorCode = ErrorTypes.Exception.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "FetchBrokerMasterDetails";
                response.Errors.Add($"Service Error: {ex.Message}");
                
                // Log the exception if you have a logging framework
                // _logger.LogError(ex, "Error in BrokerMasterService while fetching broker details");
            }

            return response;
        }
    }
}