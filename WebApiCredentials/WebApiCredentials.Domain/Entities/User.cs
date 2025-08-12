using System.ComponentModel.DataAnnotations.Schema;

namespace WebApiCredentials.Domain.Entities
{
    public class User : BaseEntity
    {
        public User()
        {
            UserRoles = new HashSet<UserRole>();
            UserCompanies = new HashSet<UserCompany>();
        }

        public string? NumDocument { get; set; } 
        public string? LastName1 { get; set; } 
        public string? LastName2 { get; set; } 
        public string? UserName { get; set; } 
        public string? Password { get; set; } 
        public string? Address { get; set; } 
        public string? Email { get; set; } 
        public string? Movil { get; set; } 
        public string? Telephone { get; set; } 
        public string? Image { get; set; } 
        public string? AuthType { get; set; }

        [NotMapped]
        public string RoleName { get; set; }

        public virtual ICollection<UserRole> UserRoles { get; set; }
        public virtual ICollection<UserCompany> UserCompanies { get; set; }
    }
}

