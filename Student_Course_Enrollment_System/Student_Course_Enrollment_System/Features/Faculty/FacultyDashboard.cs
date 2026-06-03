using System;
using System.Collections.Generic;
using System.Linq;
using CourseManagementSystem.Features.Authentication;
using CourseManagementSystem.Features.Courses;
using CourseManagementSystem.Shared;
using CourseManagementSystem.Exceptions;

namespace CourseManagementSystem.Features.Faculty;

public class FacultyDashboard
{
    private readonly CourseService _courseService;
    private readonly FacultyUser _facultyUser;

    public FacultyDashboard(FacultyUser faculty, CourseService courseService)
    {
        _facultyUser = faculty;
        _courseService = courseService;
    }

    public void ShowMenu()
    {
        while (true)
        {
            ConsoleHelper.ClearScreen();
            ConsoleHelper.PrintSuccess(_facultyUser.GetDashboardWelcomeMessage());

            ConsoleHelper.PrintMenu("FACULTY DASHBOARD", new string[] {
                "1. Add Course",
                "2. View All Courses",
                "3. Edit Course",
                "4. Delete Course",
                "5. Logout"
            });

            // PERSISTENT COURSES LOG
            PrintManagedCoursesInfo();

            string choice = ConsoleHelper.GetInput("Select an option (1-5)");
            switch (choice)
            {
                case "1":
                    AddCourse();
                    break;
                case "2":
                    ViewAllCourses(interactive: true);
                    break;
                case "3":
                    EditCourse();
                    break;
                case "4":
                    DeleteCourse();
                    break;
                case "5":
                    if (ConsoleHelper.ConfirmAction("logout"))
                    {
                        return;
                    }
                    break;
                default:
                    ConsoleHelper.PrintError("Invalid option. Please choose between 1 and 5.");
                    ConsoleHelper.PressAnyKeyToContinue();
                    break;
            }
        }
    }

    private void PrintManagedCoursesInfo()
    {
        var myCourses = _courseService.GetAll().Where(c => c.FacultyId == _facultyUser.Id).ToList();

        string pad = ConsoleHelper.GetCenterPadding(66);

        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.Write(pad); Console.WriteLine("┌────────────────────────────────────────────────────────────────┐");
        Console.Write(pad); Console.Write("│ ");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("⚡ PERSISTENT MANAGED COURSES SUMMARY".PadRight(62));
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("│");
        Console.Write(pad); Console.WriteLine("├────────────────────────────────────────────────────────────────┤");

        Console.Write(pad); Console.Write("│ ");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write($"★ Managed Department: {_facultyUser.Department.PadRight(40)}".Substring(0, 62));
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("│");

        Console.Write(pad); Console.Write("│ ");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write($"★ Total Courses Under Your Roster: {myCourses.Count.ToString().PadRight(28)}".PadRight(62));
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("│");

        Console.Write(pad); Console.Write("│ ");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("Your Roster: ");
        
        if (myCourses.Count > 0)
        {
            var courseCodes = myCourses.Select(c => $"{c.CourseCodeStr} ({c.AvailableSeats}/{c.MaxSeats})");
            string rosterStr = string.Join(", ", courseCodes);
            Console.ForegroundColor = ConsoleColor.Yellow;
            if (rosterStr.Length > 49) rosterStr = rosterStr.Substring(0, 46) + "...";
            Console.Write(rosterStr.PadRight(49));
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("No courses assigned under your account.".PadRight(49));
        }
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("│");

        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.Write(pad); Console.WriteLine("└────────────────────────────────────────────────────────────────┘");
        Console.ResetColor();
        Console.WriteLine();
    }

    private void ViewAllCourses(bool interactive)
    {
        ConsoleHelper.PrintHeader("COURSES LIST");

        var courses = _courseService.GetAll().ToList();
        if (courses.Count == 0)
        {
            ConsoleHelper.PrintMessage("No courses found in the system.", ConsoleColor.DarkYellow);
            return;
        }

        // Editable columns: Course Name (index 2), Credits (index 3), Max Seats (index 4)
        string[] headers = { "ID", "Code", "Course Name (Editable)", "Credits (Editable)", "Max Seats (Editable)", "Seats Left", "Faculty ID" };
        int[] widths = { 4, 10, 30, 20, 22, 10, 10 };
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

        var editableCols = new HashSet<int> { 2, 3, 4 };
        ConsoleHelper.PrintTable(headers, widths, rows, editableCols);

        if (interactive)
        {
            Console.WriteLine();
            ConsoleHelper.PrintMessage("★ QUICK ACTIONS BELOW TABLE:", ConsoleColor.Cyan);
            ConsoleHelper.PrintCenteredMessage("E - Quick Edit Course | D - Quick Delete Course | B - Back to Dashboard", ConsoleColor.White);
            string option = ConsoleHelper.GetInput("Choose quick action").ToUpper();
            if (option == "E")
            {
                EditCourse();
            }
            else if (option == "D")
            {
                DeleteCourse();
            }
        }
    }

    private void AddCourse()
    {
        ConsoleHelper.PrintHeader("ADD NEW COURSE");

        string code = ConsoleHelper.GetValidatedAndConfirmedInput(
            "Enter Course Code (e.g., CS-101)",
            input => System.Text.RegularExpressions.Regex.IsMatch(input?.Trim().ToUpper() ?? "", @"^[A-Z]+-\d+$"),
            "Invalid Course Code format. Must be like 'CS-101' or 'MATH-202'.",
            "Course Code"
        );

        string name = ConsoleHelper.GetValidatedAndConfirmedInput(
            "Enter Course Name",
            input => !string.IsNullOrWhiteSpace(input) && input.Length >= 5,
            "Course name must be at least 5 characters.",
            "Course Name"
        );

        int credits = int.Parse(ConsoleHelper.GetValidatedAndConfirmedInput(
            "Enter Credits (1-5)",
            input => int.TryParse(input, out int c) && c >= 1 && c <= 5,
            "Credits must be an integer between 1 and 5.",
            "Credits"
        ));

        int maxSeats = int.Parse(ConsoleHelper.GetValidatedAndConfirmedInput(
            "Enter Max Seats (1-100)",
            input => int.TryParse(input, out int s) && s >= 1 && s <= 100,
            "Max seats must be an integer between 1 and 100.",
            "Max Seats"
        ));

        try
        {
            var newCourse = new Course(0, code, name, credits, maxSeats, _facultyUser.Id);

            if (ConsoleHelper.ConfirmAction($"add new course '{code}: {name}'"))
            {
                _courseService.AddCourse(newCourse);
                ConsoleHelper.PrintSuccess($"Course '{code.ToUpper()}' successfully added!");
                ConsoleHelper.LogOperation($"Faculty '{_facultyUser.Credentials.Username}' added new course '{code.ToUpper()}'.");
            }
        }
        catch (CourseCodeException ex)
        {
            ConsoleHelper.PrintError(ex.Message);
        }
        catch (CreditsException ex)
        {
            ConsoleHelper.PrintError(ex.Message);
        }
        catch (CapacityException ex)
        {
            ConsoleHelper.PrintError(ex.Message);
        }
        catch (Exception ex)
        {
            ConsoleHelper.PrintError($"An unexpected error occurred: {ex.Message}");
        }
    }

    private void EditCourse()
    {
        ConsoleHelper.PrintHeader("EDIT COURSE");
        string courseCode = ConsoleHelper.GetInput("Enter Course Code to Edit").ToUpper();

        try
        {
            var course = _courseService.GetByCode(courseCode);

            if (course.FacultyId != _facultyUser.Id)
            {
                ConsoleHelper.PrintMessage("⚠ Note: This course is managed by another faculty member.", ConsoleColor.DarkYellow);
            }

            ConsoleHelper.PrintMessage($"Editing course '{course.CourseCodeStr}'. Leave field blank to keep current value.", ConsoleColor.Cyan);

            string nameInput = ConsoleHelper.GetValidatedAndConfirmedInput(
                $"New Course Name [{course.CourseName}] (or press enter to skip)",
                input => string.IsNullOrWhiteSpace(input) || input.Length >= 5,
                "Course name must be blank or at least 5 characters long.",
                "New Course Name"
            );
            string newName = string.IsNullOrWhiteSpace(nameInput) ? course.CourseName : nameInput;

            string creditsInput = ConsoleHelper.GetValidatedAndConfirmedInput(
                $"New Credits [{course.Credits}] (or press enter to skip)",
                input => string.IsNullOrWhiteSpace(input) || (int.TryParse(input, out int c) && c >= 1 && c <= 5),
                "Credits must be blank or an integer between 1 and 5.",
                "New Credits"
            );
            int newCredits = string.IsNullOrWhiteSpace(creditsInput) ? course.Credits : int.Parse(creditsInput);

            string seatsInput = ConsoleHelper.GetValidatedAndConfirmedInput(
                $"New Max Seats [{course.MaxSeats}] (or press enter to skip)",
                input => string.IsNullOrWhiteSpace(input) || (int.TryParse(input, out int s) && s >= 1 && s <= 100),
                "Max seats must be blank or an integer between 1 and 100.",
                "New Max Seats"
            );
            int newSeats = string.IsNullOrWhiteSpace(seatsInput) ? course.MaxSeats : int.Parse(seatsInput);

            var updatedCourse = new Course
            {
                CourseId = course.CourseId,
                CourseCodeStr = course.CourseCodeStr,
                CourseName = newName,
                Credits = newCredits,
                MaxSeats = newSeats,
                FacultyId = course.FacultyId
            };

            if (ConsoleHelper.ConfirmAction($"save changes to '{course.CourseCodeStr}'"))
            {
                _courseService.UpdateCourse(updatedCourse);
                ConsoleHelper.PrintSuccess("Course updated successfully!");
                ConsoleHelper.LogOperation($"Faculty '{_facultyUser.Credentials.Username}' updated course '{course.CourseCodeStr}'.");
            }
        }
        catch (CourseNotFoundException ex)
        {
            ConsoleHelper.PrintError(ex.Message);
        }
        catch (CreditsException ex)
        {
            ConsoleHelper.PrintError(ex.Message);
        }
        catch (CapacityException ex)
        {
            ConsoleHelper.PrintError(ex.Message);
        }
        catch (Exception ex)
        {
            ConsoleHelper.PrintError($"An unexpected error occurred: {ex.Message}");
        }
    }

    private void DeleteCourse()
    {
        ConsoleHelper.PrintHeader("DELETE COURSE");
        string courseCode = ConsoleHelper.GetInput("Enter Course Code to Delete").ToUpper();

        try
        {
            var course = _courseService.GetByCode(courseCode);

            if (ConsoleHelper.ConfirmAction($"DELETE the course '{course.CourseCodeStr}: {course.CourseName}' (This cannot be undone!)"))
            {
                _courseService.DeleteCourse(course.CourseId);
                ConsoleHelper.PrintSuccess("Course successfully deleted!");
                ConsoleHelper.LogOperation($"Faculty '{_facultyUser.Credentials.Username}' deleted course '{course.CourseCodeStr}'.");
            }
        }
        catch (CourseNotFoundException ex)
        {
            ConsoleHelper.PrintError(ex.Message);
        }
        catch (DeleteCourseException ex)
        {
            ConsoleHelper.PrintError(ex.Message);
        }
        catch (Exception ex)
        {
            ConsoleHelper.PrintError($"An unexpected error occurred: {ex.Message}");
        }
    }
}
