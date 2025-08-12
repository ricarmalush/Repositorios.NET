namespace WebApiCredentials.Application.Dtos.UserCompany.Request
{
    public class UserCompanyRequestDto
    {
        public int UserId { get; set; }
        public int CompanyId { get; set; }
        public int DepartmentId { get; set; }
        public int State { get; set; }
    }
}
