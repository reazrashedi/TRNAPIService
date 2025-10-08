using RoadAPI.Models.Response;
using System.ServiceModel;
using System.ServiceModel.Security;
using TerminalService;

namespace RoadAPI.Services
{
    public class TRNService : ITRNService
    {
        private readonly ILogger<TRNService> _logger;
        private readonly IConfiguration _configuration;

        public TRNService(ILogger<TRNService> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<DriverInquiryResponse> GetDriverByNationalIdAsync(string nationalCode, string username, string password)
        {
            try
            {
                // غیرفعال کردن بررسی certificate (مشابه PermissiveCertificatePolicy)
                System.Net.ServicePointManager.ServerCertificateValidationCallback += 
                    (sender, certificate, chain, sslPolicyErrors) => true;

                var binding = new BasicHttpBinding(BasicHttpSecurityMode.Transport);
                binding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Basic;
                
                // آدرس endpoint از appsettings.json خوانده شود
                var endpointAddress = new EndpointAddress(_configuration["TRNService:Endpoint"]);

                using (var client = new TRNServiceClient(binding, endpointAddress))
                {
                    client.ClientCredentials.UserName.UserName = username;
                    client.ClientCredentials.UserName.Password = password;

                    var driverInfo = await client.GetDriverByNational_IDAsync(nationalCode);

                    if (driverInfo != null)
                    {
                        // دریافت تصویر راننده
                        byte[]? driverImage = null;
                        try
                        {
                            using (var webClient = new System.Net.WebClient())
                            {
                                System.Net.ServicePointManager.SecurityProtocol = 
                                    (System.Net.SecurityProtocolType)3072; // TLS 1.2
                                
                                var imageUrl = $"https://smartcard.rmto.ir/tto/webservice/get_img/{nationalCode},{username},{password}";
                                driverImage = await webClient.DownloadDataTaskAsync(imageUrl);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, "Failed to download driver image");
                        }

                        return new DriverInquiryResponse
                        {
                            Success = true,
                            Data = new DriverInfo
                            {
                                CardNumber = driverInfo.CardNumber,
                                NationalId = driverInfo.NationalId,
                                Name = driverInfo.Name,
                                Family = driverInfo.Family,
                                FatherName = driverInfo.FatherName,
                                BirthCityCode = driverInfo.BirthCityCode,
                                CardValidationDate = driverInfo.CardValidationDate?.ToString(),
                                CertifcateIssueCityCode = driverInfo.CertifcateIssueCityCode,
                                CertifcateNumber = driverInfo.CertifcateNumber,
                                IdentifierNumber = driverInfo.IdentifierNumber,
                                InsuranceBranch = driverInfo.InsuranceBranch,
                                InsuranceId = driverInfo.InsuranceId,
                                IsActive = driverInfo.IsActive,
                                TARIKH_ETEBAR_KART_SALAMAT = driverInfo.TARIKH_ETEBAR_KART_SALAMAT,
                                Mobile = driverInfo.Mobile
                            },
                            DriverImage = driverImage
                        };
                    }
                    else
                    {
                        return new DriverInquiryResponse
                        {
                            Success = false,
                            Error = "راننده ای با این مشخصات یافت نشد"
                        };
                    }
                }
            }
            catch (FaultException<AccessControlFault> ex)
            {
                _logger.LogError(ex, "Access control fault");
                return new DriverInquiryResponse
                {
                    Success = false,
                    Error = $"خطای دسترسی: {ex.Message}"
                };
            }
            catch (FaultException<ServiceInternalFault> ex)
            {
                _logger.LogError(ex, "Service internal fault");
                return new DriverInquiryResponse
                {
                    Success = false,
                    Error = $"خطای داخلی سرویس: {ex.Message}"
                };
            }
            catch (FaultException ex)
            {
                _logger.LogError(ex, "SOAP fault");
                return new DriverInquiryResponse
                {
                    Success = false,
                    Error = $"خطای سرویس: {ex.Message}"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error");
                return new DriverInquiryResponse
                {
                    Success = false,
                    Error = $"خطای غیرمنتظره: {ex.Message}"
                };
            }
        }

        public async Task<VehicleInquiryResponse> GetFreighterBySmartCardNoAsync(string smartCardNumber, string username, string password)
        {
            try
            {
                System.Net.ServicePointManager.ServerCertificateValidationCallback += 
                    (sender, certificate, chain, sslPolicyErrors) => true;

                var binding = new BasicHttpBinding(BasicHttpSecurityMode.Transport);
                binding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Basic;
                
                var endpointAddress = new EndpointAddress(_configuration["TRNService:Endpoint"]);

                using (var client = new TRNServiceClient(binding, endpointAddress))
                {
                    client.ClientCredentials.UserName.UserName = username;
                    client.ClientCredentials.UserName.Password = password;

                    var freighterInfo = await client.GetFreighterBySmartCardNoAsync(smartCardNumber);

                    if (freighterInfo != null)
                    {
                        return new VehicleInquiryResponse
                        {
                            Success = true,
                            Data = new VehicleInfo
                            {
                                CardNumber = freighterInfo.CardNumber,
                                PlaqueNumber = freighterInfo.PlaqueNumber,
                                PlaqueSerialNumber = freighterInfo.PlaqueSerialNumber,
                                PlaqueType = freighterInfo.PlaqueType,
                                VINCode = freighterInfo.VINCode,
                                MadeYear = freighterInfo.MadeYear,
                                IsActive = freighterInfo.IsActive,
                                LoadingTypeCode = freighterInfo.LoadingTypeCode,
                                NOVE_GAVAHINAMEH = freighterInfo.NOVE_GAVAHINAMEH,
                                LOADER_LINK_TYPE = freighterInfo.LOADER_LINK_TYPE,
                                NOVE_NAVGAN_BARI = freighterInfo.NOVE_NAVGAN_BARI,
                                TARIKH_ETEBAR_MOAYENE_FANI = freighterInfo.TARIKH_ETEBAR_MOAYENE_FANI
                            }
                        };
                    }
                    else
                    {
                        return new VehicleInquiryResponse
                        {
                            Success = false,
                            Error = "وسیله نقلیه ای با این مشخصات یافت نشد"
                        };
                    }
                }
            }
            catch (FaultException<AccessControlFault> ex)
            {
                _logger.LogError(ex, "Access control fault");
                return new VehicleInquiryResponse
                {
                    Success = false,
                    Error = $"خطای دسترسی: {ex.Message}"
                };
            }
            catch (FaultException<ServiceInternalFault> ex)
            {
                _logger.LogError(ex, "Service internal fault");
                return new VehicleInquiryResponse
                {
                    Success = false,
                    Error = $"خطای داخلی سرویس: {ex.Message}"
                };
            }
            catch (FaultException ex)
            {
                _logger.LogError(ex, "SOAP fault");
                return new VehicleInquiryResponse
                {
                    Success = false,
                    Error = $"خطای سرویس: {ex.Message}"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error");
                return new VehicleInquiryResponse
                {
                    Success = false,
                    Error = $"خطای غیرمنتظره: {ex.Message}"
                };
            }
        }

        public async Task<DateTime> GetRmtoCurrentDateAsync(string username, string password)
        {
            try
            {
                System.Net.ServicePointManager.ServerCertificateValidationCallback += 
                    (sender, certificate, chain, sslPolicyErrors) => true;

                var binding = new BasicHttpBinding(BasicHttpSecurityMode.Transport);
                binding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Basic;
                
                var endpointAddress = new EndpointAddress(_configuration["TRNService:Endpoint"]);

                using (var client = new TRNServiceClient(binding, endpointAddress))
                {
                    client.ClientCredentials.UserName.UserName = username;
                    client.ClientCredentials.UserName.Password = password;

                    return await client.GetRmtoCurrentDateAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting current date");
                return DateTime.Now;
            }
        }
    }
}