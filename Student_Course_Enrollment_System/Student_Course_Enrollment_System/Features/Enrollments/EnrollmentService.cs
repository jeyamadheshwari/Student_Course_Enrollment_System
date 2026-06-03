using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CourseManagementSystem.Shared;
using CourseManagementSystem.Exceptions;
using CourseManagementSystem.Features.Courses;

namespace CourseManagementSystem.Features.Enrollments;

public class StudentEnrolledEventArgs : EventArgs
{
    public int StudentId { get; }
    public int CourseId { get; }
    public StudentEnrolledEventArgs(int studentId, int courseId)
    {
        StudentId = studentId;
        CourseId = courseId;
    }
}

public class StudentDroppedEventArgs : EventArgs
{
    public int StudentId { get; }
    public int CourseId { get; }
    public StudentDroppedEventArgs(int studentId, int courseId)
    {
        StudentId = studentId;
        CourseId = courseId;
    }
}

/// <summary>
/// Service coordinating student enrollment activities using asynchronous generic repositories and async events.
/// </summary>
public class EnrollmentService : IEnrollable
{
    private readonly CourseService _courseService;

    public EnrollmentService(CourseService courseService)
    {
        _courseService = courseService;
    }

    public async Task EnrollAsync(int studentId, int courseId)
    {
        // Execute Enrollment via the Repository (SQL stored procedure or InMemory fallback)
        await DataStore.EnrollmentRepository.EnrollAsync(studentId, courseId);

        // Raise Generic Asynchronous Event
        await AsyncEventBroker.Publisher<StudentEnrolledEventArgs>.RaiseAsync(this, new StudentEnrolledEventArgs(studentId, courseId));
    }

    public async Task DropAsync(int studentId, int courseId)
    {
        // Execute Drop via the Repository (SQL script or InMemory fallback)
        await DataStore.EnrollmentRepository.DropAsync(studentId, courseId);

        // Raise Generic Asynchronous Event
        await AsyncEventBroker.Publisher<StudentDroppedEventArgs>.RaiseAsync(this, new StudentDroppedEventArgs(studentId, courseId));
    }

    public async Task<IEnumerable<Enrollment>> GetStudentActiveEnrollmentsAsync(int studentId)
    {
        return await DataStore.EnrollmentRepository.GetStudentActiveEnrollmentsAsync(studentId);
    }

    public async Task<IEnumerable<EnrollmentHistory>> GetStudentHistoryAsync(int studentId)
    {
        return await DataStore.EnrollmentRepository.GetStudentHistoryAsync(studentId);
    }

    public async Task<int> GetStudentCreditsAsync(int studentId)
    {
        return await DataStore.EnrollmentRepository.GetStudentCreditsAsync(studentId);
    }

    // Synchronous compatibility layers wrapping async implementations
    public void Enroll(int studentId, int courseId) => EnrollAsync(studentId, courseId).GetAwaiter().GetResult();
    public void Drop(int studentId, int courseId) => DropAsync(studentId, courseId).GetAwaiter().GetResult();
    public IEnumerable<Enrollment> GetStudentActiveEnrollments(int studentId) => GetStudentActiveEnrollmentsAsync(studentId).GetAwaiter().GetResult();
    public IEnumerable<EnrollmentHistory> GetStudentHistory(int studentId) => GetStudentHistoryAsync(studentId).GetAwaiter().GetResult();
    public int GetStudentCredits(int studentId) => GetStudentCreditsAsync(studentId).GetAwaiter().GetResult();
}
