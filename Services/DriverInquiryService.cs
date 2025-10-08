using RoadAPI.Models.Response;
// ... سایر using ها

public class DriverInquiryService : IDriverInquiryService
{
    // متد ParseSoapResponse باید DriverInquiryResponse را برگرداند
    private DriverInquiryResponse ParseSoapResponse(string soapResponse)
    {
        // منطق پارس کردن
        return new DriverInquiryResponse
        {
            Success = true,
            Data = new DriverInfo
            {
                // پر کردن properties
            }
        };
    }
}