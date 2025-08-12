using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using WebApiScheduleControl.Application.Commons.Ordering;
using WebApiScheduleControl.Application.Exceptions.WatchDog;
using WebApiScheduleControl.Application.Interfaces;
using WebApiScheduleControl.Application.Services;
using WebApiScheduleControl.Utilities;

namespace WebApiScheduleControl.Application.Exceptions
{
    public static class InjectionExtensions
    {
        public static IServiceCollection AddInjectionApplication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton(configuration);

            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            //services.AddOptions();

            // Configurar y registrar AuthSettings
            services.Configure<AuthSettings>(configuration.GetSection("AuthSettings"));

            // Registrar IAuthApplication con HttpClient configurado
            services.AddTransient<IOrderingQuery, OrderingQuery>();
            services.AddScoped<IGenerateExcelApplication, GenerateExcelApplication>();
            services.AddHttpClient<IAuthApplication, AuthApplication>();
            services.AddScoped<IHolidayApplication, HolidayApplication>();
            services.AddScoped<IAnnualLeaveBalanceApplication, AnnualLeaveBalanceApplication>();
            services.AddScoped<IVacationApplication, VacationApplication>();
            services.AddScoped<ISigningUpApplication, SigningUpApplication>();
            services.AddScoped<IOverTimeApplication, OverTimeApplication>();

            services.AddWatchDog(configuration);
            services.AddHttpContextAccessor();

            return services;
        }
    }
}
