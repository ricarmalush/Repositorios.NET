namespace WebApiCredentials.Domain.Entities
{
    public abstract class BaseEntity
    {
        public int? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int AuditCreateUser { get; set; }
        public DateTime AuditCreateDate { get; set; }
        public int? AuditUpdateUser { get; set; }
        public DateTime? AuditUpdateDate { get; set; }
        public int? AuditDeleteUser { get; set; }
        public DateTime? AuditDeleteDate { get; set; }
        public int? AuditActivateUser { get; set; }
        public DateTime? AuditActivateDate { get; set; }
        public int State { get; set; }
    }
}