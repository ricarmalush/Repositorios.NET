using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Models; 


namespace WebApiCredentials.API.Extensions
{
    public static class SwaggerExtensions
    {
        public static IServiceCollection AddSwagger(this IServiceCollection services)
        {
            services.AddSwaggerGen(x =>
            {
                // La configuración de OpenApiInfo se pasa directamente aquí
                x.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "CREDENCALES API",
                    Version = "v1",
                    Description = "Sistema de Credenciales API 2024",
                    TermsOfService = new Uri("https://opensource.org/licenses/NIT"),
                    Contact = new OpenApiContact
                    {
                        Name = "RICARMALUSH",
                        Email = "adminh@gmail.com",
                        Url = new Uri("https://sirtech.com.pe")
                    },
                    License = new OpenApiLicense
                    {
                        Name = "Use under LICX",
                        Url = new Uri("https://opensource.org/licenses/")
                    }
                });

                var securityScheme = new OpenApiSecurityScheme
                {
                    Name = "JWT Authentication",
                    Description = "JWT Bearer Token",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    Reference = new OpenApiReference
                    {
                        Id = JwtBearerDefaults.AuthenticationScheme,
                        Type = ReferenceType.SecurityScheme
                    }
                };

                x.AddSecurityDefinition(securityScheme.Reference.Id, securityScheme);
                x.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    { securityScheme, new string[] { } }
                });
            });

            return services;
        }
    }
}