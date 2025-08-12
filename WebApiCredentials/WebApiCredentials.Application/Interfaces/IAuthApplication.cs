using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Dtos.User.Request;

namespace WebApiCredentials.Application.Interfaces
{
    public interface IAuthApplication
    {
        Task<BaseResponse<string>> Login(TokenRequestDto requestDto, string authType);
        Task<BaseResponse<string>> LoginWithGoogle(string credentials, string authType);
    }
}