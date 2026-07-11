namespace TSCSP.Core.Models.Classroom;

public class Course
{
    public int CourseId { get; set; }

    public string CourseName { get; set; } = string.Empty;

    public ICollection<ClassSection> ClassSections { get; set; } = new List<ClassSection>();
}
