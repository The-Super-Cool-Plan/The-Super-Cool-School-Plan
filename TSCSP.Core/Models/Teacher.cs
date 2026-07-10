using System.ComponentModel.DataAnnotations;

namespace The_Super_Cool_School_Plan.Server.Models
{
    public class Teacher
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
        [StringLength(50)]
        public string Department { get; set; } = string.Empty;

        [StringLength(150)]
        public string? Qualifications { get; set; }

        [StringLength(150)]
        public string? Certifications { get; set; }

        [StringLength(150)]
        public string? SubjectsTaught { get; set; }

        [StringLength(100)]
        public string? ClassroomAssignment { get; set; }

        [StringLength(150)]
        public string? Schedule { get; set; }

        [StringLength(20)]
        public string EmploymentStatus { get; set; } = "Active";
    }
}
