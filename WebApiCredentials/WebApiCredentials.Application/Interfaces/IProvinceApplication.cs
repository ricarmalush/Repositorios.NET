using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.Province.Request;
using WebApiCredentials.Application.Dtos.Province.Response;

namespace WebApiCredentials.Application.Interfaces
{
    public interface IProvinceApplication
    {
        Task<BaseResponse<IEnumerable<ProvinceResponseDto>>> ListProvinces(BaseFiltersRequest filters);
        Task<BaseResponse<ProvinceResponseDto>> ProvinceById(int provinceId);
        Task<BaseResponse<IEnumerable<ProvinceByCountryResponse>>> ProvinceByCountry(int countryId);
        Task<BaseResponse<ProvinceResponseDto>> GetByNameAsync(string name);
        Task<BaseResponse<bool>> RegisterProvince(ProvinceRequestDto requestDto);
        Task<BaseResponse<bool>> EditProvince(int provinceId, ProvinceRequestDto requestDto);
        Task<BaseResponse<bool>> RemoveProvince(int provinceId);
        Task<BaseResponse<bool>> RecoverDeletedProvince(int provinceId);
    }
}
