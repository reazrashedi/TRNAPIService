namespace RoadAPI.Models.Request
{
    public class VehicleInquiryRequest
    {
        public string SmartCardNumber { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}