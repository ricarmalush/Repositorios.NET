using WebApiCredentials.Application.Dtos.Province.Response;
using WebApiCredentials.Application.Dtos.UserCompany.Response;

namespace WebApiCredentials.Application.Dtos.Community.Response
{
    public class CommunityResponseDto
    {
        public int CountryId { get; set; }
        public string CountryName { get; set; } = string.Empty;
        public int ProvinceId { get; set; }
        public string ProvinceName { get; set; } = string.Empty;
        public int CommunityId { get; set; }
        public string CommunityName { get; set; } = string.Empty;
        public DateTime AuditCreateDate { get; set; }
        public int State { get; set; }
        public string? CP { get; set; }
        public string? StateCommunity { get; set; }

        public List<UserCompanyResponseDto> UserCompany { get; set; } = new List<UserCompanyResponseDto>();
    }
}
