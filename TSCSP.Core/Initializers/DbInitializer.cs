using TSCSP.Core.Data;
//using TSCSP.Core.Models.Classroom;
using TSCSP.Core.Models.Profiles;

namespace TSCSP.Core.Initializers;

public static class DbInitializer
{
    public static void Initialize(TSCSPCoreContext context)
    {
        context.Database.EnsureCreated();

        var teachers = new TeacherCR[]
        {
            new TeacherCR { FullName = "Mr. Vargas", SubjectArea = "Mathematics", PlanningPeriod = 3 },
            new TeacherCR { FullName = "Ms. Govea", SubjectArea = "English", PlanningPeriod = 4 },
            new TeacherCR { FullName = "Mr. Rodriguez", SubjectArea = "Science", PlanningPeriod = 5 },
            new TeacherCR { FullName = "Mrs. Hernandez", SubjectArea = "History", PlanningPeriod = 6 },
            new TeacherCR { FullName = "Mr. Martinez", SubjectArea = "Computer Science", PlanningPeriod = 3 },
            new TeacherCR { FullName = "Ms. Lopez", SubjectArea = "Physical Education", PlanningPeriod = 4 }
        };

        context.Teachers.AddRange(teachers);

        //var rooms = new Classroom[]
        //{
        //    new Classroom { RoomLabel = "A101" },
        //    new Classroom { RoomLabel = "A102" },
        //    new Classroom { RoomLabel = "B201" },
        //    new Classroom { RoomLabel = "Science Lab 1" },
        //    new Classroom { RoomLabel = "Computer Lab" },
        //    new Classroom { RoomLabel = "Gymnasium" }
        //};

        //context.Classrooms.AddRange(rooms);

        //var courses = new Course[]
        //{
        //    new Course { CourseName = "Algebra I" },
        //    new Course { CourseName = "English" },
        //    new Course { CourseName = "Biology" },
        //    new Course { CourseName = "U.S. History" },
        //    new Course { CourseName = "Computer Science" },
        //    new Course { CourseName = "Physical Education" }
        //};

        //context.Courses.AddRange(courses);
        //context.SaveChanges();

        //var sections = new ClassSection[]
        //{
        //    new ClassSection { Period = 1, CourseId = courses[0].CourseId, TeacherId = teachers[0].Id, ClassroomId = rooms[0].ClassroomId },
        //    new ClassSection { Period = 2, CourseId = courses[1].CourseId, TeacherId = teachers[1].Id, ClassroomId = rooms[1].ClassroomId },
        //    new ClassSection { Period = 3, CourseId = courses[2].CourseId, TeacherId = teachers[2].Id, ClassroomId = rooms[3].ClassroomId },
        //    new ClassSection { Period = 4, CourseId = courses[3].CourseId, TeacherId = teachers[3].Id, ClassroomId = rooms[2].ClassroomId },
        //    new ClassSection { Period = 7, CourseId = courses[4].CourseId, TeacherId = teachers[4].Id, ClassroomId = rooms[4].ClassroomId },
        //    new ClassSection { Period = 8, CourseId = courses[5].CourseId, TeacherId = teachers[5].Id, ClassroomId = rooms[5].ClassroomId }
        //};

        //context.ClassSections.AddRange(sections);

        var students = new StudentCR[]
        {
            new StudentCR { SchoolId = "100001", FullName = "Olivia Johnson" },
            new StudentCR { SchoolId = "100002", FullName = "Ethan Garcia" },
            new StudentCR { SchoolId = "100003", FullName = "Ava Martinez" },
            new StudentCR { SchoolId = "100004", FullName = "Noah Hernandez" },
            new StudentCR { SchoolId = "100005", FullName = "Mia Rodriguez" },
            new StudentCR { SchoolId = "100006", FullName = "Liam Williams" },
            new StudentCR { SchoolId = "100007", FullName = "Sophia Lopez" },
            new StudentCR { SchoolId = "100008", FullName = "Mason Davis" }
        };

        context.Students.AddRange(students);
        context.SaveChanges();

        //context.Enrollments.AddRange(
        //    new Enrollment { StudentId = students[0].Id, ClassSectionId = sections[0].ClassSectionId },
        //    new Enrollment { StudentId = students[0].Id, ClassSectionId = sections[1].ClassSectionId },
        //    new Enrollment { StudentId = students[0].Id, ClassSectionId = sections[4].ClassSectionId },
        //    new Enrollment { StudentId = students[1].Id, ClassSectionId = sections[0].ClassSectionId },
        //    new Enrollment { StudentId = students[1].Id, ClassSectionId = sections[2].ClassSectionId },
        //    new Enrollment { StudentId = students[2].Id, ClassSectionId = sections[1].ClassSectionId },
        //    new Enrollment { StudentId = students[2].Id, ClassSectionId = sections[3].ClassSectionId },
        //    new Enrollment { StudentId = students[3].Id, ClassSectionId = sections[4].ClassSectionId },
        //    new Enrollment { StudentId = students[4].Id, ClassSectionId = sections[5].ClassSectionId },
        //    new Enrollment { StudentId = students[5].Id, ClassSectionId = sections[0].ClassSectionId },
        //    new Enrollment { StudentId = students[6].Id, ClassSectionId = sections[2].ClassSectionId },
        //    new Enrollment { StudentId = students[7].Id, ClassSectionId = sections[3].ClassSectionId }
        //);

        //context.SaveChanges();
    }
}
