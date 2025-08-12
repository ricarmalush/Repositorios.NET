using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using WatchDog;
using WebApiScheduleControl.Application.Commons.Bases.Response;
using WebApiScheduleControl.Application.Dtos.SigningUp.Response;
using WebApiScheduleControl.Application.Dtos.UserToken.Request;
using WebApiScheduleControl.Application.Endpoints;
using WebApiScheduleControl.Application.Exceptions;
using WebApiScheduleControl.Application.Interfaces;
using WebApiScheduleControl.CrossCutting;
using WebApiScheduleControl.Domain.Entities;
using WebApiScheduleControl.Infrastructure.Token;
using WebApiScheduleControl.Utilities;

namespace WebApiScheduleControl.Application.Services
{
    public class AuthApplication : IAuthApplication
    {
        private readonly HttpClient _httpClient;
        private readonly AuthSettings _authSettings;
        private readonly TokenService _tokenService;

        public AuthApplication(HttpClient httpClient, IOptions<AuthSettings> authSettings)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _authSettings = authSettings?.Value ?? throw new ArgumentNullException(nameof(authSettings));
            _httpClient.BaseAddress = new Uri(_authSettings!.BaseUrl!);
            _tokenService = new TokenService(new HttpContextAccessor());
        }

        public async Task<BaseResponse<string>> Login(TokenRequestDto requestDto, string authType)
        {
            var apiUrl = $"{EndpointCredential.EndpointLogin}={authType}";

            var content = new StringContent(JsonSerializer.Serialize(requestDto), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(apiUrl, content);

            // Esto permite que las propiedades del objeto coincidan con el JSON, independientemente del caso.
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            if (response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync();
                var baseResponse = JsonSerializer.Deserialize<BaseResponse<string>>(responseBody, options);

                if (baseResponse != null && baseResponse.IsSuccess && !string.IsNullOrEmpty(baseResponse.Data))
                    return baseResponse;
                else
                    WatchLogger.Log($"{baseResponse!.Message} {responseBody}");
               return baseResponse;
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                WatchLogger.Log($"{ApplicationMessage.MESSAGE_SERVER_STATUSCODE} {errorContent}");

                // Intentar deserializar el mensaje de error del servidor
                var errorResponse = JsonSerializer.Deserialize<BaseResponse<string>>(errorContent, options);

                // Retornar una respuesta genérica si no se puede obtener un mensaje del servidor
                return new BaseResponse<string>
                {
                    IsSuccess = false,
                    Message = errorResponse?.Message ?? $"{ApplicationMessage.MESSAGE_SERVER_ERROR}: {errorContent}",
                    Data = null
                };
            }
        }

        public async Task<User> GetUser(int? UserId)
        {
            try
            {
                var apiUrl = $"{EndpointCredential.User}/{UserId}";

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _tokenService.GetAccessToken());

                var responseUser = await _httpClient.GetAsync(apiUrl);

                if (responseUser.IsSuccessStatusCode)
                {
                    var responseBody = await responseUser.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                    BaseResponse<User> responseJson = JsonSerializer.Deserialize<BaseResponse<User>>(responseBody, options);
                    return responseJson!.Data!;
                }
                else
                {
                    var errorContent = await responseUser.Content.ReadAsStringAsync();
                    WatchLogger.Log($"{ApplicationMessage.MESSAGE_SERVER_STATUSCODE} {errorContent}");
                    throw new ServerException($"{ApplicationMessage.MESSAGE_SERVER_STATUSCODE} {errorContent}");
                }
            }
            catch (Exception ex)
            {
                WatchLogger.Log($"Exception: {ex.Message}");
                throw new ServerException($"{ApplicationMessage.MESSAGE_SERVER_STATUSCODE} {ex.Message}");
            }
        }

        public async Task<User> IdUser(string name)
        {
            try
            {
                var apiUrl = $"{EndpointCredential.EndpointUserId}{name}";

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _tokenService.GetAccessToken());

                var responseUser = await _httpClient.GetAsync(apiUrl);

                if (responseUser.IsSuccessStatusCode)
                {
                    var responseBody = await responseUser.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                    User responseJson = JsonSerializer.Deserialize<User>(responseBody, options);
                    return responseJson!;
                }
                else
                {
                    var errorContent = await responseUser.Content.ReadAsStringAsync();
                    WatchLogger.Log($"{ApplicationMessage.MESSAGE_SERVER_STATUSCODE} {errorContent}");
                    throw new ServerException($"{ApplicationMessage.MESSAGE_SERVER_STATUSCODE} {errorContent}");
                }
            }
            catch (Exception ex)
            {
                WatchLogger.Log($"Exception: {ex.Message}");
                throw new ServerException($"{ApplicationMessage.MESSAGE_SERVER_STATUSCODE} {ex.Message}");
            }
        }

        public async Task<ProComResponse> GetProvice_Community_Name(int provinceId, int communityId)
        {
            try
            {
                var apiUrl = $"{EndpointCredential.ProComById}ProvinceId={provinceId}&CommunityId={communityId}";

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _tokenService.GetAccessToken());

                var responseUser = await _httpClient.GetAsync(apiUrl);

                if (responseUser.IsSuccessStatusCode)
                {
                    // Lectura del contenido de la respuesta.
                    var responseBody = await responseUser.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                    // Deserialización de la respuesta.
                    BaseResponse<ProComResponse> responseJson = JsonSerializer.Deserialize<BaseResponse<ProComResponse>>(responseBody, options);

                    return responseJson!.Data!;
                }
                else
                {
                    var errorContent = await responseUser.Content.ReadAsStringAsync();
                    WatchLogger.Log($"{ApplicationMessage.MESSAGE_SERVER_STATUSCODE} {errorContent}");
                    throw new ServerException($"{ApplicationMessage.MESSAGE_SERVER_STATUSCODE} {errorContent}");
                }
            }
            catch (Exception ex)
            {
                WatchLogger.Log($"Exception: {ex.Message}");
                throw new ServerException($"{ApplicationMessage.MESSAGE_SERVER_STATUSCODE} {ex.Message}");
            }
        }


    }

}
