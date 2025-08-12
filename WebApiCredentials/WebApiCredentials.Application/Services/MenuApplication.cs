using AutoMapper;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using WatchDog;
using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Commons.Ordering;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.Menu.Request;
using WebApiCredentials.Application.Dtos.Menu.Response;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Application.Validators;
using WebApiCredentials.CrossCutting;
using WebApiCredentials.Domain.Entities;
using WebApiCredentials.Infrastructure.Persistences.Contexts;
using WebApiCredentials.Infrastructure.Persistences.Interfaces;
using WebApiCredentials.Utilities.Static;

namespace WebApiCredentials.Application.Services
{
    public class MenuApplication : IMenuApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly MenuValidator _validationRules;
        private readonly IOrderingQuery _orderingQuery;
        private readonly ApiCredentialsContext _context;

        public MenuApplication(IUnitOfWork unitOfWork, IMapper mapper, MenuValidator validationRules, IOrderingQuery orderingQuery, ApiCredentialsContext context)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _validationRules = validationRules;
            _orderingQuery = orderingQuery;
            _context = context;
        }

        public async Task<BaseResponse<IEnumerable<MenuResponseDto>>> ListMenus(BaseFiltersRequest filters)
        {
            var response = new BaseResponse<IEnumerable<MenuResponseDto>>();

            try
            {
                var menus = _unitOfWork.Menu.GetAllQueryable();

                if (filters.NumFilter is not null && !string.IsNullOrEmpty(filters.TextFilter))
                {
                    switch (filters.NumFilter)
                    {
                        case 1:
                            menus = menus.Where(x => x.Name!.Contains(filters.TextFilter));
                            break;
                    }
                }

                if (filters.StateFilter is not null)
                    menus = menus.Where(x => x.State.Equals(filters.StateFilter));

                if (!string.IsNullOrEmpty(filters.StartDate) && !string.IsNullOrEmpty(filters.EndDate))
                    menus = menus.Where(x => x.AuditCreateDate >= Convert.ToDateTime(filters.StartDate) && x.AuditCreateDate <= Convert.ToDateTime(filters.EndDate).AddDays(1));

                if (filters.Sort is null) filters.Sort = "Id";
                var items = await _orderingQuery.Ordering(filters, menus, !(bool)filters.Download!).ToListAsync();

                response.IsSuccess = true;
                response.TotalRecords = await menus.CountAsync();
                response.Data = items.Select(item => new MenuResponseDto
                {
                    MenuId = item.Id,
                    Name = item.Name,
                    AuditCreateDate = item.AuditCreateDate,
                    State = item.State,
                    StateMenu = item.State == 1 ? "Activo" : "Inactivo"
                }).ToList();
                response.Message = ApplicationMessage.MESSAGE_QUERY;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<IEnumerable<SelectResponse>>> ListSelectMenus()
        {
            var response = new BaseResponse<IEnumerable<SelectResponse>>();

            try
            {
                var roles = await _unitOfWork.Menu.GetAllAsync();

                response.IsSuccess = roles != null;
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
                response.Data = _mapper.Map<IEnumerable<SelectResponse>>(roles);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<MenuResponseDto>> MenuById(int menuId)
        {
            var response = new BaseResponse<MenuResponseDto>();

            try
            {
                var menu = await _unitOfWork.Menu.GetByIdAsync(menuId);

                response.IsSuccess = menu != null;
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
                response.Data = _mapper.Map<MenuResponseDto>(menu);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }
        public async Task<BaseResponse<bool>> RegisterMenu(MenuRequestDto requestDto)
        {
            var response = new BaseResponse<bool>();

            var validationResult = await _validationRules.ValidateAsync(requestDto);

            try
            {
                if (!validationResult.IsValid)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_VALIDATE;
                    response.Errors = validationResult.Errors;
                    return response;
                }

                var exist = await GetByNameAsync(requestDto.Name);
                if (exist.IsSuccess)
                {
                    response.IsSuccess = false;
                    response.Message = exist.Message;
                    return response;
                }

                var menu = _mapper.Map<Menu>(requestDto);
                response.Data = await _unitOfWork.Menu.RegisterAsync(menu);

                response.IsSuccess = response.Data;
                response.Message = response.Data ? ApplicationMessage.MESSAGE_SAVE : ApplicationMessage.MESSAGE_FAILED;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }
            return response;
        }

        public async Task<BaseResponse<bool>> EditMenu(int menuId, MenuRequestDto requestDto)
        {
            var response = new BaseResponse<bool>();

            try
            {
                // Validación de la solicitud
                var validationResult = await _validationRules.ValidateAsync(requestDto);
                if (!validationResult.IsValid)
                {
                    response.Message = ApplicationMessage.MESSAGE_VALIDATE;
                    response.Errors = validationResult.Errors;
                    return response;
                }

                var meEdit = await MenuById(menuId);
                if (meEdit.Data is null)
                {
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }



                    if (meEdit.Data.Name != requestDto.Name && await _context.Menus.AnyAsync(e => e.Name == requestDto.Name && e.State == 1))
                {
                    response.Message = ApplicationMessage.MESSAGE_UPDATE_REPEAT;
                    return response;
                }

                if (meEdit.Data.MenuRole.Count != 0 && requestDto.State == 0)
                {
                    response.Message = ApplicationMessage.MESSAGE_UPDATE_INACTIVE;
                    return response;
                }

                var menu = _mapper.Map<Menu>(requestDto);
                menu.Id = menuId;
                var success = await _unitOfWork.Menu.EditAsync(menu);

                response.Data = success;
                response.IsSuccess = success;
                response.Message = success ? ApplicationMessage.MESSAGE_UPDATE : ApplicationMessage.MESSAGE_FAILED;
            }
            catch (Exception ex)
            {
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }
        public async Task<BaseResponse<bool>> RemoveMenu(int menuId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                if (menuId <= 0)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_VALUE_NULL;
                    return response;
                }

                var menu = await MenuById(menuId);
                if (menu.Data is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                var relatedMenu = await _unitOfWork.Menu.GetAllQueryable()
                    .AnyAsync(uc => uc!.MenuRoles.Any(d => d.RoleId == menuId));

                if (relatedMenu)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_RELATED;
                }
                else
                {
                    response.Data = await _unitOfWork.Menu.RemoveAsync(menuId);
                    response.IsSuccess = response.Data;
                    response.Message = response.Data ? ApplicationMessage.MESSAGE_DELETE : ApplicationMessage.MESSAGE_FAILED;
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<MenuResponseDto>> GetByNameAsync(string name)
        {
            var response = new BaseResponse<MenuResponseDto>();

            try
            {
                var menu = await _unitOfWork.Menu.GetByNameAsync(name);

                if (menu.Any())
                {
                    response.IsSuccess = true;
                    response.Message = ApplicationMessage.MESSAGE_EXISTS;
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<bool>> RecoverDeletedMenu(int menuId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                var country = await MenuById(menuId);

                if (country.Data is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                response.Data = await _unitOfWork.Menu.RecoverDeleteAsync(menuId);

                if (response.Data)
                {
                    response.IsSuccess = true;
                    response.Message = ApplicationMessage.MESSAGE_ACTIVATE;
                }
                else
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_FAILED;
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }
    }
}
