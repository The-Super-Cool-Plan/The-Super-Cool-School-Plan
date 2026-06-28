namespace StudentManagementSystem
{
    class Student
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string EnrollmentStatus { get; set; }
        public string Program { get; set; }

        public Student(int studentId, string fullName, string email,
                       string phoneNumber, string enrollmentStatus, string program)
        {
            StudentId = studentId;
            FullName = fullName;
            Email = email;
            PhoneNumber = phoneNumber;
            EnrollmentStatus = enrollmentStatus;
            Program = program;
        }

        public void DisplayProfile()
        {
            Console.WriteLine("================================");
            Console.WriteLine($"ID: {StudentId}");
            Console.WriteLine($"Name: {FullName}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Phone: {PhoneNumber}");
            Console.WriteLine($"Enrollment Status: {EnrollmentStatus}");
            Console.WriteLine($"Program: {Program}");
            Console.WriteLine("================================");
        }
    }

    class StudentManager
    {
        private readonly List<Student> students = new List<Student>();

        public void AddStudent(Student student)
        {
            students.Add(student);
            Console.WriteLine("Student added successfully.");
        }

        public void ViewAllStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No student records found.");
                return;
            }

            foreach (var student in students)
            {
                student.DisplayProfile();
            }
        }

        public Student FindStudentById(int id) => students.Find(s => s.StudentId == id);

        public void UpdateContactInfo(int id, string newEmail, string newPhone)
        {
            Student student = FindStudentById(id);

            if (student != null)
            {
                student.Email = newEmail;
                student.PhoneNumber = newPhone;
                Console.WriteLine("Contact information updated.");
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
        }

        public void UpdateEnrollmentStatus(int id, string newStatus)
        {
            Student student = FindStudentById(id);

            if (student != null)
            {
                student.EnrollmentStatus = newStatus;
                Console.WriteLine("Enrollment status updated.");
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
        }

        public void DeleteStudent(int id)
        {
            Student student = FindStudentById(id);

            if (student != null)
            {
                students.Remove(student);
                Console.WriteLine("Student record deleted.");
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            StudentManager manager = new StudentManager();

            manager.AddStudent(new Student(
                1001,
                "Alice Johnson",
                "alice.johnson@example.com",
                "555-1234",
                "Enrolled",
                "Computer Science"));

            manager.AddStudent(new Student(
                1002,
                "Michael Smith",
                "michael.smith@example.com",
                "555-5678",
                "Pending",
                "Business Administration"));

            Console.WriteLine("\nAll Student Records:");
            manager.ViewAllStudents();

            Console.WriteLine("\nUpdating Alice's contact information...");
            manager.UpdateContactInfo(
                1001,
                "alice.new@example.com",
                "555-9999");

            Console.WriteLine("\nUpdating Michael's enrollment status...");
            manager.UpdateEnrollmentStatus(
                1002,
                "Enrolled");

            Console.WriteLine("\nUpdated Records:");
            manager.ViewAllStudents();

            Console.WriteLine("\nDeleting Student ID 1002...");
            manager.DeleteStudent(1002);

            Console.WriteLine("\nRemaining Records:");
            manager.ViewAllStudents();
        }
    }
}