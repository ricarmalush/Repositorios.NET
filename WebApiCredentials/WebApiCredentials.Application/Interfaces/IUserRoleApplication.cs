using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.UserRole.Request;
using WebApiCredentials.Application.Dtos.UserRole.Response;

namespace WebApiCredentials.Application.Interfaces
{
    public interface IUserRoleApplication
    {
        Task<BaseResponse<IEnumerable<UserRoleResponseDto>>> ListUserRole(BaseFiltersRequest filters);
        Task<BaseResponse<IEnumerable<SelectResponse>>> ListSelectUserRoles();
        Task<BaseResponse<UserRoleResponseDto>> UserRoleById(int userRoleId);
        Task<BaseResponse<bool>> RegisterUserRole(UserRoleRequestDto requestDto);
        Task<BaseResponse<bool>> EditUserRole(int userRoleId, UserRoleRequestDto requestDto);
        Task<BaseResponse<bool>> RemoveUserRole(int userRoleId);
        Task<BaseResponse<bool>> RecoverDeletedUserRole(int userRoleId);
    }
}
