using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace WebApiScheduleControl.Infrastructure.Persistences.Contexts
{
    internal class ApiScheduleControlContextFactory : IDesignTimeDbContextFactory<ApiScheduleControlContext>
    {
        public ApiScheduleControlContext CreateDbContext(string[] args)
        {
            // Cargar configuración desde appsettings.json
            var basePath = Directory.GetCurrentDirectory();
            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var connectionString = configuration.GetConnectionString("Connection");

            var optionsBuilder = new DbContextOptionsBuilder<ApiScheduleControlContext>();
            optionsBuilder.UseSqlServer(connectionString, b =>
            {
                b.MigrationsAssembly(typeof(ApiScheduleControlContext).Assembly.FullName);
            });

            return new ApiScheduleControlContext(optionsBuilder.Options);
        }
    }
}

