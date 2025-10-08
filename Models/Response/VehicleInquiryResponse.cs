namespace RoadAPI.Models.Response
{
    public class VehicleInquiryResponse
    {
        public bool Success { get; set; }
        public VehicleInfo? Data { get; set; }
        public string? Error { get; set; }
    }

    public class VehicleInfo
    {
        public string? CardNumber { get; set; }
        public string? PlaqueNumber { get; set; }
        public string? PlaqueSerialNumber { get; set; }
        public string? PlaqueType { get; set; }
        public string? VINCode { get; set; }
        public int MadeYear { get; set; }
        public bool IsActive { get; set; }
        public string? LoadingTypeCode { get; set; }
        public string? NOVE_GAVAHINAMEH { get; set; }
        public string? LOADER_LINK_TYPE { get; set; }
        public string? NOVE_NAVGAN_BARI { get; set; }
        public string? TARIKH_ETEBAR_MOAYENE_FANI { get; set; }
    }
}