using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using CourseManagementSystem.Shared;
using CourseManagementSystem.Exceptions;
using CourseManagementSystem.Features.Enrollments;

namespace CourseManagementSystem.Features.Courses;

public class CourseAddedEventArgs : EventArgs
{
    public Course Course { get; }
    public CourseAddedEventArgs(Course course) => Course = course;
}

public class CourseDeletedEventArgs : EventArgs
{
    public int CourseId { get; }
    public CourseDeletedEventArgs(int courseId) => CourseId = courseId;
}

/// <summary>
/// Service coordinating course operations utilizing asynchronous generic repositories and async events.
/// </summary>
public class CourseService
{
    public async Task<IEnumerable<Course>> GetAllAsync() => 
        await DataStore.CourseRepository.GetAllAsync();

    public async Task<Course> GetByIdAsync(int id)
    {
        var course = await DataStore.CourseRepository.GetByIdAsync(id);
        if (course == null)
        {
            throw new CourseNotFoundException($"Course with ID '{id}' was not found.");
        }
        return course;
    }

    public async Task<Course> GetByCodeAsync(string code)
    {
        string formattedCode = new CourseCode(code).Code;
        var course = await DataStore.CourseRepository.GetByCodeAsync(formattedCode);
        if (course == null)
        {
            throw new CourseNotFoundException($"Course with code '{formattedCode}' was not found.");
        }
        return course;
    }

    public async Task<IEnumerable<Course>> SearchAsync(string query)
    {
        return await DataStore.CourseRepository.SearchAsync(query);
    }

    public async Task AddCourseAsync(Course course)
    {
        string formatted = new CourseCode(course.CourseCodeStr).Code;
        var existing = await DataStore.CourseRepository.GetByCodeAsync(formatted);
        if (existing != null)
        {
            throw new CourseCodeException($"A course with code '{formatted}' already exists.");
        }

        if (course.Credits < 1 || course.Credits > 5)
        {
            throw new CreditsException("Course credits must be between 1 and 5.");
        }

        if (course.MaxSeats < 1 || course.MaxSeats > 100)
        {
            throw new CapacityException("Course seat capacity must be between 1 and 100.");
        }

        course.CourseCodeStr = formatted;
        await DataStore.CourseRepository.AddAsync(course);

        // Raise Generic Asynchronous Event
        await AsyncEventBroker.Publisher<CourseAddedEventArgs>.RaiseAsync(this, new CourseAddedEventArgs(course));
    }

    public async Task UpdateCourseAsync(Course updatedCourse)
    {
        var existing = await GetByIdAsync(updatedCourse.CourseId);

        if (updatedCourse.Credits < 1 || updatedCourse.Credits > 5)
        {
            throw new CreditsException("Course credits must be between 1 and 5.");
        }

        if (updatedCourse.MaxSeats < 1 || updatedCourse.MaxSeats > 100)
        {
            throw new CapacityException("Course seat capacity must be between 1 and 100.");
        }

        existing.CourseName = updatedCourse.CourseName;
        existing.Credits = updatedCourse.Credits;
        existing.MaxSeats = updatedCourse.MaxSeats;
        existing.FacultyId = updatedCourse.FacultyId;

        await DataStore.CourseRepository.UpdateAsync(existing);
    }

    public async Task DeleteCourseAsync(int courseId)
    {
        // Check if there are active enrollments
        var activeEnrollments = await DataStore.EnrollmentRepository.GetStudentActiveEnrollmentsAsync(0); // If 0 is sent, normally would return all. But we can query course roster check
        // Let's check enrollments list directly to see if any are active for this course
        bool hasActiveEnrollments;
        if (DataStore.UseSql)
        {
            // For SQL, check directly via SQL Count helper or query
            using var conn = Storage.SqlDatabaseService.GetConnection();
            using var cmd = new SqlCommand("SELECT COUNT(*) FROM Enrollments WHERE CourseId = @CourseId AND Status = 'Active'", conn);
            cmd.Parameters.AddWithValue("@CourseId", courseId);
            await conn.OpenAsync();
            hasActiveEnrollments = (int)await cmd.ExecuteScalarAsync()! > 0;
        }
        else
        {
            hasActiveEnrollments = DataStore.Enrollments.Any(e => e.CourseId == courseId && e.Status == EnrollmentStatus.Active);
        }

        if (hasActiveEnrollments)
        {
            throw new DeleteCourseException("Cannot delete course with active enrollments. Drop all students first.");
        }

        await DataStore.CourseRepository.DeleteAsync(courseId);

        // Raise Generic Asynchronous Event
        await AsyncEventBroker.Publisher<CourseDeletedEventArgs>.RaiseAsync(this, new CourseDeletedEventArgs(courseId));
    }

    // Synchronous compatibility layers wrapping async implementations
    public IEnumerable<Course> GetAll() => GetAllAsync().GetAwaiter().GetResult();
    public Course GetById(int id) => GetByIdAsync(id).GetAwaiter().GetResult();
    public Course GetByCode(string code) => GetByCodeAsync(code).GetAwaiter().GetResult();
    public IEnumerable<Course> Search(string query) => SearchAsync(query).GetAwaiter().GetResult();
    public void AddCourse(Course course) => AddCourseAsync(course).GetAwaiter().GetResult();
    public void UpdateCourse(Course course) => UpdateCourseAsync(course).GetAwaiter().GetResult();
    public void DeleteCourse(int courseId) => DeleteCourseAsync(courseId).GetAwaiter().GetResult();
}
