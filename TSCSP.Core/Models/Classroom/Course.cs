using Microsoft.EntityFrameworkCore;

namespace TSCSP.Core.Models.Classroom;

[PrimaryKey(nameof(CourseId))]
public class Course
{
    public int CourseId { get; set; }

    public string CourseName { get; set; } = string.Empty;

    public ICollection<ClassSection>? ClassSections { get; set; }
}
