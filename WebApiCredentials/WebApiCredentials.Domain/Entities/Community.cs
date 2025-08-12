namespace WebApiCredentials.Domain.Entities
{
    public partial class Community : BaseEntity
    {
        public Community()
        {
            Users = new HashSet<User>();
            Companies = new HashSet<Company>();
        }
        public int ProvinceId { get; set; }
        public string CP { get; set; } = string.Empty;

        public virtual Province? Province { get; set; } 
        public virtual ICollection<User> Users { get; set; }
        public virtual ICollection<Company> Companies { get; set; }
    }
}
