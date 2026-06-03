using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Collections.Generic;
using CourseManagementSystem.Features.Authentication;
using CourseManagementSystem.Features.Courses;
using CourseManagementSystem.Features.Enrollments;
using CourseManagementSystem.Shared;

namespace CourseManagementSystem.Features.Admin;

public class AdminDashboard
{
    private readonly CourseService _courseService;
    private readonly EnrollmentService _enrollmentService;
    private readonly AdminUser _adminUser;
    private readonly string _reportsDirectory;

    public AdminDashboard(AdminUser admin, CourseService courseService, EnrollmentService enrollmentService)
    {
        _adminUser = admin;
        _courseService = courseService;
        _enrollmentService = enrollmentService;
        _reportsDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "reports");
        Directory.CreateDirectory(_reportsDirectory);
    }

    public void ShowMenu()
    {
        while (true)
        {
            ConsoleHelper.ClearScreen();
            ConsoleHelper.PrintSuccess(_adminUser.GetDashboardWelcomeMessage());

            ConsoleHelper.PrintMenu("ADMIN DASHBOARD", new string[] {
                "1. View All Courses",
                "2. View All Enrollments",
                "3. System Overview",
                "4. Edit Student/Faculty Records",
                "5. Logout"
            });

            string choice = ConsoleHelper.GetInput("Select an option (1-5)");
            switch (choice)
            {
                case "1":
                    ViewAllCourses();
                    break;
                case "2":
                    ViewAllEnrollments();
                    break;
                case "3":
                    ShowSystemOverview();
                    break;
                case "4":
                    EditUserRecords();
                    break;
                case "5":
                    if (ConsoleHelper.ConfirmAction("logout"))
                    {
                        return;
                    }
                    break;
                default:
                    ConsoleHelper.PrintError("Invalid option. Please choose between 1 and 5.");
                    break;
            }
        }
    }

    private void ViewAllCourses()
    {
        ConsoleHelper.PrintHeader("ALL COURSES");

        var courses = _courseService.GetAll().ToList();
        if (courses.Count == 0)
        {
            ConsoleHelper.PrintMessage("No courses found.", ConsoleColor.DarkYellow);
            return;
        }

        string[] headers = { "ID", "Code", "Course Name", "Credits", "Max Seats", "Seats Left", "Faculty ID" };
        int[] widths = { 4, 10, 30, 8, 10, 10, 10 };
        var rows = courses.Select(c => new string[]
        {
            c.CourseId.ToString(),
            c.CourseCodeStr,
            c.CourseName,
            c.Credits.ToString(),
            c.MaxSeats.ToString(),
            c.AvailableSeats.ToString(),
            c.FacultyId.ToString()
        }).ToList();

        ConsoleHelper.PrintTable(headers, widths, rows, new HashSet<int>());
        Console.WriteLine("\n[Press any key to return to Dashboard]");
        Console.ReadKey();
    }

    private void ViewAllEnrollments()
    {
        ConsoleHelper.PrintHeader("ALL SYSTEM ENROLLMENTS");

        var enrollments = DataStore.Enrollments;
        if (enrollments.Count == 0)
        {
            ConsoleHelper.PrintMessage("No enrollments found in the system.", ConsoleColor.DarkYellow);
            return;
        }

        string[] headers = { "Enroll ID", "Student ID", "Student Name", "Course Code", "Enroll Date", "Status" };
        int[] widths = { 10, 10, 20, 12, 20, 10 };
        var rows = new List<string[]>();

        foreach (var e in enrollments)
        {
            var student = DataStore.Students.FirstOrDefault(s => s.Id == e.StudentId);
            var course = _courseService.GetById(e.CourseId);

            rows.Add(new string[]
            {
                e.EnrollmentId.ToString(),
                e.StudentId.ToString(),
                student?.Name ?? "Unknown",
                course.CourseCodeStr,
                e.EnrollDate.ToString("yyyy-MM-dd HH:mm"),
                e.Status.ToString()
            });
        }

        ConsoleHelper.PrintTable(headers, widths, rows, new HashSet<int>());
        Console.WriteLine("\n[Press any key to return to Dashboard]");
        Console.ReadKey();
    }

    private void ShowSystemOverview()
    {
        ConsoleHelper.PrintHeader("SYSTEM OVERVIEW METRICS");

        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("┌────────────────────────────────────────────────────────────────┐");
        Console.Write("│ ");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("SYSTEM STATS SUMMARY".PadRight(62));
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("│");
        Console.WriteLine("├────────────────────────────────────────────────────────────────┤");

        Console.Write("│ ");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write($"Total Registered Students : {DataStore.Students.Count.ToString().PadRight(36)}".PadRight(62));
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("│");

        Console.Write("│ ");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write($"Total Registered Faculty  : {DataStore.Faculty.Count.ToString().PadRight(36)}".PadRight(62));
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("│");

        Console.Write("│ ");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write($"Total Active Courses      : {DataStore.Courses.Count.ToString().PadRight(36)}".PadRight(62));
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("│");

        Console.Write("│ ");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write($"Total Enrollments Recorded: {DataStore.Enrollments.Count.ToString().PadRight(36)}".PadRight(62));
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("│");

        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("└────────────────────────────────────────────────────────────────┘");
        Console.ResetColor();
        Console.WriteLine();

        ConsoleHelper.PrintMessage("⚡ COURSE SEAT AVAILABILITY STATUS DETAILS:", ConsoleColor.Cyan);

        string[] headers = { "Course Code", "Course Name", "Seats Left", "Max Seats" };
        int[] widths = { 12, 30, 12, 10 };
        var rows = DataStore.Courses.Select(c => new string[]
        {
            c.CourseCodeStr,
            c.CourseName,
            c.AvailableSeats.ToString(),
            c.MaxSeats.ToString()
        }).ToList();

        ConsoleHelper.PrintTable(headers, widths, rows, new HashSet<int>());
        Console.WriteLine();

        ConsoleHelper.PrintMenu("Select Report Export Format", new string[] {
            "1. Export Roster Report (CSV)",
            "2. Export Course Enrollment Sheet (Excel .xls)",
            "3. Export System Overview Document (Word .doc)",
            "4. Cancel"
        });

        string choice = ConsoleHelper.GetInput("Select export option (1-4)");
        switch (choice)
        {
            case "1":
                if (ConsoleHelper.ConfirmAction("export CSV report"))
                {
                    string path = Path.Combine(_reportsDirectory, $"Enrollments_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
                    ExportToCsv(path);
                    ConsoleHelper.PrintSuccess($"CSV file exported successfully at: {path}");
                }
                break;
            case "2":
                if (ConsoleHelper.ConfirmAction("export Excel spreadsheet"))
                {
                    string path = Path.Combine(_reportsDirectory, $"Enrollments_{DateTime.Now:yyyyMMdd_HHmmss}.xls");
                    ExportToExcel(path);
                    ConsoleHelper.PrintSuccess($"Excel file (.xls) exported successfully at: {path}");
                }
                break;
            case "3":
                if (ConsoleHelper.ConfirmAction("export Word document"))
                {
                    string path = Path.Combine(_reportsDirectory, $"SystemOverview_{DateTime.Now:yyyyMMdd_HHmmss}.doc");
                    ExportToWord(path);
                    ConsoleHelper.PrintSuccess($"Word document (.doc) exported successfully at: {path}");
                }
                break;
            case "4":
            default:
                ConsoleHelper.PrintMessage("Export cancelled.", ConsoleColor.DarkGray);
                break;
        }

        Console.WriteLine("\n[Press any key to return to Dashboard]");
        Console.ReadKey();
    }

    private string GetSystemOverviewText()
    {
        var sb = new StringBuilder();
        sb.AppendLine("==================================================");
        sb.AppendLine("         COURSE MANAGEMENT SYSTEM (CMS)           ");
        sb.AppendLine("                 SYSTEM OVERVIEW                  ");
        sb.AppendLine("==================================================");
        sb.AppendLine($"Generated At: {DateTime.Now}");
        sb.AppendLine();
        sb.AppendLine($"Total Registered Students : {DataStore.Students.Count}");
        sb.AppendLine($"Total Registered Faculty  : {DataStore.Faculty.Count}");
        sb.AppendLine($"Total Active Courses      : {DataStore.Courses.Count}");
        sb.AppendLine($"Total Enrollments Recorded: {DataStore.Enrollments.Count}");
        sb.AppendLine();
        sb.AppendLine("------------------ COURSE SEAT STATUS ------------------");
        sb.AppendLine(string.Format("| {0,-10} | {1,-30} | {2,-10} | {3,-10} |", "Code", "Course Name", "Seats Left", "Max Seats"));
        sb.AppendLine("--------------------------------------------------------");
        foreach (var c in DataStore.Courses)
        {
            sb.AppendLine(string.Format("| {0,-10} | {1,-30} | {2,-10} | {3,-10} |", c.CourseCodeStr, c.CourseName.Length > 30 ? c.CourseName[..27] + "..." : c.CourseName, c.AvailableSeats, c.MaxSeats));
        }
        sb.AppendLine("--------------------------------------------------------");
        return sb.ToString();
    }

    private void ExportToCsv(string path)
    {
        var sb = new StringBuilder();
        sb.AppendLine("EnrollmentId,StudentName,CourseCode,CourseName,EnrollDate,Status");
        foreach (var e in DataStore.Enrollments)
        {
            var student = DataStore.Students.FirstOrDefault(s => s.Id == e.StudentId);
            var course = _courseService.GetById(e.CourseId);
            sb.AppendLine($"{e.EnrollmentId},\"{student?.Name ?? "Unknown"}\",\"{course.CourseCodeStr}\",\"{course.CourseName}\",{e.EnrollDate:yyyy-MM-dd HH:mm:ss},{e.Status}");
        }
        File.WriteAllText(path, sb.ToString());
    }

    private void ExportToExcel(string path)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<html xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" xmlns=\"http://www.w3.org/TR/REC-html40\">");
        sb.AppendLine("<head>");
        sb.AppendLine("<style>");
        sb.AppendLine("  table { border-collapse: collapse; font-family: Arial, sans-serif; }");
        sb.AppendLine("  th { background-color: #4CAF50; color: white; border: 1px solid #ddd; padding: 8px; text-align: left; }");
        sb.AppendLine("  td { border: 1px solid #ddd; padding: 8px; }");
        sb.AppendLine("  .title { font-size: 16pt; font-weight: bold; color: #333; margin-bottom: 10px; }");
        sb.AppendLine("</style>");
        sb.AppendLine("</head>");
        sb.AppendLine("<body>");
        sb.AppendLine("  <div class=\"title\">CMS Course Enrollment Roster Report</div>");
        sb.AppendLine($"  <p>Generated on: {DateTime.Now}</p>");
        sb.AppendLine("  <table>");
        sb.AppendLine("    <tr>");
        sb.AppendLine("      <th>Enrollment ID</th>");
        sb.AppendLine("      <th>Student Name</th>");
        sb.AppendLine("      <th>Course Code</th>");
        sb.AppendLine("      <th>Course Name</th>");
        sb.AppendLine("      <th>Enrollment Date</th>");
        sb.AppendLine("      <th>Status</th>");
        sb.AppendLine("    </tr>");

        foreach (var e in DataStore.Enrollments)
        {
            var student = DataStore.Students.FirstOrDefault(s => s.Id == e.StudentId);
            var course = _courseService.GetById(e.CourseId);
            sb.AppendLine("    <tr>");
            sb.AppendLine($"      <td>{e.EnrollmentId}</td>");
            sb.AppendLine($"      <td>{student?.Name ?? "Unknown"}</td>");
            sb.AppendLine($"      <td>{course.CourseCodeStr}</td>");
            sb.AppendLine($"      <td>{course.CourseName}</td>");
            sb.AppendLine($"      <td>{e.EnrollDate:yyyy-MM-dd HH:mm:ss}</td>");
            sb.AppendLine($"      <td>{e.Status}</td>");
            sb.AppendLine("    </tr>");
        }

        sb.AppendLine("  </table>");
        sb.AppendLine("</body>");
        sb.AppendLine("</html>");

        File.WriteAllText(path, sb.ToString());
    }

    private void ExportToWord(string path)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<html xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:w=\"urn:schemas-microsoft-com:office:word\" xmlns=\"http://www.w3.org/TR/REC-html40\">");
        sb.AppendLine("<head>");
        sb.AppendLine("<style>");
        sb.AppendLine("  body { font-family: 'Segoe UI', Arial, sans-serif; margin: 40px; color: #333; }");
        sb.AppendLine("  h1 { color: #2E5B82; border-bottom: 2px solid #2E5B82; padding-bottom: 8px; font-size: 20pt; }");
        sb.AppendLine("  h2 { color: #4682B4; margin-top: 20px; font-size: 14pt; }");
        sb.AppendLine("  table { width: 100%; border-collapse: collapse; margin-top: 15px; }");
        sb.AppendLine("  th { background-color: #2E5B82; color: white; border: 1px solid #ccc; padding: 8px; text-align: left; }");
        sb.AppendLine("  td { border: 1px solid #ccc; padding: 8px; }");
        sb.AppendLine("  .meta { color: #666; font-style: italic; margin-bottom: 15px; }");
        sb.AppendLine("</style>");
        sb.AppendLine("</head>");
        sb.AppendLine("<body>");
        sb.AppendLine("  <h1>Course Management System (CMS)</h1>");
        sb.AppendLine("  <div class=\"meta\">System Overview Summary & Audit Report</div>");
        sb.AppendLine($"  <p><strong>Date of Report:</strong> {DateTime.Now}</p>");
        sb.AppendLine("  <hr/>");

        sb.AppendLine("  <h2>1. Metrics Summary Table</h2>");
        sb.AppendLine("  <table>");
        sb.AppendLine("    <tr><th>Metric</th><th>Value</th></tr>");
        sb.AppendLine($"    <tr><td>Total Registered Students</td><td>{DataStore.Students.Count}</td></tr>");
        sb.AppendLine($"    <tr><td>Total Registered Faculty</td><td>{DataStore.Faculty.Count}</td></tr>");
        sb.AppendLine($"    <tr><td>Total Active Courses</td><td>{DataStore.Courses.Count}</td></tr>");
        sb.AppendLine($"    <tr><td>Total System Enrollments</td><td>{DataStore.Enrollments.Count}</td></tr>");
        sb.AppendLine("  </table>");

        sb.AppendLine("  <h2>2. Course Status Breakdown</h2>");
        sb.AppendLine("  <table>");
        sb.AppendLine("    <tr><th>Course Code</th><th>Course Name</th><th>Credits</th><th>Seats Available</th><th>Max Seats</th></tr>");
        foreach (var c in DataStore.Courses)
        {
            sb.AppendLine("    <tr>");
            sb.AppendLine($"      <td>{c.CourseCodeStr}</td>");
            sb.AppendLine($"      <td>{c.CourseName}</td>");
            sb.AppendLine($"      <td>{c.Credits}</td>");
            sb.AppendLine($"      <td>{c.AvailableSeats}</td>");
            sb.AppendLine($"      <td>{c.MaxSeats}</td>");
            sb.AppendLine("    </tr>");
        }
        sb.AppendLine("  </table>");
        sb.AppendLine("</body>");
        sb.AppendLine("</html>");

        File.WriteAllText(path, sb.ToString());
    }

    private void EditUserRecords()
    {
        while (true)
        {
            ConsoleHelper.ClearScreen();
            ConsoleHelper.PrintHeader("EDIT USER RECORDS");

            ConsoleHelper.PrintMenu("SELECT ROLE TO EDIT", new string[] {
                "1. Edit Student Record",
                "2. Edit Faculty Record",
                "3. Return to Admin Menu"
            });

            string choice = ConsoleHelper.GetInput("Select an option (1-3)");
            if (choice == "1")
            {
                EditStudentRecord();
            }
            else if (choice == "2")
            {
                EditFacultyRecord();
            }
            else if (choice == "3")
            {
                return;
            }
            else
            {
                ConsoleHelper.PrintError("Invalid option. Please choose between 1 and 3.");
                ConsoleHelper.PressAnyKeyToContinue();
            }
        }
    }

    private void EditStudentRecord()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.PrintHeader("EDIT STUDENT RECORD");
        
        if (DataStore.Students.Count == 0)
        {
            ConsoleHelper.PrintMessage("No students registered in the system.", ConsoleColor.DarkYellow);
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        // Print a table list of all students first so they can see them easily
        string[] headers = { "ID", "Username", "Name", "Email", "Major" };
        int[] widths = { 5, 15, 20, 25, 10 };
        var rows = DataStore.Students.Select(s => new string[] {
            s.Id.ToString(),
            s.Credentials.Username,
            s.Name,
            s.Email,
            s.Major
        }).ToList();

        // Highlight editable fields in yellow! The Name (col 2), Email (col 3), and Major (col 4) are editable!
        ConsoleHelper.PrintTable(headers, widths, rows, new HashSet<int> { 2, 3, 4 });

        string searchUsername = ConsoleHelper.GetInput("Enter Username of Student to edit");
        var student = DataStore.Students.FirstOrDefault(s => s.Credentials.Username.Equals(searchUsername, StringComparison.OrdinalIgnoreCase));

        if (student == null)
        {
            ConsoleHelper.PrintError("Student username not found.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        while (true)
        {
            ConsoleHelper.ClearScreen();
            ConsoleHelper.PrintHeader($"EDITING STUDENT: {student.Credentials.Username}");
            ConsoleHelper.PrintMenu("SELECT FIELD TO EDIT", new string[] {
                "1. Edit Name",
                "2. Edit Email",
                "3. Edit Major",
                "4. Reset Password",
                "5. Done"
            });

            string fieldChoice = ConsoleHelper.GetInput("Select field to edit (1-5)");
            if (fieldChoice == "1")
            {
                string newName = ConsoleHelper.GetInput("Enter New Name");
                if (!string.IsNullOrWhiteSpace(newName))
                {
                    student.Name = newName;
                    ConsoleHelper.PrintSuccess("Student name updated successfully!");
                    ConsoleHelper.LogOperation($"Admin edited Name for student {student.Credentials.Username}.");
                }
                ConsoleHelper.PressAnyKeyToContinue();
            }
            else if (fieldChoice == "2")
            {
                string newEmail = ConsoleHelper.GetInput("Enter New Email");
                if (!string.IsNullOrWhiteSpace(newEmail))
                {
                    student.Email = newEmail;
                    ConsoleHelper.PrintSuccess("Student email updated successfully!");
                    ConsoleHelper.LogOperation($"Admin edited Email for student {student.Credentials.Username}.");
                }
                ConsoleHelper.PressAnyKeyToContinue();
            }
            else if (fieldChoice == "3")
            {
                string newMajor = ConsoleHelper.GetInput("Enter New Major");
                if (!string.IsNullOrWhiteSpace(newMajor))
                {
                    student.Major = newMajor;
                    ConsoleHelper.PrintSuccess("Student major updated successfully!");
                    ConsoleHelper.LogOperation($"Admin edited Major for student {student.Credentials.Username}.");
                }
                ConsoleHelper.PressAnyKeyToContinue();
            }
            else if (fieldChoice == "4")
            {
                string newPassword = ConsoleHelper.GetPasswordInput("Enter New Password");
                if (!string.IsNullOrWhiteSpace(newPassword))
                {
                    student.Credentials = new UserCredentials(student.Credentials.Username, DataStore.HashPassword(newPassword));
                    ConsoleHelper.PrintSuccess("Student password reset successfully!");
                    ConsoleHelper.LogOperation($"Admin reset Password for student {student.Credentials.Username}.");
                }
                ConsoleHelper.PressAnyKeyToContinue();
            }
            else if (fieldChoice == "5")
            {
                break;
            }
            else
            {
                ConsoleHelper.PrintError("Invalid option. Please choose between 1 and 5.");
                ConsoleHelper.PressAnyKeyToContinue();
            }
        }
    }

    private void EditFacultyRecord()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.PrintHeader("EDIT FACULTY RECORD");
        
        if (DataStore.Faculty.Count == 0)
        {
            ConsoleHelper.PrintMessage("No faculty registered in the system.", ConsoleColor.DarkYellow);
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        // Print a table list of all faculty first so they can see them easily
        string[] headers = { "ID", "Username", "Name", "Email", "Department" };
        int[] widths = { 5, 15, 20, 25, 15 };
        var rows = DataStore.Faculty.Select(f => new string[] {
            f.Id.ToString(),
            f.Credentials.Username,
            f.Name,
            f.Email,
            f.Department
        }).ToList();

        // Highlight editable fields in yellow! Name (col 2), Email (col 3), Department (col 4) are editable.
        ConsoleHelper.PrintTable(headers, widths, rows, new HashSet<int> { 2, 3, 4 });

        string searchUsername = ConsoleHelper.GetInput("Enter Username of Faculty to edit");
        var faculty = DataStore.Faculty.FirstOrDefault(f => f.Credentials.Username.Equals(searchUsername, StringComparison.OrdinalIgnoreCase));

        if (faculty == null)
        {
            ConsoleHelper.PrintError("Faculty username not found.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        while (true)
        {
            ConsoleHelper.ClearScreen();
            ConsoleHelper.PrintHeader($"EDITING FACULTY: {faculty.Credentials.Username}");
            ConsoleHelper.PrintMenu("SELECT FIELD TO EDIT", new string[] {
                "1. Edit Name",
                "2. Edit Email",
                "3. Edit Department",
                "4. Reset Password",
                "5. Done"
            });

            string fieldChoice = ConsoleHelper.GetInput("Select field to edit (1-5)");
            if (fieldChoice == "1")
            {
                string newName = ConsoleHelper.GetInput("Enter New Name");
                if (!string.IsNullOrWhiteSpace(newName))
                {
                    faculty.Name = newName;
                    ConsoleHelper.PrintSuccess("Faculty name updated successfully!");
                    ConsoleHelper.LogOperation($"Admin edited Name for faculty {faculty.Credentials.Username}.");
                }
                ConsoleHelper.PressAnyKeyToContinue();
            }
            else if (fieldChoice == "2")
            {
                string newEmail = ConsoleHelper.GetInput("Enter New Email");
                if (!string.IsNullOrWhiteSpace(newEmail))
                {
                    faculty.Email = newEmail;
                    ConsoleHelper.PrintSuccess("Faculty email updated successfully!");
                    ConsoleHelper.LogOperation($"Admin edited Email for faculty {faculty.Credentials.Username}.");
                }
                ConsoleHelper.PressAnyKeyToContinue();
            }
            else if (fieldChoice == "3")
            {
                string newDept = ConsoleHelper.GetInput("Enter New Department");
                if (!string.IsNullOrWhiteSpace(newDept))
                {
                    faculty.Department = newDept;
                    ConsoleHelper.PrintSuccess("Faculty department updated successfully!");
                    ConsoleHelper.LogOperation($"Admin edited Department for faculty {faculty.Credentials.Username}.");
                }
                ConsoleHelper.PressAnyKeyToContinue();
            }
            else if (fieldChoice == "4")
            {
                string newPassword = ConsoleHelper.GetPasswordInput("Enter New Password");
                if (!string.IsNullOrWhiteSpace(newPassword))
                {
                    faculty.Credentials = new UserCredentials(faculty.Credentials.Username, DataStore.HashPassword(newPassword));
                    ConsoleHelper.PrintSuccess("Faculty password reset successfully!");
                    ConsoleHelper.LogOperation($"Admin reset Password for faculty {faculty.Credentials.Username}.");
                }
                ConsoleHelper.PressAnyKeyToContinue();
            }
            else if (fieldChoice == "5")
            {
                break;
            }
            else
            {
                ConsoleHelper.PrintError("Invalid option. Please choose between 1 and 5.");
                ConsoleHelper.PressAnyKeyToContinue();
            }
        }
    }
}
