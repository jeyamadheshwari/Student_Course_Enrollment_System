using System;
using CourseManagementSystem.Shared;
using CourseManagementSystem.Features.Admin;
using CourseManagementSystem.Features.Faculty;
using CourseManagementSystem.Features.Students;
using CourseManagementSystem.Features.Courses;
using CourseManagementSystem.Features.Enrollments;

namespace CourseManagementSystem.Features.Authentication;

public class LoginScreen
{
    private readonly AuthService _authService;
    private readonly CourseService _courseService;
    private readonly EnrollmentService _enrollmentService;

    public LoginScreen(AuthService authService, CourseService courseService, EnrollmentService enrollmentService)
    {
        _authService = authService;
        _courseService = courseService;
        _enrollmentService = enrollmentService;
    }

    public void ShowGateway()
    {
        ConsoleHelper.PrintWelcomeBanner();

        while (true)
        {
            ConsoleHelper.ClearScreen();
            ConsoleHelper.PrintMenu("MAIN GATEWAY", new string[] {
                "1. Student Portal",
                "2. Faculty Portal",
                "3. Admin Portal",
                "4. Exit System"
            });

            string choice = ConsoleHelper.GetInput("Select an option (1-4)");
            switch (choice)
            {
                case "1":
                    ShowStudentPortalMenu();
                    break;
                case "2":
                    ShowFacultyPortalMenu();
                    break;
                case "3":
                    ShowAdminPortalMenu();
                    break;
                case "4":
                    if (ConsoleHelper.ConfirmAction("exit the system"))
                    {
                        ConsoleHelper.PrintSuccess("Thank you for using Course Management System. Goodbye!");
                        return;
                    }
                    break;
                default:
                    ConsoleHelper.PrintError("Invalid option. Please choose between 1 and 4.");
                    ConsoleHelper.PressAnyKeyToContinue();
                    break;
            }
        }
    }

    private void ShowStudentPortalMenu()
    {
        while (true)
        {
            ConsoleHelper.ClearScreen();
            ConsoleHelper.PrintMenu("STUDENT PORTAL", new string[] {
                "1. Login Student",
                "2. Register Student",
                "3. Return to Main Menu"
            });

            string choice = ConsoleHelper.GetInput("Select an option (1-3)");
            switch (choice)
            {
                case "1":
                    PerformLogin(Role.Student);
                    break;
                case "2":
                    PerformRegistration(Role.Student);
                    break;
                case "3":
                    return;
                default:
                    ConsoleHelper.PrintError("Invalid option. Please choose between 1 and 3.");
                    ConsoleHelper.PressAnyKeyToContinue();
                    break;
            }
        }
    }

    private void ShowFacultyPortalMenu()
    {
        while (true)
        {
            ConsoleHelper.ClearScreen();
            ConsoleHelper.PrintMenu("FACULTY PORTAL", new string[] {
                "1. Login Faculty",
                "2. Register Faculty",
                "3. Return to Main Menu"
            });

            string choice = ConsoleHelper.GetInput("Select an option (1-3)");
            switch (choice)
            {
                case "1":
                    PerformLogin(Role.Faculty);
                    break;
                case "2":
                    PerformRegistration(Role.Faculty);
                    break;
                case "3":
                    return;
                default:
                    ConsoleHelper.PrintError("Invalid option. Please choose between 1 and 3.");
                    ConsoleHelper.PressAnyKeyToContinue();
                    break;
            }
        }
    }

    private void ShowAdminPortalMenu()
    {
        while (true)
        {
            ConsoleHelper.ClearScreen();
            ConsoleHelper.PrintMenu("ADMIN PORTAL", new string[] {
                "1. Login Admin",
                "2. Run Edge-Cases & Programmatic Test Suite",
                "3. Return to Main Menu"
            });

            string choice = ConsoleHelper.GetInput("Select an option (1-3)");
            switch (choice)
            {
                case "1":
                    PerformLogin(Role.Admin);
                    break;
                case "2":
                    SystemTestSuite.RunTests();
                    break;
                case "3":
                    return;
                default:
                    ConsoleHelper.PrintError("Invalid option. Please choose between 1 and 3.");
                    ConsoleHelper.PressAnyKeyToContinue();
                    break;
            }
        }
    }

    private void PerformLogin(Role expectedRole)
    {
        string roleHeader = expectedRole switch
        {
            Role.Student => "STUDENT LOGIN",
            Role.Faculty => "FACULTY LOGIN",
            Role.Admin => "ADMIN LOGIN",
            _ => "USER LOGIN"
        };
        string exampleUsername = expectedRole switch
        {
            Role.Student => "student-101",
            Role.Faculty => "faculty-101",
            Role.Admin => "admin-101",
            _ => "user-101"
        };

        ConsoleHelper.PrintHeader(roleHeader);

        string username = ConsoleHelper.GetUsernameInput($"Enter Username (e.g. {exampleUsername})");
        string password = ConsoleHelper.GetPasswordInput("Enter Password");

        var user = _authService.LoginAsync(username, password).GetAwaiter().GetResult();
        if (user == null)
        {
            ConsoleHelper.PrintError("Invalid username or password.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        // Enforce role-based login gate
        if (user.UserRole != expectedRole)
        {
            ConsoleHelper.PrintError($"Access Denied: This account is registered as a {user.UserRole} and cannot log in to the {expectedRole} Portal.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        ConsoleHelper.PrintSuccess("Login successful!");
        ConsoleHelper.LogOperation($"User '{username}' ({expectedRole}) successfully logged in.");
        System.Threading.Thread.Sleep(800);

        // Polymorphic Dispatch based on role
        if (user is AdminUser admin)
        {
            var adminUI = new AdminDashboard(admin, _courseService, _enrollmentService);
            adminUI.ShowMenu();
        }
        else if (user is FacultyUser faculty)
        {
            var facultyUI = new FacultyDashboard(faculty, _courseService);
            facultyUI.ShowMenu();
        }
        else if (user is StudentUser student)
        {
            var studentUI = new StudentDashboard(student, _courseService, _enrollmentService);
            studentUI.ShowMenu();
        }
    }

    private void PerformRegistration(Role role)
    {
        string roleHeader = role == Role.Student ? "STUDENT REGISTRATION" : "FACULTY REGISTRATION";
        ConsoleHelper.PrintHeader(roleHeader);

        string exampleUsername = role == Role.Student ? "student-105" : "faculty-105";
        string username = ConsoleHelper.GetUsernameInput($"Enter Username (must be prefix-number e.g. {exampleUsername})");

        if (DataStore.UsernameExists(username))
        {
            ConsoleHelper.PrintError($"Username '{username}' already exists. Please choose another.");
            ConsoleHelper.PressAnyKeyToContinue();
            return;
        }

        string name = ConsoleHelper.GetValidatedAndConfirmedInput(
            "Enter Full Name",
            input => !string.IsNullOrWhiteSpace(input) && input.Length >= 2,
            "Name must be at least 2 characters long.",
            "Full Name"
        );

        string email = ConsoleHelper.GetValidatedAndConfirmedInput(
            "Enter Email Address",
            input => ValidationHelper.IsValidEmail(input),
            "Please enter a valid email address (e.g., test@domain.com).",
            "Email Address"
        );

        // This utilizes the custom double-verification secure password validation loop
        string password = ConsoleHelper.GetPasswordInput("Enter Password (min 6 chars)");

        if (role == Role.Student)
        {
            string major = ConsoleHelper.GetValidatedAndConfirmedInput(
                "Enter Major (e.g., CS, IT, ME)",
                input => !string.IsNullOrWhiteSpace(input),
                "Major cannot be empty.",
                "Major"
            );

            if (ConsoleHelper.ConfirmAction($"SUBMIT student registration for '{name}' with Username '{username}'"))
            {
                bool success = _authService.RegisterStudentAsync(username, password, name, email, major).GetAwaiter().GetResult();
                if (success)
                {
                    ConsoleHelper.PrintSuccess($"Student registration successful! You can now login as '{username}'.");
                    ConsoleHelper.LogOperation($"New Student '{username}' successfully registered.");
                }
                else
                {
                    ConsoleHelper.PrintError("Registration failed. Please check validation rules.");
                }
            }
        }
        else
        {
            string dept = ConsoleHelper.GetValidatedAndConfirmedInput(
                "Enter Department Name",
                input => !string.IsNullOrWhiteSpace(input),
                "Department cannot be empty.",
                "Department"
            );

            if (ConsoleHelper.ConfirmAction($"SUBMIT faculty registration for '{name}' with Username '{username}'"))
            {
                bool success = _authService.RegisterFacultyAsync(username, password, name, email, dept).GetAwaiter().GetResult();
                if (success)
                {
                    ConsoleHelper.PrintSuccess($"Faculty registration successful! You can now login as '{username}'.");
                    ConsoleHelper.LogOperation($"New Faculty '{username}' successfully registered.");
                }
                else
                {
                    ConsoleHelper.PrintError("Registration failed. Please check validation rules.");
                }
            }
        }

        ConsoleHelper.PressAnyKeyToContinue();
    }
}
