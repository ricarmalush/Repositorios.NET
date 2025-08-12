using Org.BouncyCastle.Asn1.Crmf;

namespace WebApiCredentials.Application.Dtos.MenuRole.Request
{
    public class MenuRoleRequestDto
    {
        public int? MenuRoleId { get; set; }
        public int RoleId { get; set; }
        public int MenuId { get; set; }
        public int State { get; set; }
    }
}
