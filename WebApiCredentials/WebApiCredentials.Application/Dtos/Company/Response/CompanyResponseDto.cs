using WebApiCredentials.Application.Dtos.UserCompany.Response;

namespace WebApiCredentials.Application.Dtos.Company.Response
{
    public class CompanyResponseDto
    {
        public int CountryId { get; set; }
        public int ProvinceId { get; set; }
        public int CompanyId { get; set; }
        public int CommunityId { get; set; }
        public int DocumentTypeId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string DocumentName { get; set; } = string.Empty;
        public string NumDocument { get; set; } = string.Empty;
        public string CountryName { get; set; } = string.Empty;
        public string ProvinceName { get; set; } = string.Empty;
        public string CommunityName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Fax { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public DateTime AuditCreateDate { get; set; }
        public int State { get; set; }
        public string StateCompany { get; set; } = string.Empty;
        public List<UserCompanyResponseDto> UserCompany { get; set; } = new List<UserCompanyResponseDto>();
    }
}
