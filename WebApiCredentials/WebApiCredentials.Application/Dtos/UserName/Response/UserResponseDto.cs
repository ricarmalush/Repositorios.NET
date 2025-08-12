using WebApiCredentials.Application.Dtos.UserCompany.Response;

namespace WebApiCredentials.Application.Dtos.User.Response
{
    public class UserResponseDto
    {
        public int? UserID { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string NumDocument { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string LastName1 { get; set; } = string.Empty;
        public string LastName2 { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Movil { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public DateTime AuditCreateDate { get; set; }
        public int State { get; set; }
        public string AuthType { get; set; } = string.Empty;
        public string StateUser { get; set; } = string.Empty;
        public string FullLastName
        {
            get
            {
                return $"{Name} {LastName1} {LastName2}".Trim();
            }
        }

        public UserCompanyResponseDto UserCompany { get; set; } = new UserCompanyResponseDto();
    }
}
