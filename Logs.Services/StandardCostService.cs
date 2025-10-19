using Logs.Repository.Interfaces;
using Logs.Entities.DbModel;
using Logs.Entities.DBModels;

namespace Logs.Services
{
    public class StandardCostService
    {
        private readonly IStandardCostMasterRepository _masterRepository;
        private readonly IStandardCostDetailRepository _detailRepository;

        public StandardCostService(
            IStandardCostMasterRepository masterRepository,
            IStandardCostDetailRepository detailRepository)
        {
            _masterRepository = masterRepository;
            _detailRepository = detailRepository;
        }

        public async Task<DataResponse> FetchAllStandardCosts()
        {
            var response = new DataResponse();
            
            try
            {
                var repositoryResponse = await _masterRepository.GetAllStandardCostMasters();
                
                if (repositoryResponse.Status.IsSuccess)
                {
                    response.DataValue = repositoryResponse.DataValue;
                    response.Status.IsSuccess = true;
                    response.Status.Message = "Standard costs fetched successfully.";
                    response.Status.TotalRecordCount = repositoryResponse.Status.TotalRecordCount;
                    response.Status.OperationName = "FetchAllStandardCosts";
                    response.Status.ErrorCode = ErrorTypes.NoError.ToString();
                }
                else
                {
                    response.Status.IsSuccess = false;
                    response.Status.Message = "Failed to fetch standard costs.";
                    response.Status.ErrorCode = repositoryResponse.Status.ErrorCode;
                    response.Status.ErrorTechnicalDetails = repositoryResponse.Status.ErrorTechnicalDetails;
                    response.Status.OperationName = "FetchAllStandardCosts";
                    response.Errors = repositoryResponse.Errors;
                }
            }
            catch (Exception ex)
            {
                response.Status.IsSuccess = false;
                response.Status.Message = "Error in StandardCostService while fetching costs.";
                response.Status.ErrorCode = ErrorTypes.Exception.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "FetchAllStandardCosts";
                response.Errors.Add($"Service Error: {ex.Message}");
            }

            return response;
        }

        public async Task<DataResponse> FetchStandardCostById(int id)
        {
            var response = new DataResponse();
            
            try
            {
                var repositoryResponse = await _detailRepository.GetDetailsByMasterId(id);
                
                if (repositoryResponse.Status.IsSuccess)
                {
                    response.DataValue = repositoryResponse.DataValue;
                    response.Status.IsSuccess = true;
                    response.Status.Message = "Standard cost details fetched successfully.";
                    response.Status.TotalRecordCount = repositoryResponse.Status.TotalRecordCount;
                    response.Status.OperationName = "FetchStandardCostById";
                    response.Status.ErrorCode = ErrorTypes.NoError.ToString();
                }
                else
                {
                    response.Status.IsSuccess = false;
                    response.Status.Message = "Failed to fetch standard cost details.";
                    response.Status.ErrorCode = repositoryResponse.Status.ErrorCode;
                    response.Status.ErrorTechnicalDetails = repositoryResponse.Status.ErrorTechnicalDetails;
                    response.Status.OperationName = "FetchStandardCostById";
                    response.Errors = repositoryResponse.Errors;
                }
            }
            catch (Exception ex)
            {
                response.Status.IsSuccess = false;
                response.Status.Message = "Error in StandardCostService while fetching cost details.";
                response.Status.ErrorCode = ErrorTypes.Exception.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "FetchStandardCostById";
                response.Errors.Add($"Service Error: {ex.Message}");
            }

            return response;
        }

        public async Task<DataResponse> SaveOrUpdateStandardCost(StandardCostMaster master, List<StandardCostDetail> details)
        {
            var response = new DataResponse();
            
            try
            {
                var repositoryResponse = await _masterRepository.SaveOrUpdateStandardCostMaster(master, details);
                
                if (repositoryResponse.Status.IsSuccess)
                {
                    response.DataValue = repositoryResponse.DataValue;
                    response.Status.IsSuccess = true;
                    response.Status.Message = repositoryResponse.Status.Message;
                    response.Status.OperationName = "SaveOrUpdateStandardCost";
                    response.Status.ErrorCode = ErrorTypes.NoError.ToString();
                    response.Status.InsertedCount = repositoryResponse.Status.InsertedCount;
                    response.Status.UpdatedCount = repositoryResponse.Status.UpdatedCount;
                }
                else
                {
                    response.Status.IsSuccess = false;
                    response.Status.Message = repositoryResponse.Status.Message;
                    response.Status.ErrorCode = repositoryResponse.Status.ErrorCode;
                    response.Status.ErrorTechnicalDetails = repositoryResponse.Status.ErrorTechnicalDetails;
                    response.Status.OperationName = "SaveOrUpdateStandardCost";
                    response.Errors = repositoryResponse.Errors;
                }
            }
            catch (Exception ex)
            {
                response.Status.IsSuccess = false;
                response.Status.Message = "Error in StandardCostService while saving cost.";
                response.Status.ErrorCode = ErrorTypes.Exception.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "SaveOrUpdateStandardCost";
                response.Errors.Add($"Service Error: {ex.Message}");
            }

            return response;
        }

        public async Task<DataResponse> DeleteChildStandardCost(int detailId)
        {
            var response = new DataResponse();
            
            try
            {
                var repositoryResponse = await _detailRepository.DeleteDetail(detailId);
                
                if (repositoryResponse.Status.IsSuccess)
                {
                    response.Status.IsSuccess = true;
                    response.Status.Message = repositoryResponse.Status.Message;
                    response.Status.OperationName = "DeleteChildStandardCost";
                    response.Status.ErrorCode = ErrorTypes.NoError.ToString();
                }
                else
                {
                    response.Status.IsSuccess = false;
                    response.Status.Message = repositoryResponse.Status.Message;
                    response.Status.ErrorCode = repositoryResponse.Status.ErrorCode;
                    response.Status.ErrorTechnicalDetails = repositoryResponse.Status.ErrorTechnicalDetails;
                    response.Status.OperationName = "DeleteChildStandardCost";
                    response.Errors = repositoryResponse.Errors;
                }
            }
            catch (Exception ex)
            {
                response.Status.IsSuccess = false;
                response.Status.Message = "Error in StandardCostService while deleting cost detail.";
                response.Status.ErrorCode = ErrorTypes.Exception.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "DeleteChildStandardCost";
                response.Errors.Add($"Service Error: {ex.Message}");
            }

            return response;
        }

        public async Task<DataResponse> DeleteMasterStandardCost(int masterId)
        {
            var response = new DataResponse();
            
            try
            {
                var repositoryResponse = await _masterRepository.DeleteStandardCostMaster(masterId);
                
                if (repositoryResponse.Status.IsSuccess)
                {
                    response.Status.IsSuccess = true;
                    response.Status.Message = repositoryResponse.Status.Message;
                    response.Status.OperationName = "DeleteMasterStandardCost";
                    response.Status.ErrorCode = ErrorTypes.NoError.ToString();
                }
                else
                {
                    response.Status.IsSuccess = false;
                    response.Status.Message = repositoryResponse.Status.Message;
                    response.Status.ErrorCode = repositoryResponse.Status.ErrorCode;
                    response.Status.ErrorTechnicalDetails = repositoryResponse.Status.ErrorTechnicalDetails;
                    response.Status.OperationName = "DeleteMasterStandardCost";
                    response.Errors = repositoryResponse.Errors;
                }
            }
            catch (Exception ex)
            {
                response.Status.IsSuccess = false;
                response.Status.Message = "Error in StandardCostService while deleting cost master.";
                response.Status.ErrorCode = ErrorTypes.Exception.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "DeleteMasterStandardCost";
                response.Errors.Add($"Service Error: {ex.Message}");
            }

            return response;
        }
    }
}
