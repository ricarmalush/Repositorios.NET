namespace WebApiCredentials.Application.Dtos.Company.Request
{
    public class CompanyRequestDto
    {
        public int DocumentTypeId { get; set; }
        public int CommunityId { get; set; }
        public string Name { get; set; } = null!;
        public string NumDocument { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Fax { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public int State { get; set; }
    }
}
