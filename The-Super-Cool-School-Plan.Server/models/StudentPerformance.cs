namespace The_Super_Cool_School_Plan.Server.models
{
    public class StudentPerformance
    {
        public int Id { get; set; }

        public int StudentId { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public string CourseName { get; set; } = string.Empty;

        public string AssignmentName { get; set; } = string.Empty;

        public double GradeScore { get; set; }

        public string TeacherFeedback { get; set; } = string.Empty;

        public DateTime DateEntered { get; set; } = DateTime.Now;
    }
}