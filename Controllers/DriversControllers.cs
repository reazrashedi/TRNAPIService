using Microsoft.AspNetCore.Mvc;
using RoadAPI.Models.Request;
using RoadAPI.Models.Response;
using RoadAPI.Services;

namespace RoadAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DriversController : ControllerBase
    {
        private readonly IDriverInquiryService _driverService;

        public DriversController(IDriverInquiryService driverService)
        {
            _driverService = driverService;
        }

        [HttpPost("inquiry")]
        public async Task<ActionResult<DriverInquiryResponse>> InquiryDriver([FromBody] DriverInquiryRequest request)
        {
            if (string.IsNullOrEmpty(request.NationalCode) || string.IsNullOrEmpty(request.LicenseNumber))
            {
                return BadRequest(new DriverInquiryResponse
                {
                    Success = false,
                    Error = "کد ملی و شماره گواهینامه الزامی است"
                });
            }

            var result = await _driverService.InquireDriverAsync(request.NationalCode, request.LicenseNumber);
            
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        [HttpGet("health")]
        public IActionResult HealthCheck()
        {
            return Ok(new { status = "API is running", timestamp = DateTime.UtcNow });
        }
    }
}