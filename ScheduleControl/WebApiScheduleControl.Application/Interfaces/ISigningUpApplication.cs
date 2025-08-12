using WebApiScheduleControl.Application.Commons.Bases.Request;
using WebApiScheduleControl.Application.Commons.Bases.Response;
using WebApiScheduleControl.Application.Dtos.SigningUp.Request;
using WebApiScheduleControl.Application.Dtos.SigningUp.Response;
using WebApiScheduleControl.Utilities.Static;

namespace WebApiScheduleControl.Application.Interfaces
{
    public interface ISigningUpApplication
    {
        Task<BaseResponse<IEnumerable<SigningUpResponseDto>>> ListSigning(BaseFiltersRequest filters);
        Task<BaseResponse<SigningUpResponseDto>> SigningById(int SigningId);
        Task<BaseResponse<bool>> RegisterSigning(SigningUpRequestDto requestDto);
        Task<BaseResponse<bool>> SaveOvertimeHours(SigningUpRequestDto requestDto);
        Task<BaseResponse<bool>> EditSigning(int SigningId, SigningUpRequestDto requestDto);
        Task<BaseResponse<bool>> RemoveSigning(int SigningId);
        Task<BaseResponse<AccessPointResponseDto>> GetAccessPoint(AccessPointRequestDto requestDto);
        Task<BaseResponse<List<SelectAccessPointResponseDto>>> SelectAccessPoint(AccessPointSelectRequestDto requestDto);

        //Comprobaciones exclusivas para la App
        Task<EstadoJornada> GetActualState(int UserId);

    }
}
