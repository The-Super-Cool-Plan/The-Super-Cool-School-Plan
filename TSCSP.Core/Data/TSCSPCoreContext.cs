using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Models;
using TSCSP.Core.Models.Classroom;

namespace TSCSP.Core.Data
{
    public class TscspCoreContext(DbContextOptions<TscspCoreContext> options) : IdentityDbContext<TSCSP.Core.Data.ApplicationUser>(options), IDataProtectionKeyContext
    {
        public DbSet<DataProtectionKey> DataProtectionKeys { get; set; }
        public DbSet<TheOtherTest> TheOtherTestModels { get; set; }
        public DbSet<StudentCR> StudentsCR => Set<StudentCR>();
        public DbSet<TeacherCR> TeachersCR => Set<TeacherCR>();
        public DbSet<Classroom> Classrooms => Set<Classroom>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<ClassSection> ClassSections => Set<ClassSection>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();
        public DbSet<Student> StudentModels { get; set; }
        public DbSet<StudentPerformance> StudentPerformanceModels { get; set; }
        public DbSet<Teacher> TeachersModels { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Ignore all passkey-related entities (your Identity version does not support them)
            builder.Ignore<IdentityUserPasskey<string>>();
            builder.Ignore<IdentityPasskeyData>();


            builder.Entity<StudentCR>()
                .ToTable("Student")
                .HasKey(s => s.Id);

            builder.Entity<TeacherCR>()
                .ToTable("Teacher")
                .HasKey(t => t.Id);

            builder.Entity<Classroom>()
                .ToTable("Classroom")
                .HasKey(c => c.ClassroomId);

            builder.Entity<Course>()
                .ToTable("Course")
                .HasKey(c => c.CourseId);

            builder.Entity<ClassSection>()
                .ToTable("ClassSection")
                .HasKey(c => c.ClassSectionId);

            builder.Entity<Enrollment>()
                .ToTable("Enrollment")
                .HasKey(e => e.EnrollmentId);

            builder.Entity<Enrollment>()
                .HasIndex(e => new { e.StudentId, e.ClassSectionId })
                .IsUnique();

            builder.Entity<ClassSection>()
                .HasIndex(c => new { c.TeacherId, c.Period })
                .IsUnique();

            builder.Entity<ClassSection>()
                .HasIndex(c => new { c.ClassroomId, c.Period })
                .IsUnique();
        }
    }
}
