using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.Menu.Response;
using WebApiCredentials.Application.Dtos.MenuRole.Request;
using WebApiCredentials.Application.Dtos.MenuRole.Response;

namespace WebApiCredentials.Application.Interfaces
{
    public interface IMenuRoleApplication
    {
        Task<BaseResponse<IEnumerable<MenuRoleResponseDto>>> ListMenuRoles(BaseFiltersRequest filters);
        Task<BaseResponse<IEnumerable<SelectResponse>>> ListSelectMenuRoles();
        Task<BaseResponse<MenuRoleResponseDto>> MenuRoleById(int menuRoleId);
        Task<BaseResponse<MenuResponseDto>> GetByMenuRoleAsync(MenuRoleRequestDto requestDto);
        Task<BaseResponse<bool>> RegisterMenuRole(MenuRoleRequestDto requestDto);
        Task<BaseResponse<bool>> EditMenuRole(int menuRoleId, MenuRoleRequestDto requestDto);
        Task<BaseResponse<bool>> RemoveMenuRole(int menuRoleId);
        Task<BaseResponse<bool>> RecoverDeletedMenuRole(int menuRoleId);
    }
}
