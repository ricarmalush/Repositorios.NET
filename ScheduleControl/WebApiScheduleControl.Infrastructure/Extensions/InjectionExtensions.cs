using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WebApiScheduleControl.Infrastructure.FileExcel;
using WebApiScheduleControl.Infrastructure.Persistences.Contexts;
using WebApiScheduleControl.Infrastructure.Persistences.Interfaces;
using WebApiScheduleControl.Infrastructure.Persistences.Repositories;

namespace WebApiScheduleControl.Infrastructure.Extensions
{
    public static class InjectionExtensions
    {
        public static IServiceCollection AddInjectionInfraestructure(this IServiceCollection services, IConfiguration configuration)
        {
            var assembly = typeof(ApiScheduleControlContext).Assembly.FullName;

            services.AddDbContext<ApiScheduleControlContext>(
                options => options.UseSqlServer(
                    configuration.GetConnectionString("Connection"), b => b.MigrationsAssembly(assembly)), ServiceLifetime.Transient);

            services.AddTransient<IUnitOfWork, UnitOfWork>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddTransient<IGenerateExcel, GenerateExcel>();

            return services;
        }
    }
}