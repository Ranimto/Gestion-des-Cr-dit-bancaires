using Application.Interfaces;
using Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            // On enregistre le DbContext "concret"
            services.AddDbContext<DbContextApplication>(options =>
                options.UseSqlServer(connectionString));

            // On dit au DI : "Quand quelqu’un demande IApplicationDbContext, donne-lui un DbContextApplication"
            services.AddScoped<IApplicationDbContext>(provider =>
                provider.GetRequiredService<DbContextApplication>());
        }
    }
}
