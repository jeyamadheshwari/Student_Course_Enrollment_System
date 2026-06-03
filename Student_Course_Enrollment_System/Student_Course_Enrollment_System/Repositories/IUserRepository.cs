using System.Threading.Tasks;
using CourseManagementSystem.Features.Authentication;

namespace CourseManagementSystem.Repositories;

public interface IUserRepository
{
    Task<BaseUser?> LoginAsync(string username, string passwordHash);
    Task<bool> UsernameExistsAsync(string username);
    Task<bool> RegisterStudentAsync(StudentUser student);
    Task<bool> RegisterFacultyAsync(FacultyUser faculty);
    Task<BaseUser?> GetUserByIdAsync(int id, Role role);
}
