namespace WebApiCredentials.Domain.Entities
{
    public partial class Company : BaseEntity
    {
        public Company()
        {
            UserCompanies = new HashSet<UserCompany>();
        }

        public int DocumentTypeId { get; set; }
        public string NumDocument { get; set; } = string.Empty;
        public int CommunityId { get; set; }
        public string Address { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Fax { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public virtual Community? Community { get; set; }
        public virtual DocumentType? DocumentType { get; set; }
        public virtual ICollection<UserCompany> UserCompanies { get; set; }
    }
}
