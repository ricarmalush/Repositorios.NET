using WebApiScheduleControl.Application.Commons.Bases.Request;
using WebApiScheduleControl.Application.Commons.Bases.Response;
using WebApiScheduleControl.Application.Dtos.AnnualLeaveBalances.Request;
using WebApiScheduleControl.Application.Dtos.AnnualLeaveBalances.Response;

namespace WebApiScheduleControl.Application.Interfaces
{
    public interface IAnnualLeaveBalanceApplication
    {
        Task<BaseResponse<IEnumerable<AnnualLeaveBalanceResponseDto>>> ListAnnualLeaveBalances(BaseFiltersRequest filters);
        Task<BaseResponse<AnnualLeaveBalanceResponseDto>> AnnualLeaveBalancesById(int annualLeaveBalanceId);
        Task<BaseResponse<bool>> RegisterAnnualLeaveBalances(AnnualLeaveBalanceRequestDto requestDto);
        Task<BaseResponse<bool>> EditAnnualLeaveBalances(int annualLeaveBalanceId, AnnualLeaveBalanceRequestDto requestDto);
        Task<BaseResponse<bool>> RemoveAnnualLeaveBalances(int annualLeaveBalanceId);
        Task<BaseResponse<bool>> RecoverDeletedAnnualLeaveBalances(int annualLeaveBalanceId);
    }
}
