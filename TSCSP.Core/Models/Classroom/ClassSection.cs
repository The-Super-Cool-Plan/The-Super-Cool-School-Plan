using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TSCSP.Core.Models.Profiles;
using TSCSP.Core.Models.Classroom;

namespace TSCSP.Core.Models.Classroom;

public class ClassSection
{
    public int ClassSectionId { get; set; }

    [Range(1, 8)]
    public int Period { get; set; }
    [ForeignKey(nameof(Course))]
    public int CourseId { get; set; }
    public Course? Course { get; set; }
    [ForeignKey(nameof(Teacher))]
    public int TeacherId { get; set; }
    public TeacherCR? Teacher { get; set; }
    [ForeignKey(nameof (Classroom))]
    public int ClassroomId { get; set; }
    public Classroom? Classroom { get; set; }
    
    //public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    
    //public bool IsFull
    //{
    //    get
    //    {
    //        return Enrollments.Count >= 20;
    //    }
    //}

}
