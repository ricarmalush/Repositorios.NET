using WebApiCredentials.Application.Dtos.MenuRole.Response;

namespace WebApiCredentials.Application.Dtos.Menu.Response
{
    public class MenuResponseDto
    {
        public int? MenuId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime AuditCreateDate { get; set; }
        public int State { get; set; }
        public string? StateMenu { get; set; } = string.Empty;
        public List<MenuRoleResponseDto> MenuRole { get; set; } = new List<MenuRoleResponseDto>();
    }
}
