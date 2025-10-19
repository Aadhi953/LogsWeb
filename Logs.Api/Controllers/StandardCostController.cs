using Logs.Services;
using Logs.Api.Models;
using Logs.Entities.DbModel;
using Microsoft.AspNetCore.Mvc;
using Logs.Entities.DBModels;

namespace Logs.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StandardCostController : ControllerBase
    {
        private readonly StandardCostService _service;

        public StandardCostController(StandardCostService service)
        {
            _service = service;
        }

        [HttpGet("GetAllStandardCost")]
        public async Task<IActionResult> GetAllStandardCost()
        {
            try
            {
                var serviceResponse = await _service.FetchAllStandardCosts();
                
                if (serviceResponse.Status.IsSuccess)
                {
                    // Transform the data to DTOs
                    var masters = serviceResponse.DataValue as List<StandardCostMaster>;
                    if (masters != null)
                    {
                        var dtos = masters.Select(m => new StandardCostMasterDto
                        {
                            ScmId = m.ScmId,
                            ScmDocNo = m.ScmDocNo,
                            ScmDocDate = m.ScmDocDate,
                            ScmFromDate = m.ScmFromDate,
                            ScmToDate = m.ScmToDate,
                            EntryUser = m.EntryUser,
                            EntryDate = m.EntryDate,
                            ModiUser = m.ModiUser,
                            ModiDate = m.ModiDate,
                            StandardCostDetails = m.StandardCostDetails.Select(d => new StandardCostDetailDto
                            {
                                ScdDetailId = d.ScdDetailId,
                                ScmId = d.ScmId,
                                ScdFromRegion = d.ScdFromRegion,
                                ScdToRegion = d.ScdToRegion,
                                ScdAmountPerWeight = d.ScdAmountPerWeight,
                                ScdAmountPerCft = d.ScdAmountPerCft
                            }).ToList()
                        }).ToList();

                        serviceResponse.DataValue = dtos;
                        serviceResponse.Status.Message = "Standard costs fetched and processed successfully.";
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
                        Message = "Unexpected error occurred while fetching standard costs.",
                        ErrorCode = ErrorTypes.Exception.ToString(),
                        ErrorTechnicalDetails = ex.Message,
                        OperationName = "GetAllStandardCost"
                    }
                };
                errorResponse.Errors.Add($"Controller Error: {ex.Message}");

                return StatusCode(500, errorResponse);
            }
        }

        [HttpGet("GetStandardCostById/{id}")]
        public async Task<IActionResult> GetStandardCostById(int id)
        {
            try
            {
                var serviceResponse = await _service.FetchStandardCostById(id);
                
                if (serviceResponse.Status.IsSuccess)
                {
                    // Transform the data to DTOs
                    var details = serviceResponse.DataValue as List<StandardCostDetail>;
                    if (details != null)
                    {
                        var dtos = details.Select(d => new StandardCostDetailDto
                        {
                            ScdDetailId = d.ScdDetailId,
                            ScmId = d.ScmId,
                            ScdFromRegion = d.ScdFromRegion,
                            ScdToRegion = d.ScdToRegion,
                            ScdAmountPerWeight = d.ScdAmountPerWeight,
                            ScdAmountPerCft = d.ScdAmountPerCft
                        }).ToList();

                        serviceResponse.DataValue = dtos;
                        serviceResponse.Status.Message = "Standard cost details fetched and processed successfully.";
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
                        Message = "Unexpected error occurred while fetching standard cost details.",
                        ErrorCode = ErrorTypes.Exception.ToString(),
                        ErrorTechnicalDetails = ex.Message,
                        OperationName = "GetStandardCostById"
                    }
                };
                errorResponse.Errors.Add($"Controller Error: {ex.Message}");

                return StatusCode(500, errorResponse);
            }
        }

        [HttpPost("SaveOrUpdateStandardCost")]
        public async Task<IActionResult> SaveOrUpdateStandardCost([FromBody] StandardCostMasterDto dto)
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
                            OperationName = "SaveOrUpdateStandardCost"
                        }
                    });
                }

                // Map DTO to Entity
                var master = new StandardCostMaster
                {
                    ScmId = dto.ScmId,
                    ScmDocNo = dto.ScmDocNo,
                    ScmDocDate = dto.ScmDocDate,
                    ScmFromDate = dto.ScmFromDate,
                    ScmToDate = dto.ScmToDate,
                    EntryUser = dto.EntryUser,
                    ModiUser = dto.ModiUser
                };

                var details = dto.StandardCostDetails?.Select(d => new StandardCostDetail
                {
                    ScdDetailId = d.ScdDetailId,
                    ScmId = d.ScmId,
                    ScdFromRegion = d.ScdFromRegion,
                    ScdToRegion = d.ScdToRegion,
                    ScdAmountPerWeight = d.ScdAmountPerWeight,
                    ScdAmountPerCft = d.ScdAmountPerCft
                }).ToList() ?? new List<StandardCostDetail>();

                var serviceResponse = await _service.SaveOrUpdateStandardCost(master, details);

                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                var errorResponse = new DataResponse
                {
                    Status = new ResultStatus
                    {
                        IsSuccess = false,
                        Message = "Unexpected error occurred while saving standard cost.",
                        ErrorCode = ErrorTypes.Exception.ToString(),
                        ErrorTechnicalDetails = ex.Message,
                        OperationName = "SaveOrUpdateStandardCost"
                    }
                };
                errorResponse.Errors.Add($"Controller Error: {ex.Message}");

                return StatusCode(500, errorResponse);
            }
        }

        [HttpDelete("DeleteChildStandardCost/{id}")]
        public async Task<IActionResult> DeleteChildStandardCost(int id)
        {
            try
            {
                var serviceResponse = await _service.DeleteChildStandardCost(id);

                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                var errorResponse = new DataResponse
                {
                    Status = new ResultStatus
                    {
                        IsSuccess = false,
                        Message = "Unexpected error occurred while deleting standard cost detail.",
                        ErrorCode = ErrorTypes.Exception.ToString(),
                        ErrorTechnicalDetails = ex.Message,
                        OperationName = "DeleteChildStandardCost"
                    }
                };
                errorResponse.Errors.Add($"Controller Error: {ex.Message}");

                return StatusCode(500, errorResponse);
            }
        }

        [HttpDelete("DeleteMasterStandardCost/{id}")]
        public async Task<IActionResult> DeleteMasterStandardCost(int id)
        {
            try
            {
                var serviceResponse = await _service.DeleteMasterStandardCost(id);

                return Ok(serviceResponse);
            }
            catch (Exception ex)
            {
                var errorResponse = new DataResponse
                {
                    Status = new ResultStatus
                    {
                        IsSuccess = false,
                        Message = "Unexpected error occurred while deleting standard cost master.",
                        ErrorCode = ErrorTypes.Exception.ToString(),
                        ErrorTechnicalDetails = ex.Message,
                        OperationName = "DeleteMasterStandardCost"
                    }
                };
                errorResponse.Errors.Add($"Controller Error: {ex.Message}");

                return StatusCode(500, errorResponse);
            }
        }
    }
}
