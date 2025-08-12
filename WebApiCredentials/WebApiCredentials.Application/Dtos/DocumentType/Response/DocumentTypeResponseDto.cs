using WebApiCredentials.Application.Dtos.UserCompany.Response;

namespace WebApiCredentials.Application.Dtos.DocumentType.Response
{
    public class DocumentTypeResponseDto
    {
        public int DocumentTypeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime AuditCreateDate { get; set; }
        public int State { get; set; }
        public string StateDocumentType { get; set; } = string.Empty;
        public List<UserCompanyResponseDto> UserCompany { get; set; } = new List<UserCompanyResponseDto>();
    }
}
