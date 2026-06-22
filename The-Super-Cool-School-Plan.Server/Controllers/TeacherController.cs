using Microsoft.AspNetCore.Mvc;
using The_Super_Cool_School_Plan.Server.Models;

namespace The_Super_Cool_School_Plan.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeacherController : ControllerBase
    {
        private static readonly List<Teacher> Teachers = new()
        {
            new Teacher
            {
                Id = 1,
                FirstName = "Sarah",
                LastName = "Johnson",
                Email = "sarah.johnson@supercoolschool.edu",
                PhoneNumber = "208-555-0142",
                Department = "Science",
                Qualifications = "M.S. Biology, B.A. Secondary Education",
                Certifications = "Idaho Teaching License, CPR Certified",
                SubjectsTaught = "Biology, Environmental Science",
                ClassroomAssignment = "Room 204",
                Schedule = "Mon/Wed/Fri 9:00 AM - 10:30 AM",
                EmploymentStatus = "Active"
            },
            new Teacher
            {
                Id = 2,
                FirstName = "Michael",
                LastName = "Rivera",
                Email = "michael.rivera@supercoolschool.edu",
                PhoneNumber = "208-555-0198",
                Department = "Mathematics",
                Qualifications = "B.S. Mathematics",
                Certifications = "Idaho Teaching License",
                SubjectsTaught = "Algebra II, Geometry",
                ClassroomAssignment = "Room 112",
                Schedule = "Tue/Thu 10:00 AM - 11:30 AM",
                EmploymentStatus = "Active"
            }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Teacher>> GetTeachers()
        {
            return Ok(Teachers);
        }

        [HttpGet("{id}")]
        public ActionResult<Teacher> GetTeacherById(int id)
        {
            var teacher = Teachers.FirstOrDefault(t => t.Id == id);

            if (teacher == null)
            {
                return NotFound();
            }

            return Ok(teacher);
        }

        [HttpPost]
        public ActionResult<Teacher> AddTeacher(Teacher teacher)
        {
            teacher.Id = Teachers.Count == 0 ? 1 : Teachers.Max(t => t.Id) + 1;
            Teachers.Add(teacher);

            return CreatedAtAction(nameof(GetTeacherById), new { id = teacher.Id }, teacher);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateTeacher(int id, Teacher updatedTeacher)
        {
            var teacher = Teachers.FirstOrDefault(t => t.Id == id);

            if (teacher == null)
            {
                return NotFound();
            }

            teacher.FirstName = updatedTeacher.FirstName;
            teacher.LastName = updatedTeacher.LastName;
            teacher.Email = updatedTeacher.Email;
            teacher.PhoneNumber = updatedTeacher.PhoneNumber;
            teacher.Department = updatedTeacher.Department;
            teacher.Qualifications = updatedTeacher.Qualifications;
            teacher.Certifications = updatedTeacher.Certifications;
            teacher.SubjectsTaught = updatedTeacher.SubjectsTaught;
            teacher.ClassroomAssignment = updatedTeacher.ClassroomAssignment;
            teacher.Schedule = updatedTeacher.Schedule;
            teacher.EmploymentStatus = updatedTeacher.EmploymentStatus;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteTeacher(int id)
        {
            var teacher = Teachers.FirstOrDefault(t => t.Id == id);

            if (teacher == null)
            {
                return NotFound();
            }

            Teachers.Remove(teacher);

            return NoContent();
        }
    }
}
