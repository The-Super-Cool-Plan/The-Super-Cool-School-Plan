using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace TSCSP.Core.Identity
{
    public class ApplicationUser : IdentityUser
    {
        // Add custom fields if you want, e.g.:
        // public string FullName { get; set; }
    }

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Your other DbSets (StudentPerformance, StudentProfiles, etc.) can live here too.
    }
}
