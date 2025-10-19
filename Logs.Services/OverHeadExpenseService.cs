using Logs.Repository.Interfaces;
using Logs.Entities.DbModel;
using Logs.Entities.DBModels;

namespace Logs.Services
{
    public class OverHeadExpenseService
    {
        private readonly IOverHeadExpenseMasterRepository _masterRepository;
        private readonly IOverHeadExpenseCostRepository _costRepository;

        public OverHeadExpenseService(
            IOverHeadExpenseMasterRepository masterRepository,
            IOverHeadExpenseCostRepository costRepository)
        {
            _masterRepository = masterRepository;
            _costRepository = costRepository;
        }

        public async Task<DataResponse> FetchAllOverHeadExpenses()
        {
            var response = new DataResponse();
            
            try
            {
                var repositoryResponse = await _masterRepository.GetAllOverHeadExpenseMasters();
                
                if (repositoryResponse.Status.IsSuccess)
                {
                    response.DataValue = repositoryResponse.DataValue;
                    response.Status.IsSuccess = true;
                    response.Status.Message = "Overhead expenses fetched successfully.";
                    response.Status.TotalRecordCount = repositoryResponse.Status.TotalRecordCount;
                    response.Status.OperationName = "FetchAllOverHeadExpenses";
                    response.Status.ErrorCode = ErrorTypes.NoError.ToString();
                }
                else
                {
                    response.Status.IsSuccess = false;
                    response.Status.Message = "Failed to fetch overhead expenses.";
                    response.Status.ErrorCode = repositoryResponse.Status.ErrorCode;
                    response.Status.ErrorTechnicalDetails = repositoryResponse.Status.ErrorTechnicalDetails;
                    response.Status.OperationName = "FetchAllOverHeadExpenses";
                    response.Errors = repositoryResponse.Errors;
                }
            }
            catch (Exception ex)
            {
                response.Status.IsSuccess = false;
                response.Status.Message = "Error in OverHeadExpenseService while fetching expenses.";
                response.Status.ErrorCode = ErrorTypes.Exception.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "FetchAllOverHeadExpenses";
                response.Errors.Add($"Service Error: {ex.Message}");
            }

            return response;
        }

        public async Task<DataResponse> FetchOverHeadExpenseById(int id)
        {
            var response = new DataResponse();
            
            try
            {
                var repositoryResponse = await _costRepository.GetCostsByMasterId(id);
                
                if (repositoryResponse.Status.IsSuccess)
                {
                    response.DataValue = repositoryResponse.DataValue;
                    response.Status.IsSuccess = true;
                    response.Status.Message = "Overhead expense costs fetched successfully.";
                    response.Status.TotalRecordCount = repositoryResponse.Status.TotalRecordCount;
                    response.Status.OperationName = "FetchOverHeadExpenseById";
                    response.Status.ErrorCode = ErrorTypes.NoError.ToString();
                }
                else
                {
                    response.Status.IsSuccess = false;
                    response.Status.Message = "Failed to fetch overhead expense costs.";
                    response.Status.ErrorCode = repositoryResponse.Status.ErrorCode;
                    response.Status.ErrorTechnicalDetails = repositoryResponse.Status.ErrorTechnicalDetails;
                    response.Status.OperationName = "FetchOverHeadExpenseById";
                    response.Errors = repositoryResponse.Errors;
                }
            }
            catch (Exception ex)
            {
                response.Status.IsSuccess = false;
                response.Status.Message = "Error in OverHeadExpenseService while fetching expense costs.";
                response.Status.ErrorCode = ErrorTypes.Exception.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "FetchOverHeadExpenseById";
                response.Errors.Add($"Service Error: {ex.Message}");
            }

            return response;
        }

        public async Task<DataResponse> SaveOrUpdateOverHeadExpense(OverheadExpenseMaster master, List<OverheadExpenseCost> costs)
        {
            var response = new DataResponse();
            
            try
            {
                var repositoryResponse = await _masterRepository.SaveOrUpdateOverHeadExpenseMaster(master, costs);
                
                if (repositoryResponse.Status.IsSuccess)
                {
                    response.DataValue = repositoryResponse.DataValue;
                    response.Status.IsSuccess = true;
                    response.Status.Message = repositoryResponse.Status.Message;
                    response.Status.OperationName = "SaveOrUpdateOverHeadExpense";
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
                    response.Status.OperationName = "SaveOrUpdateOverHeadExpense";
                    response.Errors = repositoryResponse.Errors;
                }
            }
            catch (Exception ex)
            {
                response.Status.IsSuccess = false;
                response.Status.Message = "Error in OverHeadExpenseService while saving expense.";
                response.Status.ErrorCode = ErrorTypes.Exception.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "SaveOrUpdateOverHeadExpense";
                response.Errors.Add($"Service Error: {ex.Message}");
            }

            return response;
        }

        public async Task<DataResponse> DeleteChildOverHeadExpense(int costId)
        {
            var response = new DataResponse();
            
            try
            {
                var repositoryResponse = await _costRepository.DeleteCost(costId);
                
                if (repositoryResponse.Status.IsSuccess)
                {
                    response.Status.IsSuccess = true;
                    response.Status.Message = repositoryResponse.Status.Message;
                    response.Status.OperationName = "DeleteChildOverHeadExpense";
                    response.Status.ErrorCode = ErrorTypes.NoError.ToString();
                }
                else
                {
                    response.Status.IsSuccess = false;
                    response.Status.Message = repositoryResponse.Status.Message;
                    response.Status.ErrorCode = repositoryResponse.Status.ErrorCode;
                    response.Status.ErrorTechnicalDetails = repositoryResponse.Status.ErrorTechnicalDetails;
                    response.Status.OperationName = "DeleteChildOverHeadExpense";
                    response.Errors = repositoryResponse.Errors;
                }
            }
            catch (Exception ex)
            {
                response.Status.IsSuccess = false;
                response.Status.Message = "Error in OverHeadExpenseService while deleting expense cost.";
                response.Status.ErrorCode = ErrorTypes.Exception.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "DeleteChildOverHeadExpense";
                response.Errors.Add($"Service Error: {ex.Message}");
            }

            return response;
        }

        public async Task<DataResponse> DeleteMasterOverHeadExpense(int masterId)
        {
            var response = new DataResponse();
            
            try
            {
                var repositoryResponse = await _masterRepository.DeleteOverHeadExpenseMaster(masterId);
                
                if (repositoryResponse.Status.IsSuccess)
                {
                    response.Status.IsSuccess = true;
                    response.Status.Message = repositoryResponse.Status.Message;
                    response.Status.OperationName = "DeleteMasterOverHeadExpense";
                    response.Status.ErrorCode = ErrorTypes.NoError.ToString();
                }
                else
                {
                    response.Status.IsSuccess = false;
                    response.Status.Message = repositoryResponse.Status.Message;
                    response.Status.ErrorCode = repositoryResponse.Status.ErrorCode;
                    response.Status.ErrorTechnicalDetails = repositoryResponse.Status.ErrorTechnicalDetails;
                    response.Status.OperationName = "DeleteMasterOverHeadExpense";
                    response.Errors = repositoryResponse.Errors;
                }
            }
            catch (Exception ex)
            {
                response.Status.IsSuccess = false;
                response.Status.Message = "Error in OverHeadExpenseService while deleting expense master.";
                response.Status.ErrorCode = ErrorTypes.Exception.ToString();
                response.Status.ErrorTechnicalDetails = ex.Message;
                response.Status.OperationName = "DeleteMasterOverHeadExpense";
                response.Errors.Add($"Service Error: {ex.Message}");
            }

            return response;
        }
    }
}
