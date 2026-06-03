using System.Collections.Generic;
using System.Threading.Tasks;
using CourseManagementSystem.Features.Enrollments;

namespace CourseManagementSystem.Repositories;

public interface IEnrollmentRepository
{
    Task EnrollAsync(int studentId, int courseId);
    Task DropAsync(int studentId, int courseId);
    Task<IEnumerable<Enrollment>> GetStudentActiveEnrollmentsAsync(int studentId);
    Task<IEnumerable<EnrollmentHistory>> GetStudentHistoryAsync(int studentId);
    Task<int> GetStudentCreditsAsync(int studentId);
}
