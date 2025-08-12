using Microsoft.AspNetCore.Http;

namespace WebApiCredentials.Application.Dtos.User.Request
{
    public class UserRequestDto
    {
        public string Name { get; set; } = string.Empty;
        public string NumDocument { get; set; } = string.Empty;
        public string LastName1 { get; set; } = string.Empty;
        public string LastName2 { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Movil { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string AuthType { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public IFormFile? Image { get; set; }
        public int? State { get; set; }
    }
}