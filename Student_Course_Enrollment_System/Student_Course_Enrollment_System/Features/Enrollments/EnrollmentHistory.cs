using System;

namespace CourseManagementSystem.Features.Enrollments;

public class EnrollmentHistory
{
    public int HistoryId { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public string Action { get; set; } = string.Empty; // "Enrolled" or "Dropped"
    public DateTime Timestamp { get; set; }

    public EnrollmentHistory() { }

    public EnrollmentHistory(int studentId, int courseId, string action)
    {
        StudentId = studentId;
        CourseId = courseId;
        Action = action;
        Timestamp = DateTime.Now;
    }
}
