using Logs.Services;
using Logs.Api.Models;
using Logs.Entities.DbModel;
using Microsoft.AspNetCore.Mvc;
using Logs.Entities.DBModels;

namespace Logs.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OverHeadExpenseController : ControllerBase
    {
        private readonly OverHeadExpenseService _service;

        public OverHeadExpenseController(OverHeadExpenseService service)
        {
            _service = service;
        }

        [HttpGet("GetAllOverHeadExpenses")]
        public async Task<IActionResult> GetAllOverHeadExpenses()
        {
            try
            {
                var serviceResponse = await _service.FetchAllOverHeadExpenses();
                
                if (serviceResponse.Status.IsSuccess)
                {
                    // Transform the data to DTOs
                    var masters = serviceResponse.DataValue as List<OverheadExpenseMaster>;
                    if (masters != null)
                    {
                        var dtos = masters.Select(m => new OverHeadExpenseDto
                        {
                            OverheadExpenseMasterId = m.OverheadExpenseMasterId,
                            DockNo = m.DockNo,
                            DockDate = m.DockDate,
                            ToDate = m.ToDate,
                            Branch = m.Branch,
                            FromDate = m.FromDate,
                            EntryUser = m.EntryUser,
                            EntryDate = m.EntryDate,
                            ModiUser = m.ModiUser,
                            ModiDate = m.ModiDate,
                            OverheadExpenseCosts = m.OverheadExpenseCosts.Select(c => new OverHeadExpenseCostDto
                            {
                                OverheadExpenseCostsId = c.OverheadExpenseCostsId,
                                OverheadExpenseMasterId = c.OverheadExpenseMasterId,
                                Type = c.Type,
                                Amount = c.Amount
                            }).ToList()
                        }).ToList();

                        serviceResponse.DataValue = dtos;
                        serviceResponse.Status.Message = "Overhead expenses fetched and processed successfully.";
                    }
                }

                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                var errorResponse = new DataResponse
                {
                    Status = new ResultStatus
                    {
                        IsSuccess = false,
                        Message = "Unexpected error occurred while fetching overhead expenses.",
                        ErrorCode = ErrorTypes.Exception.ToString(),
                        ErrorTechnicalDetails = ex.Message,
                        OperationName = "GetAllOverHeadExpenses"
                    }
                };
                errorResponse.Errors.Add($"Controller Error: {ex.Message}");

                return StatusCode(500, errorResponse);
            }
        }

        [HttpGet("GetByIdOverHeadExpenses/{id}")]
        public async Task<IActionResult> GetByIdOverHeadExpenses(int id)
        {
            try
            {
                var serviceResponse = await _service.FetchOverHeadExpenseById(id);
                
                if (serviceResponse.Status.IsSuccess)
                {
                    // Transform the data to DTOs
                    var costs = serviceResponse.DataValue as List<OverheadExpenseCost>;
                    if (costs != null)
                    {
                        var dtos = costs.Select(c => new OverHeadExpenseCostDto
                        {
                            OverheadExpenseCostsId = c.OverheadExpenseCostsId,
                            OverheadExpenseMasterId = c.OverheadExpenseMasterId,
                            Type = c.Type,
                            Amount = c.Amount
                        }).ToList();

                        serviceResponse.DataValue = dtos;
                        serviceResponse.Status.Message = "Overhead expense costs fetched and processed successfully.";
                    }
                }

                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                var errorResponse = new DataResponse
                {
                    Status = new ResultStatus
                    {
                        IsSuccess = false,
                        Message = "Unexpected error occurred while fetching overhead expense costs.",
                        ErrorCode = ErrorTypes.Exception.ToString(),
                        ErrorTechnicalDetails = ex.Message,
                        OperationName = "GetByIdOverHeadExpenses"
                    }
                };
                errorResponse.Errors.Add($"Controller Error: {ex.Message}");

                return StatusCode(500, errorResponse);
            }
        }

        [HttpPost("SaveOrUpdateOverHeadExpenses")]
        public async Task<IActionResult> SaveOrUpdateOverHeadExpenses([FromBody] OverHeadExpenseDto dto)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(new DataResponse
                    {
                        Status = new ResultStatus
                        {
                            IsSuccess = false,
                            Message = "Invalid data provided.",
                            ErrorCode = ErrorTypes.NullParameter.ToString(),
                            OperationName = "SaveOrUpdateOverHeadExpenses"
                        }
                    });
                }

                // Map DTO to Entity
                var master = new OverheadExpenseMaster
                {
                    OverheadExpenseMasterId = dto.OverheadExpenseMasterId,
                    DockNo = dto.DockNo,
                    DockDate = dto.DockDate,
                    ToDate = dto.ToDate,
                    Branch = dto.Branch,
                    FromDate = dto.FromDate,
                    EntryUser = dto.EntryUser,
                    ModiUser = dto.ModiUser
                };

                var costs = dto.OverheadExpenseCosts?.Select(c => new OverheadExpenseCost
                {
                    OverheadExpenseCostsId = c.OverheadExpenseCostsId,
                    OverheadExpenseMasterId = c.OverheadExpenseMasterId,
                    Type = c.Type,
                    Amount = c.Amount
                }).ToList() ?? new List<OverheadExpenseCost>();

                var serviceResponse = await _service.SaveOrUpdateOverHeadExpense(master, costs);

                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                var errorResponse = new DataResponse
                {
                    Status = new ResultStatus
                    {
                        IsSuccess = false,
                        Message = "Unexpected error occurred while saving overhead expense.",
                        ErrorCode = ErrorTypes.Exception.ToString(),
                        ErrorTechnicalDetails = ex.Message,
                        OperationName = "SaveOrUpdateOverHeadExpenses"
                    }
                };
                errorResponse.Errors.Add($"Controller Error: {ex.Message}");

                return StatusCode(500, errorResponse);
            }
        }

        [HttpDelete("DeleteChildOverHeadExpenses/{id}")]
        public async Task<IActionResult> DeleteChildOverHeadExpenses(int id)
        {
            try
            {
                var serviceResponse = await _service.DeleteChildOverHeadExpense(id);

                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                var errorResponse = new DataResponse
                {
                    Status = new ResultStatus
                    {
                        IsSuccess = false,
                        Message = "Unexpected error occurred while deleting overhead expense cost.",
                        ErrorCode = ErrorTypes.Exception.ToString(),
                        ErrorTechnicalDetails = ex.Message,
                        OperationName = "DeleteChildOverHeadExpenses"
                    }
                };
                errorResponse.Errors.Add($"Controller Error: {ex.Message}");

                return StatusCode(500, errorResponse);
            }
        }

        [HttpDelete("DeleteMasterOverHeadExpenses/{id}")]
        public async Task<IActionResult> DeleteMasterOverHeadExpenses(int id)
        {
            try
            {
                var serviceResponse = await _service.DeleteMasterOverHeadExpense(id);

                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                var errorResponse = new DataResponse
                {
                    Status = new ResultStatus
                    {
                        IsSuccess = false,
                        Message = "Unexpected error occurred while deleting overhead expense master.",
                        ErrorCode = ErrorTypes.Exception.ToString(),
                        ErrorTechnicalDetails = ex.Message,
                        OperationName = "DeleteMasterOverHeadExpenses"
                    }
                };
                errorResponse.Errors.Add($"Controller Error: {ex.Message}");

                return StatusCode(500, errorResponse);
            }
        }
    }
}
