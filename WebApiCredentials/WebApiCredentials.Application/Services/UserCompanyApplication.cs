using AutoMapper;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using WatchDog;
using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Commons.Ordering;
using WebApiCredentials.Application.Dtos.UserCompany.Request;
using WebApiCredentials.Application.Dtos.UserCompany.Response;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Application.Validators;
using WebApiCredentials.CrossCutting;
using WebApiCredentials.Domain.Entities;
using WebApiCredentials.Infrastructure.Persistences.Contexts;
using WebApiCredentials.Infrastructure.Persistences.Interfaces;

namespace WebApiCredentials.Application.Services
{
    public class UserCompanyApplication : IUserCompanyApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly UserCompanyValidator _validationRules;
        private readonly ApiCredentialsContext _context;
        private readonly IOrderingQuery _orderingQuery;

        public UserCompanyApplication(IUnitOfWork unitOfWork, IMapper mapper, UserCompanyValidator validationRules, ApiCredentialsContext context, IOrderingQuery orderingQuery)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _validationRules = validationRules;
            _context = context;
            _orderingQuery = orderingQuery;
        }

        public async Task<BaseResponse<IEnumerable<UserCompanyResponseDto>>> ListUserCompanies(BaseFiltersRequest filters)
        {
            var response = new BaseResponse<IEnumerable<UserCompanyResponseDto>>();

            try
            {
                var query = _unitOfWork.UserCompany.GetAllQueryable()
                    .AsNoTracking()
                    .Include(uc => uc.User)
                    .Include(uc => uc.Department)
                    .Include(uc => uc.Companies)
                    .Select(userCompany => userCompany);


                if (!string.IsNullOrEmpty(filters.TextFilter))
                {
                    query = filters.NumFilter switch
                    {
                        1 => query.Where(c => c.User != null && c.User.Name.Contains(filters.TextFilter)),
                        2 => query.Where(c => c.Companies != null && c.Companies.Name.Contains(filters.TextFilter)),
                        3 => query.Where(c => c.Department != null && c.Department.Name.Contains(filters.TextFilter)),
                        _ => query
                    };
                }

                if (filters.StateFilter is not null)
                    query = query.Where(c => c.State == filters.StateFilter);

                if (!string.IsNullOrEmpty(filters.StartDate) && !string.IsNullOrEmpty(filters.EndDate))
                {
                    var startDate = Convert.ToDateTime(filters.StartDate);
                    var endDate = Convert.ToDateTime(filters.EndDate).AddDays(1);
                    query = query.Where(x => x.AuditCreateDate >= startDate && x.AuditCreateDate < endDate);
                }

                filters.Sort ??= "Id";

                var orderedQuery = _orderingQuery.Ordering(filters, query, !(bool)filters.Download!);
                var items = await orderedQuery.ToListAsync();

                response.IsSuccess = true;
                response.TotalRecords = await query.CountAsync();
                response.Data = _mapper.Map<IEnumerable<UserCompanyResponseDto>>(items);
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

        public async Task<BaseResponse<UserCompanyResponseDto>> UserCompanyById(int userCompanyId)
        {
            var response = new BaseResponse<UserCompanyResponseDto>();

            try
            {
                var user = await _context.UserCompany
                .Include(x => x.User)
                .Include(x => x.Department)
                .Include(x => x.Companies).FirstOrDefaultAsync(x => x.Id == userCompanyId);

                response.IsSuccess = user != null;
                response.Data = user != null ? _mapper.Map<UserCompanyResponseDto>(user) : null;
                response.Message = user != null ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;

            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }
        public async Task<BaseResponse<bool>> RegisterUserCompany(UserCompanyRequestDto requestDto)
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

                var existing = await _context.UserCompany.AnyAsync(x => x.UserId == requestDto.UserId && x.CompanyId == requestDto.CompanyId && x.DepartmentId == requestDto.DepartmentId);
                if (existing)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_EXISTS;
                    return response;
                }

                var user = _mapper.Map<UserCompany>(requestDto);
                response.Data = await _unitOfWork.UserCompany.RegisterAsync(user);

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

        public async Task<BaseResponse<bool>> EditUserCompany(int userCompanyId, UserCompanyRequestDto requestDto)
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

                var userEdit = await UserCompanyById(userCompanyId);

                if (userEdit.Data is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                // Verificar si el registro actual está siendo actualizado
                if (userEdit.Data.UserId != requestDto.UserId ||
                    userEdit.Data.DepartmentId != requestDto.DepartmentId ||
                    userEdit.Data.CompanyId != requestDto.CompanyId)
                {
                    // Buscar si existe algún otro registro duplicado
                    bool duplicateRecord = await _context.Companies.AnyAsync(e =>
                        e.UserCompanies.Any(x => x.Id != userCompanyId) && // Excluir el registro actual por su ID
                        e.UserCompanies.Any(x => x.UserId == requestDto.UserId) &&
                        e.UserCompanies.Any(x => x.DepartmentId == requestDto.DepartmentId) &&
                        e.UserCompanies.Any(x => x.CompanyId == requestDto.CompanyId) &&
                        e.State == 1);

                    if (duplicateRecord)
                    {
                        response.Message = ApplicationMessage.MESSAGE_UPDATE_REPEAT;
                        return response;
                    }
                }

                var user = _mapper.Map<UserCompany>(requestDto);
                user.Id = userCompanyId;
                response.Data = await _unitOfWork.UserCompany.EditAsync(user);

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

        public async Task<BaseResponse<bool>> RemoveUserCompany(int userCompanyId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                if (userCompanyId <= 0)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_VALUE_NULL;
                    return response;
                }

                var user = await UserCompanyById(userCompanyId);

                if (user.Data is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                }
                else
                {
                    response.Data = await _unitOfWork.UserCompany.RemoveAsync(userCompanyId);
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

        public async Task<BaseResponse<bool>> RecoverDeletedUserCompany(int userCompanyId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                var user = await UserCompanyById(userCompanyId);

                if (user.Data is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                response.Data = await _unitOfWork.UserCompany.RecoverDeleteAsync(userCompanyId);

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
