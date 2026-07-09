using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using TSCSP.Core.Data;

namespace ContextCollector.Services
{
    public class CollectionDbContextDesignTimeFactory : IDesignTimeDbContextFactory<TSCSPCoreContext>
    {
        public TSCSPCoreContext CreateDbContext(string[] args)
        {
            // Load configuration manually because this is design-time
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.Development.json", optional: true)
                .AddEnvironmentVariables()
                .Build();
            var optionsBuilder = new DbContextOptionsBuilder<TSCSPCoreContext>();
            var connectionString = config.GetConnectionString("DefaultConnection");
            optionsBuilder.UseNpgsql(connectionString);
            return new TSCSPCoreContext(optionsBuilder.Options);
        }
    }
}

