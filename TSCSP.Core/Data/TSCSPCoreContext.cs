using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Models;

namespace TSCSP.Core.Data
{
    public class TSCSPCoreContext(DbContextOptions<TSCSPCoreContext> options) : IdentityDbContext<TSCSP.Core.Data.ApplicationUser>(options), IDataProtectionKeyContext
    {
        public DbSet<DataProtectionKey> DataProtectionKeys { get; set; }

        public DbSet<TheOtherTest> TheOtherTestModels { get; set; }

    }
}
