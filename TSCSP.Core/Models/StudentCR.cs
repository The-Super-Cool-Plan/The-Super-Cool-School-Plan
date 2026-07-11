using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MiguelStandaloneClassroom.Models;

public class StudentCR
{
    [Display(Name = "Student ID")]
    public int Id { get; set; }

    [Display(Name = "School ID")]
    public string SchoolId { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Student Name")]
    public string FullName { get; set; } = string.Empty;

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
