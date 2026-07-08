# The Super Cool School Plan
## CS492
### Date: 06/14/2026
#### Authors
- Amber Stone
- Mary Z.
- Andrew Stockwell
- Miguel V.
- James Elledge
- Joshua P.

![Static Badge](https://img.shields.io/badge/TSCSP-repo-red?logo=github)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-10.0-blue?logo=dotnet)
![Render.com](https://img.shields.io/badge/Render.com-deploy-green?logo=render)
![Neon.tech](https://img.shields.io/badge/Neon.tech-database-yellow?logo=neon)
[![creativecommons.org](https://img.shields.io/badge/license-CC_BY--SA_3.0-blue)](https://creativecommons.org/licenses/by-sa/3.0/)
![Discord](https://img.shields.io/badge/Discord-The--Super--cool--school--plan--group-purple?logo=discord)
![Infisical](https://img.shields.io/badge/Infisical-Secret--Management--Tool-orange?logo=inf)

# Table of Contents

<details>
 <summary><strong>Project Vision and Description</strong></summary>
 <ul>
 <li><a href="#project-scope">Project Scope</a></li>
 <li><a href="#project-objectives">Project Objectives</a></li>
 </ul>
</details>

<details>
 <summary><strong>Team Roles</strong></summary>
 <ul>
 <li><a href="#development-team-responsibilities">Development Team Responsibilities</a></li>
 </ul>
</details>

<details>
 <summary><strong>Team Collaboration and Methodology</strong></summary>
 <ul>
 <li><a href="#communication-methods">Communication Methods</a></li>
 <li><a href="#scrum-practices">Scrum Practices</a></li>
 </ul>
</details>

<details>
 <summary><strong>Definition of Done</strong></summary>
 <ul>
 <li><a href="#definition-of-done">Definition of Done</a></li>
 </ul>
</details>

<details>
 <summary><strong>Product Design</strong></summary>
 <ul>
 <li><a href="#high-level-system-design">High-Level System Design</a></li>
 <li><a href="#student-information-management-design">Student Information Management Design</a></li>
 <li><a href="#student-performance-management-design">Student Performance Management Design</a></li>
 <li><a href="#teacher-information-management-design">Teacher Information Management Design</a></li>
 <li><a href="#classroom-management-design">Classroom Management Design</a></li>
 <li><a href="#security-and-user-access-management-design">Security and User Access Management Design</a></li>
 <li><a href="#system-integration-testing-and-documentation-design">System Integration, Testing, and Documentation Design</a></li>
 <li><a href="#security-and-nonfunctional-requirements">Security and Nonfunctional Requirements</a></li>
</details>

<details>
 <summary><strong>Sprint Retrospective Summary Reports</strong></summary>
 <ul>
 <li><a href="#sprint-1-retrospective-summary-report">Sprint 1 Retrospective Summary Report</a></li>
 <li><a href="#sprint-2-retrospective-summary-report">Sprint 2 Retrospective Summary Report</a></li>
 </ul>
</details>

<details>
 <summary><strong>References</strong></summary>
 <ul>
 <li><a href="#references">References</a></li>
 </ul>
</details> 

# 1. Project Vision and Description


The Super Cool School Plan is designed to provide a centralized solution for managing student information, academic performance, teacher records, and classroom scheduling for a mid-sized public high school that supports both in-person and online learning environments. The goal of this system is to reduce paperwork, improve administrative efficiency, and provide accurate and secure access to school-related information for administrators, teachers, students, and support staff.

The system is intended for a campus with approximately 500–1,000 students and multiple academic departments. The Super Cool School Plan will support daily school operations by organizing classroom scheduling, tracking student performance, maintaining teacher records, and improving communication between faculty and administration.

The software will be web-based, allowing authorized users to securely access the system from school computers or remote locations. This will support hybrid learning environments where students may attend classes both in person and online. The system will also help school administrators reduce manual data entry errors and improve access to real-time academic information.

# Project Scope


- Student Information Management: Mary Z. will manage student records including names, student IDs, grade levels, contact information, attendance, and parent or guardian details.
- Student Performance Management: Andrew Stockwell will manage academic performance data including examination results, assignment grades, GPA tracking, student progress, and teacher feedback.
- Teacher Information Management: Amber Stone will maintain teacher information including qualifications, certifications, subjects taught, schedules, and classroom assignments.
- Classroom Management: Miguel V. will manage classroom scheduling, teacher assignments, student enrollment, lesson allocation, and ensure classrooms maintain the maximum capacity of 20 students.
- Security and User Access Management: James Elledge will manage who can access what information. This includes protection of sensitive student information, staff data, and institutional records to ensure compliance with privacy laws.
- System Integration, Testing, & Documentation: Joshua P. will be responsible for system integration, testing, bug tracking, documentation, and ensuring that all modules function together properly within the School Management System.

# Project Objectives

- Improve administrative efficiency
- Reduce paperwork and manual errors
- Maintain accurate student and teacher records
- Improve academic performance tracking
- Support classroom scheduling and organization
- Provide secure access to school data

# Contributing

The team will use the Scrum framework throughout the software development lifecycle.
* Product Owner: Responsible for prioritizing requirements and ensuring the product meets school board expectations.
* Scrum Master: Responsible for facilitating Scrum meetings, resolving blockers, and helping the team follow Agile principles.
## Development Team Responsibilities:
- Mary Z. – Student Information Management
Responsible for student personal records, attendance, contact information, and parent/guardian details.
- Miguel V. – Classroom Management
Responsible for classroom scheduling, teacher assignments, classroom allocation, and maintaining the 20-student classroom maximum.
- Andrew S. – Student Performance Management
Responsible for examination results, grades, GPA tracking, student progress reporting, and teacher feedback.
- Amber Stone – Teacher Information Management
Responsible for teacher qualifications, certifications, schedules, classroom assignments, and subjects taught.
- James E. – Security and User Access Management
Will be responsible for role-based access, data privacy, login systems, and permission management.
- Joshua P. – System Integration, Testing, and Documentation
Will be responsible for testing, system integration, bug tracking, and ensuring all modules function together properly.

# 3. Team Collaboration and Methodology

The team will use Agile Scrum methodology to organize development and communication.
Communication Methods:
•	Discord for updates and document sharing
•	Group chat for quick communication
•	Virtual meetings when needed
•	Whiteboard

Team members will complete assigned work individually and later integrate all project components into one final deliverable. Regular progress check-ins will be used to discuss deadlines, updates, and challenges.
The team will use GitHub for source code management, version control, collaboration, and integration of completed sprint work.
Team members will communicate weekly to discuss progress, deadlines, and any issues that may impact project completion.
Scrum Practices Include:
•	Product backlog creation
•	Sprint planning
•	Sprint reviews
•	Sprint retrospectives
•	Task prioritization

# 4. The Definition of “Done”

1.	Requirements are fully implemented
2.	Functionality works without major defects
3.	The feature has been tested and passes all required functionality checks
4.	Team members review completed work
5.	Documentation is completed and updated
6.	Acceptance criteria are met
7.	Bugs are resolved or documented
8.	The Scrum team approves completion
For example, classroom management functionality will only be considered complete when teacher assignments, student limits, and classroom scheduling work properly and have been reviewed by the team.

# 5. Product Design
![Design Diagram](./resources/project_architecture.jpg)

# 5.1 High-Level System Design

 - Technology Stack
	|Functionality|Technology|
	|:-----------|:---------|
	|Frontend|React|
	|Backend|ASP.NET Core|
	|Database|SQL Server|
	|Version Control|GitHub|
	|Development Methodology|Agile Scrum|

The Super Cool School Plan is designed as a web-based school management platform that supports student information management, student performance tracking, teacher information management, classroom scheduling, enrollment management, security, and system integration. The system follows a layered architecture to support maintainability, scalability, security, and future expansion during development in CS492.
 
# 5.2 Student Information Management Design

The Student Information Management module allows administrators to manage student records, attendance, contact information, and parent or guardian information.
### Main Functions
  - Create Student Profiles
  - Update Student Records
  - Search Student Records
  - Manage Attendance
  - Manage Parent and Guardian Information
## Use case Diagram- (US-1 through US-9)
### Actors:
  - Administrator
  - Teacher
  - System Administrator
  - Developer
### Use Cases:
  - ManageStudentProfiles
  - ManageTeacherProfiles
  - EnterGradesAndExams
  - GenerateGPAReports
  - ScheduleClasses
  - ManageEnrollment
  - SecureLogin
  - BackendSetup
  - SystemTesting
### Relationships:
```mermaid
graph TD
	A[Administrator] --> B[ManageStudentProfiles]
	A[Administrator] --> C[ManageTeacherProfiles]
	A[Administrator] --> D[ScheduleClasses]
	A[Administrator] --> E[ManageEnrollment]
	F[Teacher] --> G[EnterGradesAndExams]
	F[Teacher] --> H[GenerateGPAReports]
	I[SystemAdministrator] --> J[SecureLogin]
	K[Developer] --> L[BackendSetup]
	K[Developer] --> M[SystemTesting]
```

### Security Concerns
  - Only authorized users may edit student records.
  - Parent and guardian information must remain protected.
  - Unauthorized access attempts should be logged.

# 5.3 Student Performance Management Design
The Student Performance Management module allows authorized teachers and administrators to manage student academic records, examination scores, GPA calculations, and progress reports.

## Activity Flow Diagram for Grade Entry and GPA Calculation
```mermaid
flowchart TD
	A[Teacher Login] --> B[Verify Teacher Access]
	B[Verify Teacher Access] --> C[Select Assigned Class]
	C[Select Assigned Class] --> D[Select Student]
	D[Select Student] --> E[Enter Grade]
	E[Enter Grade] --> F[Validate Grade]
	G[Validate Grade] --> H[Save Grade]
	H[Save Grade] --> I[Update GPA]
	I[Update GPA] --> J[Generate Progress Report]
```

## Design Components
| Component | Purpose |
|:-----------|:---------|
| Grade Entry Form | Allows grade entry |
| Grade Validation | Prevents invalid grades |
| GPA Calculation | Calculates GPA automatically |
| Progress Reports | Displays student progress |
| Academic Records Database | Stores academic data |

 ### Security Concerns
  - Only authorized teachers may edit grades.
  - Grade changes must be logged.
  - Student academic records must be protected.


# References

•	Scrum Alliance. (n.d.). What is Scrum? 
•	Project Management Institute. (2021). Agile Practice Guide. 
•	IEEE. (2021). Software engineering standards and best practices.
•	Schwaber, K., & Sutherland, J. (2020). The Scrum Guide.

# Credits

- Amber Stone
- Mary Z.
- Andrew Stockwell
- Miguel V.
- James Elledge
- Joshua P.

# Made With ❤️ by The Super Cool School Plan Team

## Tools and Technologies Used
- Visual Studio Code
- Visual Studio 2026 Community Edition
- .NET 10.0 SDK
- ASP.NET Core 10.0
- Entity Framework Core 10.0
- Docker 24.0
- Render.com
- Neon.tech
- Infisical
- Discord
- GitHub
- Mermaid.js
- Markdown
- SonarQube
- PowerShell
- Bash
- Ubuntu 24.04 LTS
- Windows 11 Pro
- Nvidia Overlay
- Microsoft Clipchamp
- OBS Studio
- Fine Code Coverage