using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CourseManagementSystem.Features.Courses;
using CourseManagementSystem.Shared;

namespace CourseManagementSystem.Repositories;

public class InMemoryCourseRepository : ICourseRepository
{
    public Task<IEnumerable<Course>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<Course>>(DataStore.Courses);
    }

    public Task<Course?> GetByIdAsync(int id)
    {
        var course = DataStore.Courses.FirstOrDefault(c => c.CourseId == id);
        return Task.FromResult(course);
    }

    public Task<Course?> GetByCodeAsync(string code)
    {
        string formattedCode = new CourseCode(code).Code;
        var course = DataStore.Courses.FirstOrDefault(c => c.CourseCodeStr == formattedCode);
        return Task.FromResult(course);
    }

    public Task<IEnumerable<Course>> SearchAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return Task.FromResult<IEnumerable<Course>>(DataStore.Courses);

        var list = DataStore.Courses.Where(c => 
            c.CourseCodeStr.Contains(query, StringComparison.OrdinalIgnoreCase) || 
            c.CourseName.Contains(query, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(list);
    }

    public Task AddAsync(Course course)
    {
        course.CourseId = DataStore.NextCourseId();
        course.CourseCodeStr = new CourseCode(course.CourseCodeStr).Code;
        course.AvailableSeats = course.MaxSeats;
        
        DataStore.Courses.Add(course);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Course updatedCourse)
    {
        var existing = DataStore.Courses.FirstOrDefault(c => c.CourseId == updatedCourse.CourseId);
        if (existing != null)
        {
            existing.CourseName = updatedCourse.CourseName;
            existing.Credits = updatedCourse.Credits;
            int enrolledCount = existing.MaxSeats - existing.AvailableSeats;
            existing.MaxSeats = updatedCourse.MaxSeats;
            existing.AvailableSeats = Math.Max(0, existing.MaxSeats - enrolledCount);
            existing.FacultyId = updatedCourse.FacultyId;
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int courseId)
    {
        var course = DataStore.Courses.FirstOrDefault(c => c.CourseId == courseId);
        if (course != null)
        {
            DataStore.Courses.Remove(course);
        }
        return Task.CompletedTask;
    }
}
