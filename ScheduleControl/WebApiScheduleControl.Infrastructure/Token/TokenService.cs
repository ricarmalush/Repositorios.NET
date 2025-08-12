using Microsoft.AspNetCore.Http;

namespace WebApiScheduleControl.Infrastructure.Token
{
    public class TokenService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TokenService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetAccessToken()
        {
            string? authorizationHeader = _httpContextAccessor.HttpContext?.Request?.Headers["Authorization"].FirstOrDefault();

            // Verificar si se encontró el encabezado de autorización y si comienza con "Bearer "
            if (!string.IsNullOrEmpty(authorizationHeader) && authorizationHeader.StartsWith("Bearer "))
            {
                // Remover el prefijo "Bearer " del token
                return authorizationHeader.Substring("Bearer ".Length);
            }
            return string.Empty;
        }

        public string GetIdToken()
        {
            var idTokenClaim = _httpContextAccessor?.HttpContext?.User.Claims.FirstOrDefault(c => c.Type == "userid");
            return idTokenClaim?.Value ?? "1";
        }
    }
}
