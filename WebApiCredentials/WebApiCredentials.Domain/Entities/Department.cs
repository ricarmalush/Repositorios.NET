namespace WebApiCredentials.Domain.Entities
{
    public partial class Department : BaseEntity
    {
        public Department()
        {
            Companies = new HashSet<Company>();
            Users = new HashSet<User>();
        }

        public virtual ICollection<Company>? Companies { get; set; }
        public virtual ICollection<User>? Users { get; set; }
        public virtual ICollection<UserCompany>? UserCompanies { get; set; }

    }
}
