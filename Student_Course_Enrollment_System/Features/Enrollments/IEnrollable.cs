using System.Collections.Generic;

namespace CourseManagementSystem.Features.Enrollments;

public interface IEnrollable
{
    void Enroll(int studentId, int courseId);
    void Drop(int studentId, int courseId);
    IEnumerable<Enrollment> GetStudentActiveEnrollments(int studentId);
    IEnumerable<EnrollmentHistory> GetStudentHistory(int studentId);
}
