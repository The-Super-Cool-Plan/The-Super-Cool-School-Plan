using System.ComponentModel.DataAnnotations;
using TSCSP.Core.Models.Profiles;

namespace TSCSP.Core.Models.Classroom.Classroom;

public class ClassSection
{
    public const int MaxStudents = 20;

    public int ClassSectionId { get; set; }

    [Range(1, 8)]
    public int Period { get; set; }

    public int CourseId { get; set; }
    public Course? Course { get; set; }

    public int TeacherId { get; set; }
    public TeacherCR? Teacher { get; set; }

    public int ClassroomId { get; set; }
    public Classroom? Classroom { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public bool IsFull => Enrollments.Count >= MaxStudents;
}
