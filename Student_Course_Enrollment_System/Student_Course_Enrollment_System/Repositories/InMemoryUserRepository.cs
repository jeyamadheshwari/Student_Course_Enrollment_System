using System.Linq;
using System.Threading.Tasks;
using CourseManagementSystem.Features.Authentication;
using CourseManagementSystem.Shared;

namespace CourseManagementSystem.Repositories;

public class InMemoryUserRepository : IUserRepository
{
    public Task<BaseUser?> LoginAsync(string username, string passwordHash)
    {
        BaseUser? found = DataStore.Admins.FirstOrDefault(u => u.Credentials.Username == username && u.Credentials.PasswordHash == passwordHash);
        found ??= DataStore.Faculty.FirstOrDefault(u => u.Credentials.Username == username && u.Credentials.PasswordHash == passwordHash);
        found ??= DataStore.Students.FirstOrDefault(u => u.Credentials.Username == username && u.Credentials.PasswordHash == passwordHash);
        return Task.FromResult(found);
    }

    public Task<bool> UsernameExistsAsync(string username)
    {
        bool exists = DataStore.Admins.Any(u => u.Credentials.Username == username) ||
                      DataStore.Faculty.Any(u => u.Credentials.Username == username) ||
                      DataStore.Students.Any(u => u.Credentials.Username == username);
        return Task.FromResult(exists);
    }

    public Task<bool> RegisterStudentAsync(StudentUser student)
    {
        student.Id = DataStore.NextUserId();
        DataStore.Students.Add(student);
        return Task.FromResult(true);
    }

    public Task<bool> RegisterFacultyAsync(FacultyUser faculty)
    {
        faculty.Id = DataStore.NextUserId();
        DataStore.Faculty.Add(faculty);
        return Task.FromResult(true);
    }

    public Task<BaseUser?> GetUserByIdAsync(int id, Role role)
    {
        BaseUser? user = null;
        if (role == Role.Admin)
            user = DataStore.Admins.FirstOrDefault(u => u.Id == id);
        else if (role == Role.Faculty)
            user = DataStore.Faculty.FirstOrDefault(u => u.Id == id);
        else if (role == Role.Student)
            user = DataStore.Students.FirstOrDefault(u => u.Id == id);
        
        return Task.FromResult(user);
    }
}
