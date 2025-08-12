using WebApiScheduleControl.Application.Commons.Bases.Request;
using WebApiScheduleControl.Application.Commons.Bases.Response;
using WebApiScheduleControl.Application.Commons.Select.Response;
using WebApiScheduleControl.Application.Dtos.Holiday.Request;
using WebApiScheduleControl.Application.Dtos.Holiday.Response;

namespace WebApiScheduleControl.Application.Interfaces
{
    public interface IHolidayApplication
    {
        Task<BaseResponse<IEnumerable<HolidayResponseDto>>> ListHolidays(BaseFiltersRequest filters);
        Task<BaseResponse<IEnumerable<SelectResponseHolidays>>> ListSelectHolidays();
        Task<BaseResponse<HolidayResponseDto>> HolidayById(int holidayId);
        Task<BaseResponse<HolidayResponseDto>> GetByNameAsync(string name);
        Task<BaseResponse<bool>> RegisterHoliday(HolidayRequestDto requestDto);
        Task<BaseResponse<bool>> EditHoliday(int holidayId, HolidayRequestDto requestDto);
        Task<BaseResponse<bool>> RemoveHoliday(int holidayId);
        Task<BaseResponse<bool>> RecoverDeletedHoliday(int holidayId);
    }
}
