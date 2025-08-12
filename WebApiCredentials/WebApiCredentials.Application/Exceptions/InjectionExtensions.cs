using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using WebApiCredentials.Application.Commons.Ordering;
using WebApiCredentials.Application.Exceptions.WatchDog;
using WebApiCredentials.Application.Interfaces;
using WebApiCredentials.Application.Services;
using WebApiCredentials.Infrastructure.Token;

namespace WebApiCredentials.Application.Exceptions
{
    public static class InjectionExtensions
    {
        public static IServiceCollection AddInjectionApplication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton(configuration);

            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            services.AddAutoMapper(Assembly.GetExecutingAssembly());


            services.AddTransient<IOrderingQuery, OrderingQuery>();
            services.AddScoped<IUserApplication, UserApplication>();
            services.AddScoped<IAuthApplication, AuthApplication>();
            services.AddScoped<IGenerateExcelApplication, GenerateExcelApplication>();
            services.AddScoped<ICountryApplication, CountryApplication>();
            services.AddScoped<IProvinceApplication, ProvinceApplication>();
            services.AddScoped<ICommunityApplication, CommunityApplication>();
            services.AddScoped<IDepartmentApplication, DepartmentApplication>();
            services.AddScoped<IDocumentTypeApplication, DocumentTypeApplication>();
            services.AddScoped<ICompanyApplication, CompanyApplication>();
            services.AddScoped<IRolesAplication, RolesAplication>();
            services.AddScoped<IUserRoleApplication, UserRoleApplication>();
            services.AddScoped<IMenuApplication, MenuApplication>();
            services.AddScoped<IMenuRoleApplication, MenuRoleApplication>();
            services.AddScoped<IUserCompanyApplication, UserCompanyApplication>();

            services.AddWatchDog(configuration);
            services.AddHttpContextAccessor();

            return services;
        }
    }
}