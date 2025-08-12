using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using WatchDog;
using WebApiScheduleControl.Application.Commons.Bases.Request;
using WebApiScheduleControl.Application.Commons.Bases.Response;
using WebApiScheduleControl.Application.Commons.Ordering;
using WebApiScheduleControl.Application.Dtos.AnnualLeaveBalances.Request;
using WebApiScheduleControl.Application.Dtos.AnnualLeaveBalances.Response;
using WebApiScheduleControl.Application.Helpers;
using WebApiScheduleControl.Application.Interfaces;
using WebApiScheduleControl.Application.Validators;
using WebApiScheduleControl.CrossCutting;
using WebApiScheduleControl.Domain.Entities;
using WebApiScheduleControl.Infrastructure.Persistences.Contexts;
using WebApiScheduleControl.Infrastructure.Persistences.Interfaces;

namespace WebApiScheduleControl.Application.Services
{
    public class AnnualLeaveBalanceApplication : IAnnualLeaveBalanceApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAuthApplication _authApplication;
        private readonly AnnualLeaveBalanceValidator _validationRules;
        private readonly IOrderingQuery _orderingQuery;
        private readonly ApiScheduleControlContext _context;

        public AnnualLeaveBalanceApplication(IUnitOfWork unitOfWork, IMapper mapper, IAuthApplication authApplication, AnnualLeaveBalanceValidator validationRules, IOrderingQuery orderingQuery, ApiScheduleControlContext context)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _authApplication = authApplication;
            _validationRules = validationRules;
            _orderingQuery = orderingQuery;
            _context = context;
        }

        public async Task<BaseResponse<IEnumerable<AnnualLeaveBalanceResponseDto>>> ListAnnualLeaveBalances(BaseFiltersRequest filters)
        {
            var response = new BaseResponse<IEnumerable<AnnualLeaveBalanceResponseDto>>();

            try
            {
                var annualLeaveBalance = _unitOfWork.AnnualLeaveBalance.GetAllQueryable();

                // Aplicar filtros
                if (!string.IsNullOrEmpty(filters.TextFilter))
                {
                    annualLeaveBalance = filters.NumFilter switch
                    {
                        1 => annualLeaveBalance.Where(c => c.Anyo.ToString().Contains(filters.TextFilter)),
                        2 => annualLeaveBalance.Where(c => c.DaysAvailable.ToString().Contains(filters.TextFilter)),
                        _ => annualLeaveBalance
                    };
                }

                if (filters.StateFilter is not null)
                    annualLeaveBalance = annualLeaveBalance.Where(x => x.State == filters.StateFilter);

                if (!string.IsNullOrEmpty(filters.StartDate) && !string.IsNullOrEmpty(filters.EndDate))
                {
                    var startDate = Convert.ToDateTime(filters.StartDate);
                    var endDate = Convert.ToDateTime(filters.EndDate).AddDays(1);
                    annualLeaveBalance = annualLeaveBalance.Where(x => x.AuditCreateDate >= startDate && x.AuditCreateDate < endDate);
                }

                // Ordenar y paginar
                if (filters.Sort is null)
                    filters.Sort = "Id";

                var items = await _orderingQuery.Ordering(filters, annualLeaveBalance, !(bool)filters.Download!).ToListAsync();

                response.IsSuccess = true;
                foreach (var item in annualLeaveBalance)
                {
                    var user = await _authApplication.GetUser(item.UserId);
                    item.Users.Add(user);
                }
                response.TotalRecords = await annualLeaveBalance.CountAsync();
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
                response.Data = _mapper.Map<IEnumerable<AnnualLeaveBalanceResponseDto>>(items);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<AnnualLeaveBalanceResponseDto>> AnnualLeaveBalancesById(int annualLeaveBalanceId)
        {
            var response = new BaseResponse<AnnualLeaveBalanceResponseDto>();

            try
            {
                var annual = await _context.AnnualLeaveBalances.FirstOrDefaultAsync(x => x.Id == annualLeaveBalanceId && x.AuditDeleteDate == null);

                if (annual is null)
                    response.Message = ApplicationMessage.MESSAGE_ELEMENT_NULL;
                else
                {
                    response.IsSuccess = annual != null;

                    var user = await _authApplication.GetUser(annual!.UserId);
                    annual.Users.Add(user);

                    response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    response.Data = _mapper.Map<AnnualLeaveBalanceResponseDto>(annual);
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

        public async Task<BaseResponse<AnnualLeaveBalanceResponseDto>> GetByAnyioUserAsync(AnnualLeaveBalanceRequestDto requestDto)
        {
            var response = new BaseResponse<AnnualLeaveBalanceResponseDto>();

            try
            {
                var annualLeaveExists = await _context.AnnualLeaveBalances
                    .FirstOrDefaultAsync(x => x.UserId == requestDto.UserId && x.Anyo == requestDto.Anyo && x.State == 1);

                response.IsSuccess = annualLeaveExists != null;
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_EXISTS : string.Empty;

            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }
        public async Task<BaseResponse<bool>> RegisterAnnualLeaveBalances(AnnualLeaveBalanceRequestDto requestDto)
        {
            var response = new BaseResponse<bool>();

            try
            {
                await ValidationHelper.HandleValidationResult(_validationRules, requestDto);

                var annualLeave = _mapper.Map<AnnualLeaveBalance>(requestDto);
                response.Data = await _unitOfWork.AnnualLeaveBalance.RegisterAsync(annualLeave);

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

        public async Task<BaseResponse<bool>> EditAnnualLeaveBalances(int annualLeaveBalanceId, AnnualLeaveBalanceRequestDto requestDto)
        {
            var response = new BaseResponse<bool>();

            try
            {
                // Validación de la solicitud
                await ValidationHelper.HandleValidationResult(_validationRules, requestDto);

                var coEdit = await _context.AnnualLeaveBalances
                                .FirstOrDefaultAsync(x => x.Id == annualLeaveBalanceId && x.AuditDeleteDate == null);

                if (coEdit is null)
                {
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                var user = await _context.AnnualLeaveBalances.FirstOrDefaultAsync(x => x.Id == annualLeaveBalanceId && x.Anyo == requestDto.Anyo && x.State == 1);

                if (user != null && requestDto.UserId != user.UserId && user.State == 1)
                {
                    response.Message = ApplicationMessage.MESSAGE_UPDATE_REPEAT;
                    return response;
                }

                var annualLeaveBalance = _mapper.Map<AnnualLeaveBalance>(requestDto);
                annualLeaveBalance.Id = annualLeaveBalanceId;
                var success = await _unitOfWork.AnnualLeaveBalance.EditAsync(annualLeaveBalance);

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

        public async Task<BaseResponse<bool>> RemoveAnnualLeaveBalances(int annualLeaveBalanceId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                if (annualLeaveBalanceId <= 0)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_VALUE_NULL;
                    return response;
                }

                response.Data = await _unitOfWork.AnnualLeaveBalance.RemoveAsync(annualLeaveBalanceId);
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

        public async Task<BaseResponse<bool>> RecoverDeletedAnnualLeaveBalances(int annualLeaveBalanceId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                var annual = await _context.AnnualLeaveBalances.FirstOrDefaultAsync(x => x.Id == annualLeaveBalanceId && x.AuditDeleteDate != null);
                if (annual is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                response.Data = await _unitOfWork.AnnualLeaveBalance.RecoverDeleteAsync(annualLeaveBalanceId);
                response.IsSuccess = response.Data;
                response.Message = response.Data ? ApplicationMessage.MESSAGE_ACTIVATE : ApplicationMessage.MESSAGE_FAILED;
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
