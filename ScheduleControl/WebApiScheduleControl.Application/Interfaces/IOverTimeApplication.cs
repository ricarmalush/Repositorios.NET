using WebApiScheduleControl.Application.Commons.Bases.Request;
using WebApiScheduleControl.Application.Commons.Bases.Response;
using WebApiScheduleControl.Application.Dtos.OverTime.Request;
using WebApiScheduleControl.Application.Dtos.OverTime.Response;

namespace WebApiScheduleControl.Application.Interfaces
{
    public interface IOverTimeApplication
    {
        Task<BaseResponse<IEnumerable<OverTimeResponseDto>>> ListOverTime(BaseFiltersRequest filters);
    }
}
