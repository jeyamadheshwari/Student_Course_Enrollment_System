using System;
using CourseManagementSystem.Shared;
using CourseManagementSystem.Features.Authentication;
using CourseManagementSystem.Features.Courses;
using CourseManagementSystem.Features.Enrollments;

namespace CourseManagementSystem;

class Program
{
    static void Main(string[] args)
    {
        // Initialize high-fidelity console window size, positioning and encoding settings
        ConsoleHelper.InitializeConsole();
        ConsoleHelper.LogOperation("Course Management System (CMS) initialized successfsully.");

        // Load data from JSON persistent storage
        DataStore.Load();
        ConsoleHelper.LogOperation("Persistent database files loaded successfully.");

        // Instantiate services
        var courseService = new CourseService();
        var enrollmentService = new EnrollmentService(courseService);
        var authService = new AuthService();

        // Instantiate main Gateway UI screen
        var loginScreen = new LoginScreen(authService, courseService, enrollmentService);

        // Run the application main menu loop
        loginScreen.ShowGateway();
    }
}
