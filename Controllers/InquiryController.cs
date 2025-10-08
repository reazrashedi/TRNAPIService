using Microsoft.AspNetCore.Mvc;
using RoadAPI.Models.Request;
using RoadAPI.Models.Response;
using RoadAPI.Services;

namespace RoadAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InquiryController : ControllerBase
    {
        private readonly ITRNService _trnService;
        private readonly ILogger<InquiryController> _logger;

        public InquiryController(ITRNService trnService, ILogger<InquiryController> logger)
        {
            _trnService = trnService;
            _logger = logger;
        }

        [HttpPost("driver")]
        public async Task<ActionResult<DriverInquiryResponse>> InquiryDriver([FromBody] DriverInquiryRequest request)
        {
            if (string.IsNullOrEmpty(request.NationalCode) || 
                string.IsNullOrEmpty(request.Username) || 
                string.IsNullOrEmpty(request.Password))
            {
                return BadRequest(new DriverInquiryResponse
                {
                    Success = false,
                    Error = "کد ملی، نام کاربری و رمز عبور الزامی است"
                });
            }

            var result = await _trnService.GetDriverByNationalIdAsync(
                request.NationalCode, 
                request.Username, 
                request.Password
            );

            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        [HttpPost("vehicle")]
        public async Task<ActionResult<VehicleInquiryResponse>> InquiryVehicle([FromBody] VehicleInquiryRequest request)
        {
            if (string.IsNullOrEmpty(request.SmartCardNumber) || 
                string.IsNullOrEmpty(request.Username) || 
                string.IsNullOrEmpty(request.Password))
            {
                return BadRequest(new VehicleInquiryResponse
                {
                    Success = false,
                    Error = "شماره کارت هوشمند، نام کاربری و رمز عبور الزامی است"
                });
            }

            var result = await _trnService.GetFreighterBySmartCardNoAsync(
                request.SmartCardNumber, 
                request.Username, 
                request.Password
            );

            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        [HttpPost("current-date")]
        public async Task<ActionResult<DateTime>> GetCurrentDate([FromBody] dynamic request)
        {
            string username = request?.username;
            string password = request?.password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return BadRequest("نام کاربری و رمز عبور الزامی است");
            }

            var result = await _trnService.GetRmtoCurrentDateAsync(username, password);
            return Ok(result);
        }

        [HttpGet("health")]
        public IActionResult HealthCheck()
        {
            return Ok(new { 
                status = "API is running", 
                timestamp = DateTime.UtcNow,
                version = "1.0.0"
            });
        }
    }
}