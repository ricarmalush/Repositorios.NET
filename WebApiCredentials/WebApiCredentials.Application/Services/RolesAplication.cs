using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WatchDog;
using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Commons.Ordering;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.Roles.Request;
using WebApiCredentials.Application.Dtos.Roles.Response;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Application.Validators;
using WebApiCredentials.CrossCutting;
using WebApiCredentials.Domain.Entities;
using WebApiCredentials.Infrastructure.Persistences.Contexts;
using WebApiCredentials.Infrastructure.Persistences.Interfaces;

namespace WebApiCredentials.Application.Services
{
    public class RolesAplication : IRolesAplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly RoleValidator _validationRules;
        private readonly IOrderingQuery _orderingQuery;
        private readonly ApiCredentialsContext _context;

        public RolesAplication(IUnitOfWork unitOfWork, IMapper mapper, RoleValidator validationRules, IOrderingQuery orderingQuery, ApiCredentialsContext context)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _validationRules = validationRules;
            _orderingQuery = orderingQuery;
            _context = context;
        }

        public async Task<BaseResponse<IEnumerable<RoleResponseDto>>> ListRoles(BaseFiltersRequest filters)
        {
            var response = new BaseResponse<IEnumerable<RoleResponseDto>>();

            try
            {
                var roles = _unitOfWork.Role.GetAllQueryable();

                if (filters.NumFilter is not null && !string.IsNullOrEmpty(filters.TextFilter))
                {
                    switch (filters.NumFilter)
                    {
                        case 1:
                            roles = roles.Where(x => x.Name!.Contains(filters.TextFilter));
                            break;
                    }
                }

                if (filters.StateFilter is not null)
                    roles = roles.Where(x => x.State.Equals(filters.StateFilter));

                if (!string.IsNullOrEmpty(filters.StartDate) && !string.IsNullOrEmpty(filters.EndDate))
                    roles = roles.Where(x => x.AuditCreateDate >= Convert.ToDateTime(filters.StartDate) && x.AuditCreateDate <= Convert.ToDateTime(filters.EndDate).AddDays(1));

                if (filters.Sort is null) filters.Sort = "Id";
                var items = await _orderingQuery.Ordering(filters, roles, !(bool)filters.Download!).ToListAsync();

                response.IsSuccess = true;
                response.TotalRecords = await roles.CountAsync();
                response.Data = _mapper.Map<IEnumerable<RoleResponseDto>>(items);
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

        public async Task<BaseResponse<IEnumerable<SelectResponse>>> ListSelectRoles()
        {
            var response = new BaseResponse<IEnumerable<SelectResponse>>();

            try
            {
                var roles = await _unitOfWork.Role.GetAllAsync();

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

        public async Task<BaseResponse<RoleResponseDto>> RoleById(int roleId)
        {
            var response = new BaseResponse<RoleResponseDto>();

            try
            {
                var role = await _unitOfWork.Role.GetByIdAsync(roleId);

                response.IsSuccess = role != null;
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
                response.Data = _mapper.Map<RoleResponseDto>(role);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<bool>> RegisterRoles(RoleRequestDto requestDto)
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

                var role = _mapper.Map<Role>(requestDto);
                response.Data = await _unitOfWork.Role.RegisterAsync(role);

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

        public async Task<BaseResponse<bool>> EditRole(int roleId, RoleRequestDto requestDto)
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

                var roEdit = await RoleById(roleId);
                if (roEdit.Data is null)
                {
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                if (roEdit.Data.Name != requestDto.Name && await _context.Roles.AnyAsync(e => e.Name == requestDto.Name && e.State == 1))
                {
                    response.Message = ApplicationMessage.MESSAGE_UPDATE_REPEAT;
                    return response;
                }

                if (roEdit.Data.UserCompany.Count != 0 && requestDto.State == 0)
                {
                    response.Message = ApplicationMessage.MESSAGE_UPDATE_INACTIVE;
                    return response;
                }

                var role = _mapper.Map<Role>(requestDto);
                role.Id = roleId;
                var success = await _unitOfWork.Role.EditAsync(role);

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

        public async Task<BaseResponse<bool>> RemoveRole(int roleId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                if (roleId <= 0)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_VALUE_NULL;
                    return response;
                }

                var role = await RoleById(roleId);
                if (role.Data is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                var relatedRole = await _unitOfWork.Role.GetAllQueryable()
                    .AnyAsync(uc => uc.UserRoles!.Any(d => d.RoleId == roleId));

                if (relatedRole)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_RELATED;
                }
                else
                {
                    response.Data = await _unitOfWork.Role.RemoveAsync(roleId);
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

        public async Task<BaseResponse<RoleResponseDto>> GetByNameAsync(string name)
        {
            var response = new BaseResponse<RoleResponseDto>();

            try
            {
                var role = await _unitOfWork.Role.GetByNameAsync(name);

                if (role.Any())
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

        public async Task<BaseResponse<bool>> RecoverDeletedRole(int roleId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                var role = await RoleById(roleId);

                if (role.Data is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                }
                else
                {
                    response.Data = await _unitOfWork.Role.RecoverDeleteAsync(roleId);
                    response.IsSuccess = response.Data;
                    response.Message = response.Data ? ApplicationMessage.MESSAGE_ACTIVATE : ApplicationMessage.MESSAGE_FAILED;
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
