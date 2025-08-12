using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.Menu.Request;
using WebApiCredentials.Application.Dtos.Menu.Response;

namespace WebApiCredentials.Application.Interfaces
{
    public interface IMenuApplication
    {
        Task<BaseResponse<IEnumerable<MenuResponseDto>>> ListMenus(BaseFiltersRequest filters);
        Task<BaseResponse<IEnumerable<SelectResponse>>> ListSelectMenus();
        Task<BaseResponse<MenuResponseDto>> MenuById(int menuId);
        Task<BaseResponse<MenuResponseDto>> GetByNameAsync(string name);
        Task<BaseResponse<bool>> RegisterMenu(MenuRequestDto requestDto);
        Task<BaseResponse<bool>> EditMenu(int menuId, MenuRequestDto requestDto);
        Task<BaseResponse<bool>> RemoveMenu(int menuId);
        Task<BaseResponse<bool>> RecoverDeletedMenu(int menuId);
    }
}
