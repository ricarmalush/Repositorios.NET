using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WatchDog;
using WebApiScheduleControl.Application.Commons.Bases.Request;
using WebApiScheduleControl.Application.Commons.Bases.Response;
using WebApiScheduleControl.Application.Commons.Ordering;
using WebApiScheduleControl.Application.Commons.Select.Response;
using WebApiScheduleControl.Application.Dtos.Holiday.Request;
using WebApiScheduleControl.Application.Dtos.Holiday.Response;
using WebApiScheduleControl.Application.Helpers;
using WebApiScheduleControl.Application.Interfaces;
using WebApiScheduleControl.Application.Validators;
using WebApiScheduleControl.CrossCutting;
using WebApiScheduleControl.Domain.Entities;
using WebApiScheduleControl.Infrastructure.Persistences.Contexts;
using WebApiScheduleControl.Infrastructure.Persistences.Interfaces;

namespace WebApiScheduleControl.Application.Services
{
    public class HolidayApplication : IHolidayApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly HolidayValidator _validationRules;
        private readonly IOrderingQuery _orderingQuery;
        private readonly ApiScheduleControlContext _context;

        public HolidayApplication(IUnitOfWork unitOfWork, IMapper mapper, HolidayValidator validationRules, IOrderingQuery orderingQuery, ApiScheduleControlContext context)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _validationRules = validationRules;
            _orderingQuery = orderingQuery;
            _context = context;
        }

        public async Task<BaseResponse<IEnumerable<HolidayResponseDto>>> ListHolidays(BaseFiltersRequest filters)
        {
            var response = new BaseResponse<IEnumerable<HolidayResponseDto>>();

            try
            {
                var holidays = _unitOfWork.Holiday.GetAllQueryable();

                // Aplicar filtros
                if (!string.IsNullOrEmpty(filters.TextFilter))
                    holidays = holidays.Where(x => x.HolidayName!.Contains(filters.TextFilter));

                if (filters.StateFilter is not null)
                    holidays = holidays.Where(x => x.State == filters.StateFilter);

                if (!string.IsNullOrEmpty(filters.StartDate) && !string.IsNullOrEmpty(filters.EndDate))
                {
                    var startDate = Convert.ToDateTime(filters.StartDate);
                    var endDate = Convert.ToDateTime(filters.EndDate).AddDays(1);
                    holidays = holidays.Where(x => x.AuditCreateDate >= startDate && x.AuditCreateDate < endDate);
                }

                // Ordenar y paginar
                if (filters.Sort is null)
                    filters.Sort = "Id";

                var items = await _orderingQuery.Ordering(filters, holidays, !(bool)filters.Download!).ToListAsync();

                // Construir la respuesta
                response.IsSuccess = true;
                response.TotalRecords = await holidays.CountAsync();
                response.Data = _mapper.Map<IEnumerable<HolidayResponseDto>>(items);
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

        public async Task<BaseResponse<IEnumerable<SelectResponseHolidays>>> ListSelectHolidays()
        {
            var response = new BaseResponse<IEnumerable<SelectResponseHolidays>>();

            try
            {
                var holidays = await _unitOfWork.Holiday.GetAllAsync();

                response.IsSuccess = holidays != null;
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
                response.Data = _mapper.Map<IEnumerable<SelectResponseHolidays>>(holidays);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<HolidayResponseDto>> HolidayById(int holidayId)
        {
            var response = new BaseResponse<HolidayResponseDto>();

            try
            {
                var holiday = await _unitOfWork.Holiday.GetByIdAsync(holidayId);

                response.IsSuccess = holiday != null;
                response.Message = response.IsSuccess ? ApplicationMessage.MESSAGE_QUERY : ApplicationMessage.MESSAGE_QUERY_EMPTY;
                response.Data = _mapper.Map<HolidayResponseDto>(holiday);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        public async Task<BaseResponse<bool>> RegisterHoliday(HolidayRequestDto requestDto)
        {
            var response = new BaseResponse<bool>();

            try
            {
                await ValidationHelper.HandleValidationResult(_validationRules, requestDto);

                var exist = await GetByNameAsync(requestDto.HolidayName);
                if (exist.IsSuccess)
                {
                    response.IsSuccess = false;
                    response.Message = exist.Message;
                    return response;
                }

                var holiday = _mapper.Map<Holiday>(requestDto);
                response.Data = await _unitOfWork.Holiday.RegisterAsync(holiday);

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
        public async Task<BaseResponse<bool>> EditHoliday(int holidayId, HolidayRequestDto requestDto)
        {
            var response = new BaseResponse<bool>();

            try
            {
                // Validación de la solicitud
                await ValidationHelper.HandleValidationResult(_validationRules, requestDto);

                var coEdit = await HolidayById(holidayId);
                if (coEdit.Data is null)
                {
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                if (coEdit.Data.HolidayName != requestDto.HolidayName && await _context.Holidays.AnyAsync(e => e.HolidayName == requestDto.HolidayName && e.State == 1))
                {
                    response.Message = ApplicationMessage.MESSAGE_UPDATE_REPEAT;
                    return response;
                }

                var holiday = _mapper.Map<Holiday>(requestDto);
                holiday.Id = holidayId;
                var success = await _unitOfWork.Holiday.EditAsync(holiday);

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
        public async Task<BaseResponse<bool>> RemoveHoliday(int holidayId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                if (holidayId <= 0)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_VALUE_NULL;
                    return response;
                }

                response.Data = await _unitOfWork.Holiday.RemoveAsync(holidayId);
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
        public async Task<BaseResponse<HolidayResponseDto>> GetByNameAsync(string name)
        {
            var response = new BaseResponse<HolidayResponseDto>();

            try
            {
                var holidayExists = await _context.Holidays.AnyAsync(x => x.HolidayName!.Equals(name) && x.State == 1);

                response.IsSuccess = holidayExists;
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
        public async Task<BaseResponse<bool>> RecoverDeletedHoliday(int holidayId)
        {
            var response = new BaseResponse<bool>();

            try
            {
                var holiday = await HolidayById(holidayId);
                if (holiday.Data is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_QUERY_EMPTY;
                    return response;
                }

                response.Data = await _unitOfWork.Holiday.RecoverDeleteAsync(holidayId);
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
