using TSCSP.Core.Data;
using TSCSP.Core.Models.Classroom;

namespace TSCSP.Core.Initializers;

public static class DbInitializer
{
    public static void Initialize(TscspCoreContext context)
    {
        context.Database.EnsureCreated();

        var teachers = new TeacherCR[]
        {
            new() { FullName = "Mr. Vargas", SubjectArea = "Mathematics", PlanningPeriod = 3 },
            new() { FullName = "Ms. Govea", SubjectArea = "English", PlanningPeriod = 4 },
            new() { FullName = "Mr. Rodriguez", SubjectArea = "Science", PlanningPeriod = 5 },
            new() { FullName = "Mrs. Hernandez", SubjectArea = "History", PlanningPeriod = 6 },
            new() { FullName = "Mr. Martinez", SubjectArea = "Computer Science", PlanningPeriod = 3 },
            new() { FullName = "Ms. Lopez", SubjectArea = "Physical Education", PlanningPeriod = 4 }
        };

        context.TeachersCR.AddRange(teachers);

        var rooms = new Classroom[]
        {
            new() { RoomLabel = "A101" },
            new() { RoomLabel = "A102" },
            new() { RoomLabel = "B201" },
            new() { RoomLabel = "Science Lab 1" },
            new() { RoomLabel = "Computer Lab" },
            new() { RoomLabel = "Gymnasium" }
        };

        context.Classrooms.AddRange(rooms);

        var courses = new Course[]
        {
            new() { CourseName = "Algebra I" },
            new() { CourseName = "English" },
            new() { CourseName = "Biology" },
            new() { CourseName = "U.S. History" },
            new() { CourseName = "Computer Science" },
            new() { CourseName = "Physical Education" }
        };

        context.Courses.AddRange(courses);
        context.SaveChanges();

        var sections = new ClassSection[]
        {
            new() { Period = 1, CourseId = courses[0].CourseId, TeacherId = teachers[0].Id, ClassroomId = rooms[0].ClassroomId },
            new() { Period = 2, CourseId = courses[1].CourseId, TeacherId = teachers[1].Id, ClassroomId = rooms[1].ClassroomId },
            new() { Period = 3, CourseId = courses[2].CourseId, TeacherId = teachers[2].Id, ClassroomId = rooms[3].ClassroomId },
            new() { Period = 4, CourseId = courses[3].CourseId, TeacherId = teachers[3].Id, ClassroomId = rooms[2].ClassroomId },
            new() { Period = 7, CourseId = courses[4].CourseId, TeacherId = teachers[4].Id, ClassroomId = rooms[4].ClassroomId },
            new() { Period = 8, CourseId = courses[5].CourseId, TeacherId = teachers[5].Id, ClassroomId = rooms[5].ClassroomId }
        };

        context.ClassSections.AddRange(sections);

        var students = new StudentCR[]
        {
            new() { SchoolId = "100001", FullName = "Olivia Johnson" },
            new() { SchoolId = "100002", FullName = "Ethan Garcia" },
            new() { SchoolId = "100003", FullName = "Ava Martinez" },
            new() { SchoolId = "100004", FullName = "Noah Hernandez" },
            new() { SchoolId = "100005", FullName = "Mia Rodriguez" },
            new() { SchoolId = "100006", FullName = "Liam Williams" },
            new() { SchoolId = "100007", FullName = "Sophia Lopez" },
            new() { SchoolId = "100008", FullName = "Mason Davis" }
        };

        context.StudentsCR.AddRange(students);
        context.SaveChanges();

        context.Enrollments.AddRange(
            new Enrollment { StudentId = students[0].Id, ClassSectionId = sections[0].ClassSectionId },
            new Enrollment { StudentId = students[0].Id, ClassSectionId = sections[1].ClassSectionId },
            new Enrollment { StudentId = students[0].Id, ClassSectionId = sections[4].ClassSectionId },
            new Enrollment { StudentId = students[1].Id, ClassSectionId = sections[0].ClassSectionId },
            new Enrollment { StudentId = students[1].Id, ClassSectionId = sections[2].ClassSectionId },
            new Enrollment { StudentId = students[2].Id, ClassSectionId = sections[1].ClassSectionId },
            new Enrollment { StudentId = students[2].Id, ClassSectionId = sections[3].ClassSectionId },
            new Enrollment { StudentId = students[3].Id, ClassSectionId = sections[4].ClassSectionId },
            new Enrollment { StudentId = students[4].Id, ClassSectionId = sections[5].ClassSectionId },
            new Enrollment { StudentId = students[5].Id, ClassSectionId = sections[0].ClassSectionId },
            new Enrollment { StudentId = students[6].Id, ClassSectionId = sections[2].ClassSectionId },
            new Enrollment { StudentId = students[7].Id, ClassSectionId = sections[3].ClassSectionId }
        );

        context.SaveChanges();
    }
}
