using System;
using System.Collections.Generic;
using System.Linq;
using CourseManagementSystem.Shared;
using CourseManagementSystem.Exceptions;
using CourseManagementSystem.Features.Courses;

namespace CourseManagementSystem.Features.Enrollments;

public class EnrollmentService : IEnrollable
{
    private readonly CourseService _courseService;

    public EnrollmentService(CourseService courseService)
    {
        _courseService = courseService;
    }

    public void Enroll(int studentId, int courseId)
    {
        var student = DataStore.Students.FirstOrDefault(s => s.Id == studentId);
        if (student == null)
        {
            throw new EnrollmentException("Student record not found.");
        }

        var course = _courseService.GetById(courseId);

        // Edge Case 1: Seat Availability Validation
        if (course.AvailableSeats <= 0)
        {
            throw new SeatUnavailableException($"Course '{course.CourseCodeStr}' has no seats left. Available: 0/{course.MaxSeats}");
        }

        // Edge Case 2: Duplicate Enrollment Validation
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
                // Re-enrollment workflow: reactivate existing record
                existing.Status = EnrollmentStatus.Active;
                existing.EnrollDate = DateTime.Now;
                course.AvailableSeats--;
                
                // Audit log
                DataStore.Histories.Add(new EnrollmentHistory(studentId, courseId, "Re-enrolled"));
                DataStore.Save();
                return;
            }
        }

        // Edge Case 3: Credit limits (e.g. max 15 credits)
        int currentCredits = GetStudentCredits(studentId);
        if (currentCredits + course.Credits > 15)
        {
            throw new CreditsException($"Cannot enroll. Enrolling in '{course.CourseCodeStr}' ({course.Credits} credits) would exceed your 15 credit limit. Current active credits: {currentCredits}.");
        }

        // Edge Case 4: Max Courses limit (e.g. max 4 active courses)
        int activeCourseCount = GetStudentActiveEnrollments(studentId).Count();
        if (activeCourseCount >= 4)
        {
            throw new MaxCourseException($"Cannot enroll. You are already actively enrolled in the maximum allowed courses (4).");
        }

        // Create new active enrollment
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

        // Audit Log
        DataStore.Histories.Add(new EnrollmentHistory(studentId, courseId, "Enrolled"));
        
        DataStore.Save();
    }

    public void Drop(int studentId, int courseId)
    {
        var enrollment = DataStore.Enrollments.FirstOrDefault(e => 
            e.StudentId == studentId && e.CourseId == courseId && e.Status == EnrollmentStatus.Active);

        if (enrollment == null)
        {
            throw new EnrollmentException("No active enrollment found for this course.");
        }

        var course = _courseService.GetById(courseId);
        course.AvailableSeats = Math.Min(course.MaxSeats, course.AvailableSeats + 1);

        enrollment.Status = EnrollmentStatus.Dropped;

        // Audit Log
        DataStore.Histories.Add(new EnrollmentHistory(studentId, courseId, "Dropped"));
        
        DataStore.Save();
    }

    public IEnumerable<Enrollment> GetStudentActiveEnrollments(int studentId)
    {
        return DataStore.Enrollments.Where(e => e.StudentId == studentId && e.Status == EnrollmentStatus.Active);
    }

    public IEnumerable<EnrollmentHistory> GetStudentHistory(int studentId)
    {
        return DataStore.Histories.Where(h => h.StudentId == studentId);
    }

    public int GetStudentCredits(int studentId)
    {
        var activeCourseIds = GetStudentActiveEnrollments(studentId).Select(e => e.CourseId).ToList();
        return DataStore.Courses
            .Where(c => activeCourseIds.Contains(c.CourseId))
            .Sum(c => c.Credits);
    }
}
