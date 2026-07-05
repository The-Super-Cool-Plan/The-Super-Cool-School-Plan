using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ContextCollector.Services
{
    public class CollectionDbContextDesignTimeFactory : IDesignTimeDbContextFactory<CollectionDbContext>
    {
        public CollectionDbContext CreateDbContext(string[] args)
        {
            // Load configuration manually because this is design-time
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .AddEnvironmentVariables()
                .Build();
            var optionsBuilder = new DbContextOptionsBuilder<CollectionDbContext>();
            var connectionString = config.GetConnectionString("DefaultConnection");
            optionsBuilder.UseNpgsql(connectionString);
            return new CollectionDbContext(optionsBuilder.Options);
        }
    }
}

