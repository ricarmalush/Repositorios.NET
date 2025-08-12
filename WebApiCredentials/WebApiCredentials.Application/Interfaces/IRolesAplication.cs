using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.Roles.Request;
using WebApiCredentials.Application.Dtos.Roles.Response;

namespace WebApiCredentials.Application.Interfaces
{
    public interface IRolesAplication
    {
        Task<BaseResponse<IEnumerable<RoleResponseDto>>> ListRoles(BaseFiltersRequest filters);
        Task<BaseResponse<IEnumerable<SelectResponse>>> ListSelectRoles();
        Task<BaseResponse<RoleResponseDto>> RoleById(int roleId);
        Task<BaseResponse<RoleResponseDto>> GetByNameAsync(string role);
        Task<BaseResponse<bool>> RegisterRoles(RoleRequestDto requestDto);
        Task<BaseResponse<bool>> EditRole(int roleId, RoleRequestDto requestDto);
        Task<BaseResponse<bool>> RemoveRole(int roleId);
        Task<BaseResponse<bool>> RecoverDeletedRole(int roleId);
    }
}
