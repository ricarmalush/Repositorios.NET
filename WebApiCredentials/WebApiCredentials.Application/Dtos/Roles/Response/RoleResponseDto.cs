using WebApiCredentials.Application.Dtos.UserCompany.Response;

namespace WebApiCredentials.Application.Dtos.Roles.Response
{
    public class RoleResponseDto
    {
        public int RoleId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime AuditCreateDate { get; set; }
        public int State { get; set; }
        public string StateRol { get; set; } = string.Empty;
        public List<UserCompanyResponseDto> UserCompany { get; set; } = new List<UserCompanyResponseDto>();
    }
}
