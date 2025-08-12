using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.Community.Request;
using WebApiCredentials.Application.Dtos.Community.Response;
using WebApiCredentials.Application.Dtos.Province.Response;

namespace WebApiCredentials.Application.Interfaces
{
    public interface ICommunityApplication
    {
        Task<BaseResponse<IEnumerable<CommunityResponseDto>>> ListCommunities(BaseFiltersRequest filters);
        Task<BaseResponse<IEnumerable<SelectResponse>>> ListSelectCommunities();
        Task<BaseResponse<CommunityResponseDto>> CommunityById(int communityId);
        Task<BaseResponse<IEnumerable<CommunityByProvinceResponse>>> CommunityByProvince(int provinceId);
        Task<BaseResponse<CommunityResponseDto>> GetByNameAsync(string name);
        Task<BaseResponse<bool>> RegisterCommunity(CommunityRequestDto requestDto);
        Task<BaseResponse<bool>> EditCommunity(int communityId, CommunityRequestDto requestDto);
        Task<BaseResponse<bool>> RemoveCommunity(int communityId);
        Task<BaseResponse<bool>> RecoverDeletedCommunity(int communityId);
    }
}
