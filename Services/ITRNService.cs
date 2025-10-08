using RoadAPI.Models.Response;

namespace RoadAPI.Services
{
    public interface ITRNService
    {
        Task<DriverInquiryResponse> GetDriverByNationalIdAsync(string nationalCode, string username, string password);
        Task<VehicleInquiryResponse> GetFreighterBySmartCardNoAsync(string smartCardNumber, string username, string password);
        Task<DateTime> GetRmtoCurrentDateAsync(string username, string password);
    }
}