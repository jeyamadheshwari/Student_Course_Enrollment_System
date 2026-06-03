using System;
using CourseManagementSystem.Shared;

namespace CourseManagementSystem.Features.Authentication;

public class AuthService
{
    public BaseUser? Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return null;

        return DataStore.FindUser(username, password);
    }

    public bool RegisterStudent(string username, string password, string name, string email, string major)
    {
        if (!ValidationHelper.IsValidUsername(username) || 
            !ValidationHelper.IsValidEmail(email) || 
            !ValidationHelper.IsValidPassword(password))
        {
            return false;
        }

        if (DataStore.UsernameExists(username))
        {
            return false;
        }

        var student = new StudentUser
        {
            Id = DataStore.NextUserId(),
            Name = name,
            Email = email,
            Major = major
        };
        student.Credentials = new UserCredentials(username, DataStore.HashPassword(password));

        DataStore.Students.Add(student);
        DataStore.Save();
        return true;
    }

    public bool RegisterFaculty(string username, string password, string name, string email, string department)
    {
        if (!ValidationHelper.IsValidUsername(username) || 
            !ValidationHelper.IsValidEmail(email) || 
            !ValidationHelper.IsValidPassword(password))
        {
            return false;
        }

        if (DataStore.UsernameExists(username))
        {
            return false;
        }

        var faculty = new FacultyUser
        {
            Id = DataStore.NextUserId(),
            Name = name,
            Email = email,
            Department = department
        };
        faculty.Credentials = new UserCredentials(username, DataStore.HashPassword(password));

        DataStore.Faculty.Add(faculty);
        DataStore.Save();
        return true;
    }
}
