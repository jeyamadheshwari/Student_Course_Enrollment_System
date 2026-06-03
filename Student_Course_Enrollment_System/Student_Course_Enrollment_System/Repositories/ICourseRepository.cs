using System.Collections.Generic;
using System.Threading.Tasks;
using CourseManagementSystem.Features.Courses;

namespace CourseManagementSystem.Repositories;

public interface ICourseRepository
{
    Task<IEnumerable<Course>> GetAllAsync();
    Task<Course?> GetByIdAsync(int id);
    Task<Course?> GetByCodeAsync(string code);
    Task<IEnumerable<Course>> SearchAsync(string query);
    Task AddAsync(Course course);
    Task UpdateAsync(Course course);
    Task DeleteAsync(int courseId);
}
