using System.ComponentModel.DataAnnotations;

namespace The_Super_Cool_School_Plan.Server.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [StringLength(20)]
        public string GradeLevel { get; set; } = string.Empty;

        [StringLength(100)]
        public string? GuardianName { get; set; }

        [StringLength(20)]
        public string? GuardianPhone { get; set; }

        public DateTime EnrollmentDate { get; set; } = DateTime.Now;

        [StringLength(20)]
        public string EnrollmentStatus { get; set; } = "Active";
    }
}