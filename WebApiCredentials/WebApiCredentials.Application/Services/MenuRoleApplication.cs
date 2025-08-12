using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WatchDog;
using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Commons.Ordering;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.Menu.Response;
using WebApiCredentials.Application.Dtos.MenuRole.Request;
using WebApiCredentials.Application.Dtos.MenuRole.Response;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Application.Validators;
using WebApiCredentials.CrossCutting;
using WebApiCredentials.Domain.Entities;
using WebApiCredentials.Infrastructure.Persistences.Contexts;
using WebApiCredentials.Infrastructure.Persistences.Interfaces;

namespace WebApiCredentials.Application.Services
{
    public class MenuRoleApplication : IMenuRoleApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly MenuRoleValidator _validationRules;
        private readonly IOrderingQuery _orderingQuery;
        private readonly ApiCredentialsContext _context;

        public MenuRoleApplication(IUnitOfWork unitOfWork, IMapper mapper, MenuRoleValidator validationRules, IOrderingQuery orderingQuery, ApiCredentialsContext context)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _validationRules = validationRules;
            _orderingQuery = orderingQuery;
            _context = context;
        }

        public async Task<BaseResponse<IEnumerable<MenuRoleResponseDto>>> ListMenuRoles(BaseFiltersRequest filters)
        {
            var response = new BaseResponse<IEnumerable<MenuRoleResponseDto>>();

            try
            {
                var menuRoles = _context.MenuRoles
                    .Include(x => x.Menu)
                    .Include(x => x.Role).Where(x => x.AuditDeleteUser == null && x.AuditDeleteDate == null);

                if (filters.NumFilter is not null && !string.IsNullOrEmpty(filters.TextFilter))
                {
                    switch (filters.NumFilter)
                    {
                        case 1:
                            menuRoles = menuRoles.Where(x => x.Menu!.Name!.Contains(filters.TextFilter));
                            break;
                        case 2:
                            menuRoles = menuRoles.Where(x => x.Role!.Name!.Contains(filters.TextFilter));
                            break;
                    }
                }

                if (filters.StateFilter is not null)
                    menuRoles = menuRoles.Where(x => x.State.Equals(filters.StateFilter));

                if (!string.IsNullOrEmpty(filters.StartDate) && !string.IsNullOrEmpty(filters.EndDate))
                    menuRoles = menuRoles.Where(x => x.AuditCreateDate >= Convert.ToDateTime(filters.StartDate) && x.AuditCreateDate <= Convert.ToDateTime(filters.EndDate).AddDays(1));

                if (filters.Sort is null) filters.Sort = "Id";
                var items = await _orderingQuery.Ordering(filters, menuRoles, !(bool)filters.Download!).ToListAsync();

                response.IsSuccess = true;
                response.TotalRecords = await menuRoles.CountAsync();
                response.Data = _mapper.Map<IEnumerable<MenuRoleResponseDto>>(items);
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

        public async Task<BaseResponse<IEnumerable<SelectResponse>>> ListSelectMenuRoles()
        {
            var response = new BaseResponse<IEnumerable<SelectResponse>>();

            try
            {
                var menuRoles = await _context.MenuRoles
                                             .Include(x => x.Role)
                                             .Include(x => x.Menu)
                                             .ToListAsync();

                response.IsSuccess = menuRoles != null && menuRoles.Any();
                response.Data = response.IsSuccess ? _mapper.Map<IEnumerable<SelectResponse>>(menuRoles) : null;
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<MenuRoleResponseDto>> MenuRoleById(int menuRoleId)
        {
            var response = new BaseResponse<MenuRoleResponseDto>();

            try
            {
                var menuRole = await _context.MenuRoles
                   .Include(p => p.Menu).Include(x => x.Role)
                   .FirstOrDefaultAsync(p => p.Id == menuRoleId);

                response.IsSuccess = menuRole != null;
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
                response.Data = _mapper.Map<MenuRoleResponseDto>(menuRole);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<bool>> RegisterMenuRole(MenuRoleRequestDto requestDto)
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

                var exist = await GetByMenuRoleAsync(requestDto);
                if (exist.IsSuccess)
                {
                    response.IsSuccess = false;
                    response.Message = exist.Message;
                    return response;
                }

                var menu = _mapper.Map<MenuRole>(requestDto);
                response.Data = await _unitOfWork.MenuRole.RegisterAsync(menu);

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

        public async Task<BaseResponse<bool>> EditMenuRole(int menuRoleId, MenuRoleRequestDto requestDto)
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

                var meEdit = await MenuRoleById(menuRoleId);
                if (meEdit.Data is null)
                {
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                if (await _context.MenuRoles.AnyAsync(e => e.MenuId == requestDto.MenuId && e.RoleId == requestDto.RoleId && e.State == 1 && e.Id != requestDto.MenuRoleId))
                {
                    response.Message = ApplicationMessage.MESSAGE_UPDATE_REPEAT;
                    return response;
                }

                var menu = _mapper.Map<MenuRole>(requestDto);
                menu.Id = menuRoleId;
                var success = await _unitOfWork.MenuRole.EditAsync(menu);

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

        public async Task<BaseResponse<bool>> RemoveMenuRole(int menuRoleId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                if (menuRoleId <= 0)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_VALUE_NULL;
                    return response;
                }

                var menuRole = await MenuRoleById(menuRoleId);
                if (menuRole.Data is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                response.Data = await _unitOfWork.MenuRole.RemoveAsync(menuRoleId);
                response.IsSuccess = response.Data;
                response.Message = response.Data ? ApplicationMessage.MESSAGE_DELETE : ApplicationMessage.MESSAGE_FAILED;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<bool>> RecoverDeletedMenuRole(int menuRoleId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                var menuRole = await MenuRoleById(menuRoleId);

                if (menuRole.Data == null)
                {
                    return new BaseResponse<bool>
                    {
                        IsSuccess = false,
                        Message = ApplicationMessage.MESSAGE_QUERY_EMPTY
                    };
                }

                response.Data = await _unitOfWork.MenuRole.RecoverDeleteAsync(menuRoleId);
                response.IsSuccess = response.Data;
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_ACTIVATE : ApplicationMessage.MESSAGE_FAILED;
            }
            catch (Exception ex)
            {
                response = new BaseResponse<bool>
                {
                    IsSuccess = false,
                    Message = ApplicationMessage.MESSAGE_EXCEPTION
                };
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<MenuResponseDto>> GetByMenuRoleAsync(MenuRoleRequestDto requestDto)
        {
            var response = new BaseResponse<MenuResponseDto>();

            try
            {
                var menu = await _context.MenuRoles.FirstOrDefaultAsync(x => x.MenuId == requestDto.MenuId && x.RoleId == requestDto.RoleId && x.State == 1);

                if (menu != null)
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

    }
}
