namespace RoadAPI.Models.Response
{
    public class DriverInquiryResponse
    {
        public bool Success { get; set; }
        public DriverInfo? Data { get; set; }
        public string? Error { get; set; }
        public byte[]? DriverImage { get; set; }
    }

    public class DriverInfo
    {
        public string? CardNumber { get; set; }
        public string? NationalId { get; set; }
        public string? Name { get; set; }
        public string? Family { get; set; }
        public string? FatherName { get; set; }
        public int? BirthCityCode { get; set; }
        public string? CardValidationDate { get; set; }
        public int? CertifcateIssueCityCode { get; set; }
        public string? CertifcateNumber { get; set; }
        public string? IdentifierNumber { get; set; }
        public string? InsuranceBranch { get; set; }
        public string? InsuranceId { get; set; }
        public bool IsActive { get; set; }
        public string? TARIKH_ETEBAR_KART_SALAMAT { get; set; }
        public string? Mobile { get; set; }
    }
}