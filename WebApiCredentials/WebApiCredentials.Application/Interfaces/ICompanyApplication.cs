using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.Company.Request;
using WebApiCredentials.Application.Dtos.Company.Response;

namespace WebApiCredentials.Application.Interfaces
{
    public interface ICompanyApplication
    {
        Task<BaseResponse<IEnumerable<CompanyResponseDto>>> ListCompanies(BaseFiltersRequest filters);
        Task<BaseResponse<IEnumerable<SelectResponse>>> ListSelectCompanies();
        Task<BaseResponse<CompanyResponseDto>> CompanyById(int companyId);
        Task<BaseResponse<CompanyResponseDto>> GetByNameAsync(string name);
        Task<BaseResponse<bool>> RegisterCompany(CompanyRequestDto requestDto);
        Task<BaseResponse<bool>> EditCompany(int companyId, CompanyRequestDto requestDto);
        Task<BaseResponse<bool>> RemoveCompany(int companyId);
        Task<BaseResponse<bool>> RecoverDeletedCompany(int companyId);
    }
}
