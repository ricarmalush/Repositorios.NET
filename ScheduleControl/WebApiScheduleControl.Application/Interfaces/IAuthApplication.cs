using WebApiScheduleControl.Application.Commons.Bases.Response;
using WebApiScheduleControl.Application.Dtos.SigningUp.Response;
using WebApiScheduleControl.Application.Dtos.UserToken.Request;
using WebApiScheduleControl.Domain.Entities;

namespace WebApiScheduleControl.Application.Interfaces
{
    public interface IAuthApplication
    {
        Task<BaseResponse<string>> Login(TokenRequestDto requestDto, string authType);
        Task<User> GetUser(int? UserId);
        Task<User> IdUser(string name);
        Task<ProComResponse> GetProvice_Community_Name(int provinceId, int communityId);
    }
}
