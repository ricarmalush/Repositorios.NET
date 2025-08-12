namespace WebApiCredentials.Domain.Entities
{
    public partial class DocumentType : BaseEntity
    {
        public DocumentType()
        {
            Users = new HashSet<User>();
            Companies = new HashSet<Company>();
        }

        public string? Code { get; set; }
        public string? Abbreviation { get; set; }

        public virtual ICollection<User> Users { get; set; }
        public virtual ICollection<Company> Companies { get; set; }
    }
}
