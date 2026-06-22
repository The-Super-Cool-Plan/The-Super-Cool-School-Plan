using Microsoft.AspNetCore.Mvc;
using The_Super_Cool_School_Plan.Server.models;

namespace The_Super_Cool_School_Plan.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentPerformanceController : ControllerBase
    {
        private static readonly List<StudentPerformance> performances = new();

        [HttpGet]
        public ActionResult<List<StudentPerformance>> GetAll()
        {
            return performances;
        }

        [HttpGet("{id}")]
        public ActionResult<StudentPerformance> GetById(int id)
        {
            var performance = performances.FirstOrDefault(p => p.Id == id);

            if (performance == null)
            {
                return NotFound();
            }

            return performance;
        }

        [HttpPost]
        public ActionResult<StudentPerformance> AddPerformance(StudentPerformance performance)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            performance.Id = performances.Count + 1;
            performance.DateEntered = DateTime.Now;
            performances.Add(performance);

            return CreatedAtAction(nameof(GetById), new { id = performance.Id }, performance);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var performance = performances.FirstOrDefault(p => p.Id == id);

            if (performance == null)
            {
                return NotFound();
            }

            performances.Remove(performance);
            return NoContent();
        }

        [HttpGet("student/{studentId}/gpa")]
        public ActionResult<object> GetStudentGpa(int studentId)
        {
            var studentGrades = performances.Where(p => p.StudentId == studentId).ToList();

            if (!studentGrades.Any())
            {
                return NotFound("No grades found for this student.");
            }

            double average = studentGrades.Average(p => p.GradeScore);
            double gpa = Math.Round((average / 20.0), 2);

            return Ok(new
            {
                StudentId = studentId,
                AverageGrade = Math.Round(average, 2),
                GPA = gpa
            });
        }

        [HttpGet("student/{studentId}/progress-report")]
        public ActionResult<object> GetProgressReport(int studentId)
        {
            var studentGrades = performances.Where(p => p.StudentId == studentId).ToList();

            if (!studentGrades.Any())
            {
                return NotFound("No grades found for this student.");
            }

            double average = studentGrades.Average(p => p.GradeScore);
            string status = average >= 70 ? "Passing" : "Needs Improvement";

            return Ok(new
            {
                StudentId = studentId,
                StudentName = studentGrades.First().StudentName,
                Courses = studentGrades.Select(p => new
                {
                    p.CourseName,
                    p.AssignmentName,
                    p.GradeScore,
                    p.TeacherFeedback
                }),
                AverageGrade = Math.Round(average, 2),
                Status = status
            });
        }
    }
}