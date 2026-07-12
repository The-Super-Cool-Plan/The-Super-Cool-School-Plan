using TSCSP.Core.Models.Profiles;

namespace TSCSP.Core.Models.Classroom;

public class Enrollment
{
    public int EnrollmentId { get; set; }

    public int StudentId { get; set; }
    public StudentCR? Student { get; set; }

    public int ClassSectionId { get; set; }
    public ClassSection? ClassSection { get; set; }
}
