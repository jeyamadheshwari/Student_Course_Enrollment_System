using System;

namespace CourseManagementSystem.Features.Authentication;

public enum Role
{
    Admin,
    Faculty,
    Student
}

public struct UserCredentials
{
    public string Username { get; set; }
    public string PasswordHash { get; set; }

    public UserCredentials(string username, string passwordHash)
    {
        Username = username;
        PasswordHash = passwordHash;
    }
}

public abstract class BaseUser
{
    public int Id { get; set; }
    public UserCredentials Credentials { get; set; }
    public Role UserRole { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }

    // Parameterless Default Constructor for serialization/initialization
    protected BaseUser()
    {
        Name = string.Empty;
        Email = string.Empty;
    }

    protected BaseUser(int id, string username, string passwordHash, Role role, string name, string email)
    {
        Id = id;
        Credentials = new UserCredentials(username, passwordHash);
        UserRole = role;
        Name = name;
        Email = email;
    }

    // Abstraction & Polymorphism
    public abstract string GetDashboardWelcomeMessage();
}

public sealed class AdminUser : BaseUser
{
    public AdminUser() : base() { UserRole = Role.Admin; }
    
    public override sealed string GetDashboardWelcomeMessage() => $"✔ Welcome Admin {Name}";
}

public sealed class FacultyUser : BaseUser
{
    public string Department { get; set; } = string.Empty;

    public FacultyUser() : base() { UserRole = Role.Faculty; }

    public override sealed string GetDashboardWelcomeMessage() => $"✔ Welcome faculty {Name}";
}

public sealed class StudentUser : BaseUser
{
    public string Major { get; set; } = string.Empty;

    public StudentUser() : base() { UserRole = Role.Student; }

    public override sealed string GetDashboardWelcomeMessage() => $"✔ Welcome student {Name}";
}
