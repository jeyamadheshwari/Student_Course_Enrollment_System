using System.Collections.Generic;
using System.Threading.Tasks;

namespace CourseManagementSystem.Features.Enrollments;

public interface IEnrollable
{
    Task EnrollAsync(int studentId, int courseId);
    Task DropAsync(int studentId, int courseId);
    Task<IEnumerable<Enrollment>> GetStudentActiveEnrollmentsAsync(int studentId);
    Task<IEnumerable<EnrollmentHistory>> GetStudentHistoryAsync(int studentId);
}
