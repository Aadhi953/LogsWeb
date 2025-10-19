using Logs.Services;
using Logs.Api.Models;
using Logs.Entities.DbModel;
using Microsoft.AspNetCore.Mvc;
using Logs.Entities.DBModels;

namespace Logs.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BrokerMasterController : ControllerBase
    {
        private readonly BrokerMasterService _service;

        public BrokerMasterController(BrokerMasterService service)
        {
            _service = service;
        }

        [HttpGet("FetchBrokerMasterDetails")]
        public async Task<IActionResult> FetchBrokerMasterDetails()
        {
            try
            {
                var serviceResponse = await _service.FetchBrokerMasterDetails();
                
                if (serviceResponse.Status.IsSuccess)
                {
                    // Transform the data to DTOs
                    var brokers = serviceResponse.DataValue as List<BrokerMaster>;
                    if (brokers != null)
                    {
                        var brokerDtos = brokers.Select(b => new BrokerMasterDto
                        {
                            BrokerId = b.BrokerId,
                            BrokerName = b.BrokerName,
                            Address1 = b.Address1,
                            Address2 = b.Address2,
                            ContactNo = b.ContactNo,
                            Email = b.Email,
                            BranchCode = b.BranchCode
                        }).ToList();

                        serviceResponse.DataValue = brokerDtos;
                        serviceResponse.Status.Message = "Broker master details fetched and processed successfully.";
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
                        Message = "Unexpected error occurred while fetching broker master details.",
                        ErrorCode = ErrorTypes.Exception.ToString(),
                        ErrorTechnicalDetails = ex.Message,
                        OperationName = "FetchBrokerMasterDetails"
                    }
                };
                errorResponse.Errors.Add($"Controller Error: {ex.Message}");

                return StatusCode(500, errorResponse);
            }
        }
    }
}