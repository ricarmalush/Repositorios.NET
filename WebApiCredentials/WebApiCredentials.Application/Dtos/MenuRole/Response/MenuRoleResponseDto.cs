using WebApiCredentials.Application.Dtos.Menu.Response;
using WebApiCredentials.Application.Dtos.Province.Response;
using WebApiCredentials.Application.Dtos.Roles.Response;

namespace WebApiCredentials.Application.Dtos.MenuRole.Response
{
    public class MenuRoleResponseDto
    {
        public int MenuRoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public string MenuName { get; set; } = string.Empty;
        public int? MenuId { get; set; }
        public int State { get; set; }
        public string StateMenuRole { get; set; } = string.Empty;
        public DateTime auditCreateDate { get; set; }

        public MenuResponseDto? Menu { get; set; } 
        public RoleResponseDto? Role { get; set; } 
    }
}
