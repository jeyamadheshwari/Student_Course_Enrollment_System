using System;
using System.Collections.Generic;
using System.Linq;
using CourseManagementSystem.Shared;
using CourseManagementSystem.Exceptions;
using CourseManagementSystem.Features.Enrollments;

namespace CourseManagementSystem.Features.Courses;

public class CourseService
{
    public IEnumerable<Course> GetAll() => DataStore.Courses;

    public Course GetById(int id)
    {
        var course = DataStore.Courses.FirstOrDefault(c => c.CourseId == id);
        if (course == null)
        {
            throw new CourseNotFoundException($"Course with ID '{id}' was not found.");
        }
        return course;
    }

    public Course GetByCode(string code)
    {
        string formattedCode = new CourseCode(code).Code;
        var course = DataStore.Courses.FirstOrDefault(c => c.CourseCodeStr == formattedCode);
        if (course == null)
        {
            throw new CourseNotFoundException($"Course with code '{formattedCode}' was not found.");
        }
        return course;
    }

    public IEnumerable<Course> Search(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return DataStore.Courses;

        return DataStore.Courses.Where(c => 
            c.CourseCodeStr.Contains(query, StringComparison.OrdinalIgnoreCase) || 
            c.CourseName.Contains(query, StringComparison.OrdinalIgnoreCase));
    }

    public void AddCourse(Course course)
    {
        // Check for duplicates
        string formatted = new CourseCode(course.CourseCodeStr).Code;
        if (DataStore.Courses.Any(c => c.CourseCodeStr == formatted))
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

        course.CourseId = DataStore.NextCourseId();
        course.CourseCodeStr = formatted;
        course.AvailableSeats = course.MaxSeats;
        
        DataStore.Courses.Add(course);
        DataStore.Save();
    }

    public void UpdateCourse(Course updatedCourse)
    {
        var existing = GetById(updatedCourse.CourseId);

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

        int enrolledCount = existing.MaxSeats - existing.AvailableSeats;
        existing.MaxSeats = updatedCourse.MaxSeats;
        existing.AvailableSeats = Math.Max(0, existing.MaxSeats - enrolledCount);
        existing.FacultyId = updatedCourse.FacultyId;

        DataStore.Save();
    }

    public void DeleteCourse(int courseId)
    {
        var course = GetById(courseId);

        // Check if there are active enrollments
        bool hasActiveEnrollments = DataStore.Enrollments.Any(e => 
            e.CourseId == courseId && e.Status == EnrollmentStatus.Active);

        if (hasActiveEnrollments)
        {
            throw new DeleteCourseException("Cannot delete course with active enrollments. Drop all students first.");
        }

        // Drop dropped enrollments and histories associated if needed, or keep them. Let's keep data history and just delete the course structure.
        DataStore.Courses.Remove(course);
        DataStore.Save();
    }
}
