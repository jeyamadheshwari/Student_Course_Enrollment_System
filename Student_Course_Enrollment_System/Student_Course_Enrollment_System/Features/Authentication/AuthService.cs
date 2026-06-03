using System;
using System.Threading.Tasks;
using CourseManagementSystem.Shared;

namespace CourseManagementSystem.Features.Authentication;

/// <summary>
/// Service encapsulating user authentication and registrations via the asynchronous User repository pattern.
/// </summary>
public class AuthService
{
    public async Task<BaseUser?> LoginAsync(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return null;

        return await DataStore.UserRepository.LoginAsync(username, DataStore.HashPassword(password));
    }

    public async Task<bool> RegisterStudentAsync(string username, string password, string name, string email, string major)
    {
        if (!ValidationHelper.IsValidUsername(username) || 
            !ValidationHelper.IsValidEmail(email) || 
            !ValidationHelper.IsValidPassword(password))
        {
            return false;
        }

        if (await DataStore.UserRepository.UsernameExistsAsync(username))
        {
            return false;
        }

        var student = new StudentUser
        {
            Name = name,
            Email = email,
            Major = major
        };
        student.Credentials = new UserCredentials(username, DataStore.HashPassword(password));

        return await DataStore.UserRepository.RegisterStudentAsync(student);
    }

    public async Task<bool> RegisterFacultyAsync(string username, string password, string name, string email, string department)
    {
        if (!ValidationHelper.IsValidUsername(username) || 
            !ValidationHelper.IsValidEmail(email) || 
            !ValidationHelper.IsValidPassword(password))
        {
            return false;
        }

        if (await DataStore.UserRepository.UsernameExistsAsync(username))
        {
            return false;
        }

        var faculty = new FacultyUser
        {
            Name = name,
            Email = email,
            Department = department
        };
        faculty.Credentials = new UserCredentials(username, DataStore.HashPassword(password));

        return await DataStore.UserRepository.RegisterFacultyAsync(faculty);
    }
}
