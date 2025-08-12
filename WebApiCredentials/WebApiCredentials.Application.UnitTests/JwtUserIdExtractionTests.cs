using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace WebApiCredentials.Application.UnitTests
{
    public static class JwtUserIdExtractionTests
    {
        //public static string ExtractUserIdFromToken()
        //{

        //    var tokenHandler = new JwtSecurityTokenHandler();
        //    var jwtToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJkbmkiOiJZMDgwOTkzM1ciLCJuYW1laWQiOiJyaWNhcm1hbHVzaEBnbWFpbC5jb20iLCJmYW1pbHlfbmFtZSI6InJydWl6IiwiZ2l2ZW5fbmFtZSI6InJpY2FybWFsdXNoQGdtYWlsLmNvbSIsInVuaXF1ZV9uYW1lIjoiMyIsImp0aSI6IjMwYTEwMmQ3LTU1ZGUtNGVhMy05MDkwLWE2MGE3ZWYxYzQ3MSIsImlhdCI6ImNiYzQ3NjY0LTg0ZjgtNDFlYS04NWYwLTQ4MGViMDI2NDZkYiIsIm5iZiI6MTcxNTM4NTI1NiwiZXhwIjoxNzE1NDE0MDU2LCJpc3MiOiJodHRwczovL3NpcnRlY2guY29tLnBlLyIsImF1ZCI6Imh0dHBzOi8vc2lydGVjaC5jb20ucGUvIn0.y2CA6obDawWw5-XO6sZPSCp9A3Y5_dCcF0ssf65EkeQ";

        //    // Decodificar el token JWT
        //    var jwtSecurityToken = tokenHandler.ReadJwtToken(jwtToken);

        //    // Buscar la claim "userId" en el token
        //    var userIdClaim = jwtSecurityToken.Claims.FirstOrDefault(c => c.Type == "unique_name");

        //    if (userIdClaim == null)
        //    {
        //        throw new InvalidOperationException("userId claim not found in token.");
        //    }

        //    return userIdClaim.Value;
        //}

        public static List<Claim> ExtractClaimsFromToken()
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwtToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJkbmkiOiJZMDgwOTkzM1ciLCJuYW1laWQiOiJyaWNhcm1hbHVzaEBnbWFpbC5jb20iLCJmYW1pbHlfbmFtZSI6InJydWl6IiwiZ2l2ZW5fbmFtZSI6InJpY2FybWFsdXNoQGdtYWlsLmNvbSIsInVuaXF1ZV9uYW1lIjoiMyIsImp0aSI6IjMwYTEwMmQ3LTU1ZGUtNGVhMy05MDkwLWE2MGE3ZWYxYzQ3MSIsImlhdCI6ImNiYzQ3NjY0LTg0ZjgtNDFlYS04NWYwLTQ4MGViMDI2NDZkYiIsIm5iZiI6MTcxNTM4NTI1NiwiZXhwIjoxNzE1NDE0MDU2LCJpc3MiOiJodHRwczovL3NpcnRlY2guY29tLnBlLyIsImF1ZCI6Imh0dHBzOi8vc2lydGVjaC5jb20ucGUvIn0.y2CA6obDawWw5-XO6sZPSCp9A3Y5_dCcF0ssf65EkeQ";

            // Decodificar el token JWT
            var jwtSecurityToken = tokenHandler.ReadJwtToken(jwtToken);

            // Obtener todas las claims del token
            var claims = jwtSecurityToken.Claims.ToList();

            return claims;
        }
    }
}