using Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace Infrastructure.Persistance
{
    public class DbContextApplicationFactory : IDesignTimeDbContextFactory<DbContextApplication>
    {
        public DbContextApplication CreateDbContext(string[] args)
        {
            // Construire la configuration pour récupérer la connection string
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory()) // le chemin du projet
                .AddJsonFile("appsettings.json")             // ou appsettings.Development.json
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<DbContextApplication>();
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            optionsBuilder.UseSqlServer(connectionString);

            return new DbContextApplication(optionsBuilder.Options);
        }
    }
}
