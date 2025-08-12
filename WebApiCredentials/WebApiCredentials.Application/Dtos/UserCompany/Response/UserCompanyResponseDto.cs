namespace WebApiCredentials.Application.Dtos.UserCompany.Response
{
    public class UserCompanyResponseDto
    {
        public int UserCompanyId { get; set; }
        public int UserId { get; set; }
        public string? FullName { get; set; }
        public int CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public int DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public DateTime AuditCreateDate { get; set; }
        public int State { get; set; }
        public string StateUserCompany { get; set; } = string.Empty;
    }
}
