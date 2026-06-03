using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using CourseManagementSystem.Features.Authentication;
using CourseManagementSystem.Features.Courses;
using CourseManagementSystem.Features.Enrollments;
using CourseManagementSystem.Storage;

using CourseManagementSystem.Repositories;

namespace CourseManagementSystem.Shared;

public static class DataStore
{
    private const string UsersFile = "users.json";
    private const string CoursesFile = "courses.json";
    private const string EnrollmentsFile = "enrollments.json";
    private const string HistoriesFile = "histories.json";

    public static ICourseRepository CourseRepository { get; set; } = new InMemoryCourseRepository();
    public static IEnrollmentRepository EnrollmentRepository { get; set; } = new InMemoryEnrollmentRepository();
    public static IUserRepository UserRepository { get; set; } = new InMemoryUserRepository();
    public static bool UseSql { get; private set; } = false;

    public static List<AdminUser> Admins { get; set; } = new();
    public static List<FacultyUser> Faculty { get; set; } = new();
    public static List<StudentUser> Students { get; set; } = new();
    public static List<Course> Courses { get; set; } = new();
    public static List<Enrollment> Enrollments { get; set; } = new();
    public static List<EnrollmentHistory> Histories { get; set; } = new();

    private static int _userCounter = 0;
    private static int _courseCounter = 0;
    private static int _enrollmentCounter = 0;

    public static int NextUserId() => ++_userCounter;
    public static int NextCourseId() => ++_courseCounter;
    public static int NextEnrollmentId() => ++_enrollmentCounter;

    private sealed record UserPersistenceEntry(
        int Id, string Username, string PasswordHash, string Role,
        string Name, string Email, string ExtraField);

    public static string HashPassword(string rawPassword)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawPassword));
        return Convert.ToBase64String(bytes);
    }

    public static void Load()
    {
        if (SqlDatabaseService.TestConnection())
        {
            UseSql = true;
            CourseRepository = new SqlCourseRepository();
            EnrollmentRepository = new SqlEnrollmentRepository();
            UserRepository = new SqlUserRepository();
            ConsoleHelper.LogOperation("⚡ Connected to SQL Server database on LAKSHAYA server successfully!");
        }
        else
        {
            UseSql = false;
            CourseRepository = new InMemoryCourseRepository();
            EnrollmentRepository = new InMemoryEnrollmentRepository();
            UserRepository = new InMemoryUserRepository();
            
            // Seed default database records if empty
            if (Admins.Count == 0 && Faculty.Count == 0 && Students.Count == 0)
            {
                Seed();
            }
        }
    }

    public static void Save()
    {
        // No persistent JSON file writing. State resides in memory.
    }

    private static void Seed()
    {
        // Admin
        var admin = new AdminUser { Id = NextUserId(), Name = "Administrator", Email = "admin@cms.edu" };
        admin.Credentials = new UserCredentials("admin-101", HashPassword("Admin@123"));
        Admins.Add(admin);

        // Faculty
        var fac = new FacultyUser { Id = NextUserId(), Name = "Dr. Alan Turing", Email = "turing@cms.edu", Department = "Computer Science" };
        fac.Credentials = new UserCredentials("faculty-101", HashPassword("Faculty@123"));
        Faculty.Add(fac);

        // Students
        var s1 = new StudentUser { Id = NextUserId(), Name = "Alice Johnson", Email = "alice@cms.edu", Major = "CS" };
        s1.Credentials = new UserCredentials("student-101", HashPassword("Student@123"));
        var s2 = new StudentUser { Id = NextUserId(), Name = "Bob Smith", Email = "bob@cms.edu", Major = "IT" };
        s2.Credentials = new UserCredentials("student-102", HashPassword("Student@123"));
        Students.Add(s1);
        Students.Add(s2);

        // Courses (Code, Name, Credits, MaxSeats, FacultyId)
        Courses.Add(new Course(NextCourseId(), "CS-101", "Introduction to Programming", 3, 30, fac.Id));
        Courses.Add(new Course(NextCourseId(), "CS-201", "Data Structures", 4, 25, fac.Id));
        Courses.Add(new Course(NextCourseId(), "CS-301", "Algorithms Analysis", 4, 20, fac.Id));
        Courses.Add(new Course(NextCourseId(), "MATH-101", "Calculus I", 3, 40, fac.Id));

        Save();
    }

    public static BaseUser? FindUser(string username, string rawPassword)
    {
        string hash = HashPassword(rawPassword);
        BaseUser? found = Admins.FirstOrDefault(u => u.Credentials.Username == username && u.Credentials.PasswordHash == hash);
        found ??= Faculty.FirstOrDefault(u => u.Credentials.Username == username && u.Credentials.PasswordHash == hash);
        found ??= Students.FirstOrDefault(u => u.Credentials.Username == username && u.Credentials.PasswordHash == hash);
        return found;
    }

    public static bool UsernameExists(string username) =>
        Admins.Any(u => u.Credentials.Username == username) ||
        Faculty.Any(u => u.Credentials.Username == username) ||
        Students.Any(u => u.Credentials.Username == username);
}
