using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Models;
//using TSCSP.Core.Models.Classroom;
using TSCSP.Core.Models.Profiles;

namespace TSCSP.Core.Data
{
    public class TSCSPCoreContext(DbContextOptions<TSCSPCoreContext> options) : IdentityDbContext<TSCSP.Core.Data.ApplicationUser>(options), IDataProtectionKeyContext
    {
        public DbSet<DataProtectionKey> DataProtectionKeys { get; set; }
        public DbSet<TheOtherTest> TheOtherTestModels { get; set; }
        public DbSet<StudentCR> Students => Set<StudentCR>();
        public DbSet<TeacherCR> Teachers => Set<TeacherCR>();
        //public DbSet<Classroom> Classrooms => Set<Classroom>();
        //public DbSet<Course> Courses => Set<Course>();
        //public DbSet<ClassSection> ClassSections => Set<ClassSection>();
        //public DbSet<Enrollment> Enrollments => Set<Enrollment>();
        public DbSet<Student> StudentModels { get; set; }
        public DbSet<StudentPerformance> StudentPerformanceModels { get; set; }
        public DbSet<Teacher> TeachersModels { get; set; }


        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //    // Ignore all passkey-related entities (your Identity version does not support them)
        //    modelBuilder.Ignore<IdentityUserPasskey<string>>();
        //    modelBuilder.Ignore<IdentityPasskeyData>();


        //    modelBuilder.Entity<StudentCR>()
        //        .ToTable("Students")
        //        .HasKey(s => s.Id);

        //    modelBuilder.Entity<TeacherCR>()
        //        .ToTable("Teachers")
        //        .HasKey(t => t.Id);

        //    modelBuilder.Entity<Classroom>()
        //        .ToTable("Classroom")
        //        .HasKey(c => c.ClassroomId);

        //    modelBuilder.Entity<Course>()
        //        .ToTable("Course")
        //        .HasKey(c => c.CourseId);

        //    modelBuilder.Entity<ClassSection>()
        //        .ToTable("ClassSection")
        //        .HasKey(c => c.ClassSectionId);

        //    modelBuilder.Entity<Enrollment>()
        //        .ToTable("Enrollment")
        //        .HasKey(e => e.EnrollmentId);

        //    modelBuilder.Entity<Enrollment>()
        //        .HasIndex(e => new { e.StudentId, e.ClassSectionId })
        //        .IsUnique();

        //    modelBuilder.Entity<ClassSection>()
        //        .HasIndex(c => new { c.TeacherId, c.Period })
        //        .IsUnique();

        //    modelBuilder.Entity<ClassSection>()
        //        .HasIndex(c => new { c.ClassroomId, c.Period })
        //        .IsUnique();
        //}
    }
}
