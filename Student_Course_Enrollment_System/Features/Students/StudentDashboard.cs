using System;
using System.Collections.Generic;
using System.Linq;
using CourseManagementSystem.Features.Authentication;
using CourseManagementSystem.Features.Courses;
using CourseManagementSystem.Features.Enrollments;
using CourseManagementSystem.Shared;
using CourseManagementSystem.Exceptions;

namespace CourseManagementSystem.Features.Students;

public class StudentDashboard
{
    private readonly CourseService _courseService;
    private readonly EnrollmentService _enrollmentService;
    private readonly StudentUser _studentUser;

    public StudentDashboard(StudentUser student, CourseService courseService, EnrollmentService enrollmentService)
    {
        _studentUser = student;
        _courseService = courseService;
        _enrollmentService = enrollmentService;
    }

    public void ShowMenu()
    {
        while (true)
        {
            ConsoleHelper.ClearScreen();
            ConsoleHelper.PrintSuccess(_studentUser.GetDashboardWelcomeMessage());

            ConsoleHelper.PrintMenu("STUDENT DASHBOARD", new string[] {
                "1. Browse Courses",
                "2. Enroll In Course",
                "3. Drop Course",
                "4. Current Enrollments",
                "5. Enrollment History",
                "6. Seat Availability",
                "7. Logout"
            });

            // PERSISTENT SUMMARY FEED (Enrollment schedule & history is never hidden!)
            PrintPersistentStudentInfo();

            string choice = ConsoleHelper.GetInput("Select an option (1-7)");
            switch (choice)
            {
                case "1":
                    BrowseCourses(interactive: true);
                    break;
                case "2":
                    EnrollInCourse();
                    break;
                case "3":
                    DropCourse();
                    break;
                case "4":
                    ShowCurrentEnrollments();
                    break;
                case "5":
                    ShowEnrollmentHistory();
                    break;
                case "6":
                    ShowSeatAvailability();
                    break;
                case "7":
                    if (ConsoleHelper.ConfirmAction("logout"))
                    {
                        return;
                    }
                    break;
                default:
                    ConsoleHelper.PrintError("Invalid option. Please choose between 1 and 7.");
                    ConsoleHelper.PressAnyKeyToContinue();
                    break;
            }
        }
    }

    private void PrintPersistentStudentInfo()
    {
        var active = _enrollmentService.GetStudentActiveEnrollments(_studentUser.Id).ToList();
        int totalCredits = _enrollmentService.GetStudentCredits(_studentUser.Id);
        var allHistory = _enrollmentService.GetStudentHistory(_studentUser.Id).ToList();

        string pad = ConsoleHelper.GetCenterPadding(66);

        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.Write(pad); Console.WriteLine("┌────────────────────────────────────────────────────────────────┐");
        Console.Write(pad); Console.Write("│ ");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("⚡ PERSISTENT ACADEMIC STATUS SUMMARY".PadRight(62));
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("│");
        Console.Write(pad); Console.WriteLine("├────────────────────────────────────────────────────────────────┤");

        Console.Write(pad); Console.Write("│ ");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write($"★ Active Classes Enrolled: {active.Count}/4  |  Total Credit Load: {totalCredits}/15".PadRight(62));
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("│");

        Console.Write(pad); Console.Write("│ ");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("Current Schedule: ");
        if (active.Count > 0)
        {
            var courseCodes = active.Select(e => _courseService.GetById(e.CourseId).CourseCodeStr);
            string scheduleStr = string.Join(", ", courseCodes);
            Console.ForegroundColor = ConsoleColor.Yellow;
            if (scheduleStr.Length > 44) scheduleStr = scheduleStr.Substring(0, 41) + "...";
            Console.Write(scheduleStr.PadRight(44));
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("No current active schedules.".PadRight(44));
        }
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("│");

        Console.Write(pad); Console.WriteLine("├────────────────────────────────────────────────────────────────┤");
        Console.Write(pad); Console.Write("│ ");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("⚡ RECENT TRANSACTION HISTORY LOG (PERMANENT FEED)".PadRight(62));
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("│");
        Console.Write(pad); Console.WriteLine("├────────────────────────────────────────────────────────────────┤");

        if (allHistory.Count > 0)
        {
            var recent = allHistory.OrderByDescending(h => h.Timestamp).Take(3).ToList();
            foreach (var h in recent)
            {
                var course = _courseService.GetById(h.CourseId);
                string symbol = h.Action == "Dropped" ? "✘" : "✔";
                ConsoleColor col = h.Action == "Dropped" ? ConsoleColor.Red : ConsoleColor.Green;
                
                Console.Write(pad); Console.Write("│ ");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write($"[{h.Timestamp:HH:mm:ss}] ");
                Console.ForegroundColor = col;
                Console.Write($"{symbol} {h.Action.PadRight(8)}");
                Console.ForegroundColor = ConsoleColor.White;
                
                string detail = $" - {course.CourseCodeStr}: {course.CourseName}";
                if (detail.Length > 39) detail = detail.Substring(0, 36) + "...";
                Console.Write(detail.PadRight(39));
                
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine(" │");
            }
        }
        else
        {
            Console.Write(pad); Console.Write("│ ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("No transaction logs found.".PadRight(62));
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("│");
        }

        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.Write(pad); Console.WriteLine("└────────────────────────────────────────────────────────────────┘");
        Console.ResetColor();
        Console.WriteLine();
    }

    private void BrowseCourses(bool interactive)
    {
        ConsoleHelper.PrintHeader("BROWSE COURSES");
        string searchQuery = ConsoleHelper.GetInput("Enter search keyword (or leave blank to view all)");

        var courses = _courseService.Search(searchQuery).ToList();
        if (courses.Count == 0)
        {
            ConsoleHelper.PrintMessage("No courses matched your search query.", ConsoleColor.DarkYellow);
            return;
        }

        string[] headers = { "ID", "Code", "Course Name", "Credits", "Seats Left", "Max Seats" };
        int[] widths = { 4, 10, 30, 8, 12, 10 };
        var rows = courses.Select(c => new string[]
        {
            c.CourseId.ToString(),
            c.CourseCodeStr,
            c.CourseName,
            c.Credits.ToString(),
            c.AvailableSeats.ToString(),
            c.MaxSeats.ToString()
        }).ToList();

        ConsoleHelper.PrintTable(headers, widths, rows, new HashSet<int>());

        if (interactive)
        {
            Console.WriteLine();
            ConsoleHelper.PrintMessage("★ QUICK ACTIONS BELOW TABLE:", ConsoleColor.Cyan);
            ConsoleHelper.PrintCenteredMessage("E - Quick Enroll in Course | B - Back to Dashboard", ConsoleColor.White);
            string option = ConsoleHelper.GetInput("Choose quick action").ToUpper();
            if (option == "E")
            {
                EnrollInCourse();
            }
        }
    }

    private void EnrollInCourse()
    {
        ConsoleHelper.PrintHeader("ENROLL IN COURSE");
        string courseCode = ConsoleHelper.GetInput("Enter Course Code to Enroll").ToUpper();

        try
        {
            var course = _courseService.GetByCode(courseCode);

            ConsoleHelper.PrintMessage($"Course Name: {course.CourseName}", ConsoleColor.Cyan);
            ConsoleHelper.PrintMessage($"Credits: {course.Credits} | Available Seats: {course.AvailableSeats}/{course.MaxSeats}", ConsoleColor.Cyan);

            if (ConsoleHelper.ConfirmAction($"enroll in '{course.CourseCodeStr}'"))
            {
                _enrollmentService.Enroll(_studentUser.Id, course.CourseId);
                ConsoleHelper.PrintSuccess($"Successfully enrolled in '{course.CourseCodeStr}'!");
                ConsoleHelper.LogOperation($"Student '{_studentUser.Credentials.Username}' successfully enrolled in course '{course.CourseCodeStr}'.");
            }
        }
        catch (CourseNotFoundException ex)
        {
            ConsoleHelper.PrintError(ex.Message);
        }
        catch (SeatUnavailableException ex)
        {
            ConsoleHelper.PrintError(ex.Message);
        }
        catch (DuplicateEnrollmentException ex)
        {
            ConsoleHelper.PrintError(ex.Message);
        }
        catch (CreditsException ex)
        {
            ConsoleHelper.PrintError(ex.Message);
        }
        catch (MaxCourseException ex)
        {
            ConsoleHelper.PrintError(ex.Message);
        }
        catch (Exception ex)
        {
            ConsoleHelper.PrintError($"An unexpected error occurred: {ex.Message}");
        }
    }

    private void DropCourse()
    {
        ConsoleHelper.PrintHeader("DROP COURSE");

        var activeEnrollments = _enrollmentService.GetStudentActiveEnrollments(_studentUser.Id).ToList();

        if (activeEnrollments.Count == 0)
        {
            ConsoleHelper.PrintMessage("You are not currently enrolled in any courses.", ConsoleColor.DarkYellow);
            return;
        }

        ConsoleHelper.PrintMessage("Your Active Enrollments:", ConsoleColor.Cyan);
        foreach (var e in activeEnrollments)
        {
            var course = _courseService.GetById(e.CourseId);
            ConsoleHelper.PrintCenteredMessage($"- {course.CourseCodeStr}: {course.CourseName} ({course.Credits} Credits)", ConsoleColor.White);
        }

        Console.WriteLine();
        string courseCode = ConsoleHelper.GetInput("Enter Course Code to Drop").ToUpper();

        try
        {
            var courseToDrop = _courseService.GetByCode(courseCode);

            if (ConsoleHelper.ConfirmAction($"DROP the course '{courseToDrop.CourseCodeStr}: {courseToDrop.CourseName}'"))
            {
                _enrollmentService.Drop(_studentUser.Id, courseToDrop.CourseId);
                ConsoleHelper.PrintSuccess($"Successfully dropped course '{courseToDrop.CourseCodeStr}'!");
                ConsoleHelper.LogOperation($"Student '{_studentUser.Credentials.Username}' successfully dropped course '{courseToDrop.CourseCodeStr}'.");
            }
        }
        catch (CourseNotFoundException ex)
        {
            ConsoleHelper.PrintError(ex.Message);
        }
        catch (EnrollmentException ex)
        {
            ConsoleHelper.PrintError(ex.Message);
        }
        catch (Exception ex)
        {
            ConsoleHelper.PrintError($"An unexpected error occurred: {ex.Message}");
        }
    }

    private void ShowCurrentEnrollments()
    {
        ConsoleHelper.PrintHeader("CURRENT ENROLLMENTS");

        var active = _enrollmentService.GetStudentActiveEnrollments(_studentUser.Id).ToList();

        if (active.Count == 0)
        {
            ConsoleHelper.PrintMessage("You have no active enrollments.", ConsoleColor.DarkYellow);
            return;
        }

        string[] headers = { "Course Code", "Course Name", "Credits", "Enroll Date" };
        int[] widths = { 12, 30, 8, 20 };
        var rows = new List<string[]>();

        foreach (var e in active)
        {
            var course = _courseService.GetById(e.CourseId);
            rows.Add(new string[]
            {
                course.CourseCodeStr,
                course.CourseName,
                course.Credits.ToString(),
                e.EnrollDate.ToString("yyyy-MM-dd HH:mm")
            });
        }

        ConsoleHelper.PrintTable(headers, widths, rows, new HashSet<int>());

        int totalCredits = _enrollmentService.GetStudentCredits(_studentUser.Id);
        ConsoleHelper.PrintMessage($"Total Current Credits: {totalCredits}/15", ConsoleColor.Cyan);

        ConsoleHelper.PressAnyKeyToContinue();
    }

    private void ShowEnrollmentHistory()
    {
        ConsoleHelper.PrintHeader("ENROLLMENT HISTORY");

        var allHistory = _enrollmentService.GetStudentHistory(_studentUser.Id).ToList();

        if (allHistory.Count == 0)
        {
            ConsoleHelper.PrintMessage("No enrollment history recorded.", ConsoleColor.DarkYellow);
            return;
        }

        string[] headers = { "Course Code", "Course Name", "Action Type", "Timestamp" };
        int[] widths = { 12, 30, 15, 20 };
        var rows = new List<string[]>();

        foreach (var h in allHistory)
        {
            var course = _courseService.GetById(h.CourseId);
            rows.Add(new string[]
            {
                course.CourseCodeStr,
                course.CourseName,
                h.Action,
                h.Timestamp.ToString("yyyy-MM-dd HH:mm")
            });
        }

        ConsoleHelper.PrintTable(headers, widths, rows, new HashSet<int>());

        ConsoleHelper.PressAnyKeyToContinue();
    }

    private void ShowSeatAvailability()
    {
        ConsoleHelper.PrintHeader("SEAT AVAILABILITY STATUS");

        var courses = _courseService.GetAll().ToList();

        string[] headers = { "Course Code", "Course Name", "Seats Left", "Status" };
        int[] widths = { 12, 30, 12, 10 };
        var rows = new List<string[]>();

        foreach (var c in courses)
        {
            string status = c.AvailableSeats > 0 ? "OPEN" : "FULL";
            rows.Add(new string[]
            {
                c.CourseCodeStr,
                c.CourseName,
                $"{c.AvailableSeats}/{c.MaxSeats}",
                status
            });
        }

        ConsoleHelper.PrintTable(headers, widths, rows, new HashSet<int>());

        ConsoleHelper.PressAnyKeyToContinue();
    }
}
