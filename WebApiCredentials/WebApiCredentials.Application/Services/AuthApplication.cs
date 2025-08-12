using Google.Apis.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WatchDog;
using WebApiCredentials.Application.Commons.Bases.Response;
using WebApiCredentials.Application.Dtos.User.Request;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.CrossCutting;
using WebApiCredentials.Domain.Entities;
using WebApiCredentials.Infrastructure.Persistences.Contexts;
using WebApiCredentials.Infrastructure.Persistences.Interfaces;
using WebApiCredentials.Utilities.AppSettings;
using WebApiCredentials.Utilities.Static;
using BC = BCrypt.Net.BCrypt;

namespace WebApiCredentials.Application.Services
{
    public class AuthApplication : IAuthApplication
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApiCredentialsContext _context;
        private readonly IConfiguration _configuration;
        private readonly AppSettings _appSettings;

        public AuthApplication(IUnitOfWork unitOfWork, ApiCredentialsContext context, IConfiguration configuration, AppSettings appSettings)
        {
            _unitOfWork = unitOfWork;
            _context = context;
            _configuration = configuration;
            _appSettings = appSettings;
        }

        public async Task<BaseResponse<string>> Login(TokenRequestDto requestDto, string authType)
        {
            var response = new BaseResponse<string>();

            try
            {
                var user = await _context.Users
                .Include(u => u.UserCompanies).ThenInclude(x => x.Department.Companies)
                .FirstOrDefaultAsync(x => x.Email == requestDto.Email);

                var userRoles = await (from ur in _context.UserRoles
                                             join r in _context.Roles on ur.RoleId equals r.Id
                                             where ur.UserId == user!.Id
                                             select new
                                             {
                                                 ur.UserId,
                                                 ur.RoleId,
                                                 RoleName = r.Name
                                             }).FirstOrDefaultAsync();

                if (user is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_TOKEN_ERROR;
                    return response;
                }

                if (user.AuthType != authType)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_AUTH_TYPE_GOOGLE;
                    return response;
                }

                user.RoleName = userRoles!.RoleName;

                if (BC.Verify(requestDto.Password, user.Password))
                {
                    response.IsSuccess = true;
                    response.Data = GenerateToken(user);

                    response.Message = ApplicationMessage.MESSAGE_TOKEN;

                    return response;
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }


        public async Task<BaseResponse<string>> LoginWithGoogle(string credentials,
            string authType)
        {
            var response = new BaseResponse<string>();

            try
            {
                var settings = new GoogleJsonWebSignature.ValidationSettings()
                {
                    Audience = new List<string>
                    {
                        _appSettings.ClientId!
                    }
                };

                var payload = await GoogleJsonWebSignature.ValidateAsync(credentials, settings);
                var user = await _unitOfWork.User.UserByEmail(payload.Email);

                if (user is null)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_GOOGLE_ERROR;
                    return response;
                }

                if (user.AuthType != authType)
                {
                    response.IsSuccess = false;
                    response.Message = ApplicationMessage.MESSAGE_AUTH_TYPE;
                    return response;
                }

                response.IsSuccess = true;
                response.Data = GenerateToken(user);
                response.Message = ApplicationMessage.MESSAGE_TOKEN;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ApplicationMessage.MESSAGE_EXCEPTION;
                WatchLogger.Log(ex.Message);
            }

            return response;
        }

        private string GenerateToken(User user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Secret"]));

            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(CustomJwtClaimNames.USERID, user.Id.ToString()!),
                new Claim(CustomJwtClaimNames.DNI, user.NumDocument!),
                new Claim(CustomJwtClaimNames.ROLENAME, user.RoleName!),
                new Claim(JwtRegisteredClaimNames.Email, user.Email!),
                new Claim(JwtRegisteredClaimNames.FamilyName, user.UserName!),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, Guid.NewGuid().ToString(), ClaimValueTypes.Integer64)
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Issuer"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(int.Parse(_configuration["Jwt:Expires"])),
                notBefore: DateTime.UtcNow,
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

}