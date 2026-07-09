using TestExample.Models;
using Microsoft.EntityFrameworkCore;

namespace TSCSP.Core.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<TestModel> Users { get; set; } = null!;
        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);
        //    modelBuilder.Entity<TestModel>()
        //        .HasMany(u => u.Model)
        //        .WithMany();
        //}
    }

}
