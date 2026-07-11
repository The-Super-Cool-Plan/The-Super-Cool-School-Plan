using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MiguelStandaloneClassroom.Models;
using TSCSP.Core.Models;

namespace TSCSP.Core.Data
{
    public class TSCSPCoreContext(DbContextOptions<TSCSPCoreContext> options) : IdentityDbContext<TSCSP.Core.Data.ApplicationUser>(options), IDataProtectionKeyContext
    {
        public DbSet<DataProtectionKey> DataProtectionKeys { get; set; }

        public DbSet<TheOtherTest> TheOtherTestModels { get; set; }
        public DbSet<StudentCR> StudentsCR => Set<StudentCR>();
        public DbSet<TeacherCR> TeachersCR => Set<TeacherCR>();
        public DbSet<Classroom> Classrooms => Set<Classroom>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<ClassSection> ClassSections => Set<ClassSection>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    }
}
