using System.ComponentModel.DataAnnotations;

namespace MiguelStandaloneClassroom.Models;

public class TeacherCR
{
    [Display(Name = "Teacher ID")]
    public int Id { get; set; }

    [Required]
    [Display(Name = "Teacher Name")]
    public string FullName { get; set; } = string.Empty;

    public string SubjectArea { get; set; } = string.Empty;

    [Range(3, 6)]
    [Display(Name = "Lunch/Planning Period")]
    public int PlanningPeriod { get; set; }

    public ICollection<ClassSection> ClassSections { get; set; } = new List<ClassSection>();
}
