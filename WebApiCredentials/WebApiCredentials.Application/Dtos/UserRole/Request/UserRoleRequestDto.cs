namespace WebApiCredentials.Application.Dtos.UserRole.Request
{
    public class UserRoleRequestDto
    {
        public int UserRoleId { get; set; }
        public int? RoleId { get; set; }
        public int? UserId { get; set; }
        public int State { get; set; }
    }
}
