using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using TSCSP.Core.Data;

namespace TSCSP.Core.Services
{
    public class TSCSPCoreContextDesignTimeFactory : IDesignTimeDbContextFactory<TSCSPCoreContext>
    {
        public TSCSPCoreContext CreateDbContext(string[] args)
        {
            // Load configuration manually because this is design-time
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .AddEnvironmentVariables()
                .Build();
            var optionsBuilder = new DbContextOptionsBuilder<TSCSPCoreContext>();
            var connectionString = config.GetConnectionString("DefaultConnection");
            optionsBuilder.UseNpgsql(connectionString);
            return new TSCSPCoreContext(optionsBuilder.Options);
        }
    }
}

