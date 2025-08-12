namespace WebApiCredentials.Domain.Entities
{
    public partial class UserCompany : BaseEntity
    {
        public int UserId { get; set; }
        public int CompanyId { get; set; }
        public int DepartmentId { get; set; }

        public virtual Company Companies { get; set; } = null!;
        public virtual Department Department { get; set; } = null!;
        public virtual User User { get; set; } = null!;
    }
}
