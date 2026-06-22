using System.ComponentModel.DataAnnotations;

namespace The_Super_Cool_School_Plan.Server.models
{
    public class StudentPerformance
    {
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public string StudentName { get; set; } = string.Empty;

        [Required]
        public string CourseName { get; set; } = string.Empty;

        [Required]
        public string AssignmentName { get; set; } = string.Empty;

        [Range(0, 100, ErrorMessage = "Grade must be between 0 and 100.")]
        public double GradeScore { get; set; }

        public string TeacherFeedback { get; set; } = string.Empty;

        public DateTime DateEntered { get; set; } = DateTime.Now;
    }
}