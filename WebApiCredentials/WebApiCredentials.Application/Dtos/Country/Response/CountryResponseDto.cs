using WebApiCredentials.Application.Dtos.Province.Response;

namespace WebApiCredentials.Application.Dtos.Country.Response
{
    public class CountryResponseDto
    {
        public int CountryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime AuditCreateDate { get; set; }
        public int State { get; set; }
        public string StateCountry { get; set; } = string.Empty;
        public List<ProvinceResponseDto> Provinces { get; set; } = new List<ProvinceResponseDto>();
    }
}
