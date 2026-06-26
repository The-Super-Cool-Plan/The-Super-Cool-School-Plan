using Microsoft.EntityFrameworkCore;
using The_Super_Cool_School_Plan.Server.Models;

namespace The_Super_Cool_School_Plan.Server.Data
{
    public class NeonDbContext : DbContext
    {
        public NeonDbContext(DbContextOptions<NeonDbContext> options) : base(options)
        {
        }
        public DbSet<Test> Tests { get; set; } = null!;
        public DbSet<StudentPerformance> Students { get; set; } = null!;
    }
}
