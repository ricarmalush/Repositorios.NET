using WebApiCredentials.Application.Dtos.Community.Response;

namespace WebApiCredentials.Application.Dtos.Province.Response
{
    public class ProvinceResponseDto
    {
        public int? ProvinceId { get; set; }
        public string? ProvinceName { get; set; }
        public int CountryId { get; set; }
        public string? CountryName { get; set; }
        public DateTime AuditCreateDate { get; set; }
        public int State { get; set; }
        public string? StateProvince { get; set; }
        public List<CommunityResponseDto> Communities { get; set; } = new List<CommunityResponseDto>();
    }
}
