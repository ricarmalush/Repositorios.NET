using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace WebApiCredentials.Infrastructure.Persistences.Contexts
{
    public class ApiCredentialsContextFactory : IDesignTimeDbContextFactory<ApiCredentialsContext>
    {
        public ApiCredentialsContext CreateDbContext(string[] args)
        {
            // Cargar configuración desde appsettings.json
            var basePath = Directory.GetCurrentDirectory();
            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var connectionString = configuration.GetConnectionString("Connection");

            var optionsBuilder = new DbContextOptionsBuilder<ApiCredentialsContext>();
            optionsBuilder.UseSqlServer(connectionString, b =>
            {
                b.MigrationsAssembly(typeof(ApiCredentialsContext).Assembly.FullName);
            });

            return new ApiCredentialsContext(optionsBuilder.Options);
        }
    }
}
