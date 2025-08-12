namespace WebApiCredentials.Application.Dtos.UserRole.Response
{
    public class UserRoleResponseDto
    {
        public int? UserRoleId { get; set; }
        public int? RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public int? UserId { get; set; }
        public string User { get; set; } = string.Empty;
        public int State { get; set; }
        public string StateUserRole { get; set; } = string.Empty;
        public DateTime AuditCreateDate { get; set; }

    }
}
