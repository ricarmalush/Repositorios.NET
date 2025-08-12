using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Dtos.UserCompany.Request;
using WebApiCredentials.Application.Dtos.UserCompany.Response;

namespace WebApiCredentials.Application.Interfaces
{
    public interface IUserCompanyApplication
    {
        Task<BaseResponse<IEnumerable<UserCompanyResponseDto>>> ListUserCompanies(BaseFiltersRequest filters);
        Task<BaseResponse<UserCompanyResponseDto>> UserCompanyById(int userCompanyId);
        Task<BaseResponse<bool>> RegisterUserCompany(UserCompanyRequestDto requestDto);
        Task<BaseResponse<bool>> EditUserCompany(int userCompanyId, UserCompanyRequestDto requestDto);
        Task<BaseResponse<bool>> RemoveUserCompany(int userCompanyId);
        Task<BaseResponse<bool>> RecoverDeletedUserCompany(int userCompanyId);
    }
}
