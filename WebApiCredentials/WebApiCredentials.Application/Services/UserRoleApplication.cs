using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WatchDog;
using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Commons.Ordering;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.UserRole.Request;
using WebApiCredentials.Application.Dtos.UserRole.Response;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Application.Validators;
using WebApiCredentials.CrossCutting;
using WebApiCredentials.Domain.Entities;
using WebApiCredentials.Infrastructure.Persistences.Contexts;
using WebApiCredentials.Infrastructure.Persistences.Interfaces;

namespace WebApiCredentials.Application.Services
{
    public class UserRoleApplication : IUserRoleApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly UserRoleValidator _validationRules;
        private readonly IOrderingQuery _orderingQuery;
        private readonly ApiCredentialsContext _context;

        public UserRoleApplication(IUnitOfWork unitOfWork, IMapper mapper, UserRoleValidator validationRules, IOrderingQuery orderingQuery, ApiCredentialsContext context)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _validationRules = validationRules;
            _orderingQuery = orderingQuery;
            _context = context;
        }

        public async Task<BaseResponse<IEnumerable<UserRoleResponseDto>>> ListUserRole(BaseFiltersRequest filters)
        {
            var response = new BaseResponse<IEnumerable<UserRoleResponseDto>>();

            try
            {
                var userRole = _unitOfWork.UserRole.GetAllQueryable();

                if (filters.NumFilter is not null && !string.IsNullOrEmpty(filters.TextFilter))
                {
                    switch (filters.NumFilter)
                    {
                        case 1:
                            userRole = userRole.Where(x => x.User!.Name!.Contains(filters.TextFilter) ||
                                                      x.User.LastName1!.Contains(filters.TextFilter) ||
                                                      x.User.LastName2!.Contains(filters.TextFilter));
                            break;
                        case 2:
                            userRole = userRole.Where(x => x.Role!.Name!.Contains(filters.TextFilter));                                                
                            break;
                    }
                }

                if (filters.StateFilter is not null)
                {
                    userRole = userRole.Where(x => x.State.Equals(filters.StateFilter));
                }

                if (!string.IsNullOrEmpty(filters.StartDate) && !string.IsNullOrEmpty(filters.EndDate))
                {
                    userRole = userRole.Where(x => x.AuditCreateDate >= Convert.ToDateTime(filters.StartDate) && x.AuditCreateDate <= Convert.ToDateTime(filters.EndDate).AddDays(1));
                }

                if (filters.Sort is null) filters.Sort = "Id";
                var items = await _orderingQuery.Ordering(filters, userRole, !(bool)filters.Download!).Include(x => x.Role).Include(x => x.User).ToListAsync();

                response.IsSuccess = true;
                response.TotalRecords = await userRole.CountAsync();
                response.Data = _mapper.Map<IEnumerable<UserRoleResponseDto>>(items);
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

        public async Task<BaseResponse<IEnumerable<SelectResponse>>> ListSelectUserRoles()
        {
            var response = new BaseResponse<IEnumerable<SelectResponse>>();

            try
            {
                var userRole = await _context.UserRoles.Include(x => x.Role).Include(x => x.User).ToListAsync();

                if (userRole is not null)
                {
                    response.IsSuccess = true;
                    response.Data = _mapper.Map<IEnumerable<SelectResponse>>(userRole);
                    response.Message = ApplicationMessage.MESSAGE_QUERY;
                }
                else
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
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

        public async Task<BaseResponse<UserRoleResponseDto>> UserRoleById(int userRoleId)
        {
            var response = new BaseResponse<UserRoleResponseDto>();

            try
            {
                var user = await _context.UserRoles
                    .Include(ur => ur.User)
                    .Include(ur => ur.Role)
                    .FirstOrDefaultAsync(ur => ur.Id == userRoleId);

                response.IsSuccess = user != null;
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
                response.Data = response.IsSuccess ? _mapper.Map<UserRoleResponseDto>(user) : null;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }


        public async Task<BaseResponse<bool>> RegisterUserRole(UserRoleRequestDto requestDto)
        {
            var response = new BaseResponse<bool>();

            try
            {
                var validationResult = await _validationRules.ValidateAsync(requestDto);
                if (!validationResult.IsValid)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_VALIDATE;
                    response.Errors = validationResult.Errors;
                    return response;
                }

                var existing = await _context.UserRoles.AnyAsync(x => x.UserId == requestDto.UserId);
                if (existing)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_EXISTS;
                    return response;
                }

                var userRole = _mapper.Map<UserRole>(requestDto);
                response.Data = await _unitOfWork.UserRole.RegisterAsync(userRole);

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

        public async Task<BaseResponse<bool>> EditUserRole(int userRoleId, UserRoleRequestDto requestDto)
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


                var useEdit = await UserRoleById(userRoleId);
                if (useEdit.Data is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                if (await _context.UserRoles.AnyAsync(x => x.UserId == requestDto.UserId && x.RoleId == requestDto.RoleId && x.State == 1 && x.Id != requestDto.UserRoleId))
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_UPDATE_REPEAT;
                    return response;
                }

                var userRole = _mapper.Map<UserRole>(requestDto);
                userRole.Id = userRoleId;
                response.Data = await _unitOfWork.UserRole.EditAsync(userRole);

                response.IsSuccess = response.Data;
                response.Message = response.Data ? ApplicationMessage.MESSAGE_UPDATE : ApplicationMessage.MESSAGE_FAILED;

            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<bool>> RemoveUserRole(int userRoleId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                if (userRoleId <= 0)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_VALUE_NULL;
                    return response;
                }

                var userRole = await UserRoleById(userRoleId);
                if (userRole.Data is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                var relatedUser = await _unitOfWork.User.GetAllQueryable()
                    .AnyAsync(c => c.UserRoles.Any(uc => uc.UserId == userRole.Data.UserId));

                if (relatedUser)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_RELATED;
                }
                else
                {
                    response.Data = await _unitOfWork.UserRole.RemoveAsync(userRoleId);
                    response.IsSuccess = response.Data;
                    response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_DELETE : ApplicationMessage.MESSAGE_FAILED;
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
        public async Task<BaseResponse<bool>> RecoverDeletedUserRole(int userRoleId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                var userRoleResponse = await UserRoleById(userRoleId);
                if (!userRoleResponse.IsSuccess)
                {
                    response.IsSuccess = false;
                    response.Message = userRoleResponse.Message;
                    return response;
                }

                response.Data = await _unitOfWork.UserRole.RecoverDeleteAsync(userRoleId);
                response.IsSuccess = response.Data;
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_ACTIVATE : ApplicationMessage.MESSAGE_FAILED;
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
