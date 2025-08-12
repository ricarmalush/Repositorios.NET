using WebApiCredentials.Application.Commons.Bases.Request;
using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Commons.Select.Response;
using WebApiCredentials.Application.Dtos.Country.Request;
using WebApiCredentials.Application.Dtos.Country.Response;

namespace WebApiCredentials.Application.Interfaces
{
    public interface ICountryApplication
    {
        Task<BaseResponse<IEnumerable<CountryResponseDto>>> ListCountries(BaseFiltersRequest filters);
        Task<BaseResponse<IEnumerable<SelectResponse>>> ListSelectCountries();
        Task<BaseResponse<CountryResponseDto>> CountryById(int countryId);
        Task<BaseResponse<CountryResponseDto>> GetByNameAsync(string name);
        Task<BaseResponse<bool>> RegisterCountry(CountryRequestDto requestDto);
        Task<BaseResponse<bool>> EditCountry(int countryId, CountryRequestDto requestDto);
        Task<BaseResponse<bool>> RemoveCountry(int countryId);
        Task<BaseResponse<bool>> RecoverDeletedCountry(int countryId);
    }
}
