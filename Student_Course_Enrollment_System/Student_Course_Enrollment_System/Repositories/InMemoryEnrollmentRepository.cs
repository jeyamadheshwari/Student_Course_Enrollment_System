using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CourseManagementSystem.Features.Enrollments;
using CourseManagementSystem.Shared;
using CourseManagementSystem.Exceptions;

namespace CourseManagementSystem.Repositories;

public class InMemoryEnrollmentRepository : IEnrollmentRepository
{
    public Task EnrollAsync(int studentId, int courseId)
    {
        var student = DataStore.Students.FirstOrDefault(s => s.Id == studentId);
        if (student == null)
            throw new EnrollmentException("Student record not found.");

        var course = DataStore.Courses.FirstOrDefault(c => c.CourseId == courseId);
        if (course == null)
            throw new CourseNotFoundException("Course not found.");

        if (course.AvailableSeats <= 0)
            throw new SeatUnavailableException($"Course '{course.CourseCodeStr}' has no seats left.");

        var existing = DataStore.Enrollments.FirstOrDefault(e => 
            e.StudentId == studentId && e.CourseId == courseId);

        if (existing != null)
        {
            if (existing.Status == EnrollmentStatus.Active)
            {
                throw new DuplicateEnrollmentException($"You are already actively enrolled in course '{course.CourseCodeStr}'.");
            }
            else
            {
                existing.Status = EnrollmentStatus.Active;
                existing.EnrollDate = DateTime.Now;
                course.AvailableSeats--;
                DataStore.Histories.Add(new EnrollmentHistory(studentId, courseId, "Re-enrolled"));
                return Task.CompletedTask;
            }
        }

        int currentCredits = GetStudentCredits(studentId);
        if (currentCredits + course.Credits > 15)
        {
            throw new CreditsException($"Cannot enroll. Credits exceed limit.");
        }

        int activeCourseCount = DataStore.Enrollments.Count(e => e.StudentId == studentId && e.Status == EnrollmentStatus.Active);
        if (activeCourseCount >= 4)
        {
            throw new MaxCourseException($"Cannot enroll. Maximum allowed courses (4) reached.");
        }

        var enrollment = new Enrollment
        {
            EnrollmentId = DataStore.NextEnrollmentId(),
            StudentId = studentId,
            CourseId = courseId,
            EnrollDate = DateTime.Now,
            Status = EnrollmentStatus.Active
        };

        DataStore.Enrollments.Add(enrollment);
        course.AvailableSeats--;
        DataStore.Histories.Add(new EnrollmentHistory(studentId, courseId, "Enrolled"));
        return Task.CompletedTask;
    }

    public Task DropAsync(int studentId, int courseId)
    {
        var enrollment = DataStore.Enrollments.FirstOrDefault(e => 
            e.StudentId == studentId && e.CourseId == courseId && e.Status == EnrollmentStatus.Active);

        if (enrollment == null)
            throw new EnrollmentException("No active enrollment found for this course.");

        var course = DataStore.Courses.FirstOrDefault(c => c.CourseId == courseId);
        if (course != null)
        {
            course.AvailableSeats = Math.Min(course.MaxSeats, course.AvailableSeats + 1);
        }

        enrollment.Status = EnrollmentStatus.Dropped;
        DataStore.Histories.Add(new EnrollmentHistory(studentId, courseId, "Dropped"));
        return Task.CompletedTask;
    }

    public Task<IEnumerable<Enrollment>> GetStudentActiveEnrollmentsAsync(int studentId)
    {
        var enrollments = DataStore.Enrollments.Where(e => e.StudentId == studentId && e.Status == EnrollmentStatus.Active);
        return Task.FromResult(enrollments);
    }

    public Task<IEnumerable<EnrollmentHistory>> GetStudentHistoryAsync(int studentId)
    {
        var histories = DataStore.Histories.Where(h => h.StudentId == studentId);
        return Task.FromResult(histories);
    }

    public int GetStudentCredits(int studentId)
    {
        var activeCourseIds = DataStore.Enrollments
            .Where(e => e.StudentId == studentId && e.Status == EnrollmentStatus.Active)
            .Select(e => e.CourseId).ToList();
        return DataStore.Courses
            .Where(c => activeCourseIds.Contains(c.CourseId))
            .Sum(c => c.Credits);
    }

    public Task<int> GetStudentCreditsAsync(int studentId)
    {
        return Task.FromResult(GetStudentCredits(studentId));
    }
}
