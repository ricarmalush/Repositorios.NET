using WebApiScheduleControl.Application.Commons.Bases.Request;
using WebApiScheduleControl.Application.Commons.Bases.Response;
using WebApiScheduleControl.Application.Dtos.Vacation.Request;
using WebApiScheduleControl.Application.Dtos.Vacation.Response;

namespace WebApiScheduleControl.Application.Interfaces
{
    public interface IVacationApplication
    {
        Task<BaseResponse<IEnumerable<VacationResponseDto>>> ListVacations(BaseFiltersRequest filters);
        Task<BaseResponse<VacationResponseDto>> VacationById(int vacationId);
        Task<BaseResponse<VacationResponseDto>> GetByVacations(VacationRequestDto requestDto);
        Task<BaseResponse<bool>> RegisterVacation(VacationRequestDto requestDto);
        Task<BaseResponse<bool>> EditVacation(int vacationId, VacationRequestDto requestDto);
        Task<BaseResponse<bool>> RemoveVacation(int vacationId);
        Task<BaseResponse<bool>> RecoverDeletedVacation(int vacationId);
    }
}
