using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.DocumentType.Request;
using WebApiCredentials.Application.Dtos.DocumentType.Response;

namespace WebApiCredentials.Application.Interfaces
{
    public interface IDocumentTypeApplication
    {
        Task<BaseResponse<IEnumerable<DocumentTypeResponseDto>>> ListDocumentTypes(BaseFiltersRequest filters);
        Task<BaseResponse<IEnumerable<SelectResponse>>> ListSelectDocumentTypes();
        Task<BaseResponse<DocumentTypeResponseDto>> DocumentTypeById(int documentTypeId);
        Task<BaseResponse<DocumentTypeResponseDto>> GetByNameAsync(string name);
        Task<BaseResponse<bool>> RegisterDocumentType(DocumentTypeRequestDto requestDto);
        Task<BaseResponse<bool>> EditDocumentType(int documentTypeId, DocumentTypeRequestDto requestDto);
        Task<BaseResponse<bool>> RemoveDocumentType(int documentTypeId);
        Task<BaseResponse<bool>> RecoverDeletedDocumentType(int documentTypeId);
    }
}
