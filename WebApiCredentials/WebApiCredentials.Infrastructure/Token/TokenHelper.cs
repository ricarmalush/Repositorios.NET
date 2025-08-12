
//using Microsoft.AspNetCore.Http;
//using WebApiCredentials.Infrastructure.Token;

//namespace WebApiCredentials.Infrastructures.Token
//{
//    public class TokenHelper
//    {
//        private readonly RequestDelegate _next;
//        private readonly TokenService _tokenService;

//        public TokenHelper(RequestDelegate next, TokenService tokenService)
//        {
//            _next = next;
//            _tokenService = tokenService;
//        }

//        public async Task Invoke(HttpContext context)
//        {
//            if (context.Request.Headers.ContainsKey("Authorization"))
//            {
//                string token = context.Request.Headers["Authorization"];
//                // Aquí puedes hacer lo que necesites con el token, como validación o procesamiento adicional

//                // Utiliza el servicio TokenService para obtener el ID de usuario del token
//                string userId = _tokenService.GetUserIdFromToken(context);
//                // Haz lo que necesites con el userId

//                context.Items["Token"] = token;
//            }

//            await _next(context);
//        }
//    }
//}
////    private static IHttpContextAccessor _httpContextAccessor;

////    public static void Configure(IHttpContextAccessor httpContextAccessor)
////    {
////        _httpContextAccessor = httpContextAccessor;
////    }

////    public static string? JwtToken { get; private set; }
////    public static string? UserId { get; private set; }

////    public static string GetUserIdFromToken(string jwtToken)
////    {
////        if (string.IsNullOrEmpty(jwtToken)) return "";

////        // Crear un lector de tokens JWT
////        var tokenHandler = new JwtSecurityTokenHandler();

////        // Leer el token y convertirlo en un objeto de tipo JwtSecurityToken
////        var parsedToken = tokenHandler.ReadJwtToken(jwtToken);

////        // Obtener el valor del claim "userid" que contiene el id de usuario
////        var userId = parsedToken.Claims.FirstOrDefault(claim => claim.Type == "userid")?.Value;

////        return userId!;
////    }

////    public static string GetTokenFromHeader()
////    {
////        var currentContext = HttpContext.;
////        string? authorizationHeader = _httpContextAccessor.HttpContext?.Request?.Headers["Authorization"].FirstOrDefault();

////        // Verificar si se encontró el encabezado de autorización y si comienza con "Bearer "
////        if (!string.IsNullOrEmpty(authorizationHeader) && authorizationHeader.StartsWith("Bearer "))
////        {
////            // Remover el prefijo "Bearer " del token
////            return authorizationHeader.Substring("Bearer ".Length);
////        }

////        return "";
////    }

////    public static int GetUserId()
////    {

////        JwtToken = GetTokenFromHeader();
////        UserId = GetUserIdFromToken(JwtToken);

////        return int.Parse(UserId);
////    }
////}
