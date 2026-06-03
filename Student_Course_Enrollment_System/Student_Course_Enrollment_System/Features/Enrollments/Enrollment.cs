using System;

namespace CourseManagementSystem.Features.Enrollments;

public enum EnrollmentStatus
{
    Active,
    Dropped
}

public class Enrollment
{
    public int EnrollmentId { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public DateTime EnrollDate { get; set; }
    public EnrollmentStatus Status { get; set; }

    public Enrollment() { }

    public Enrollment(int enrollmentId, int studentId, int courseId, DateTime enrollDate, EnrollmentStatus status)
    {
        EnrollmentId = enrollmentId;
        StudentId = studentId;
        CourseId = courseId;
        EnrollDate = enrollDate;
        Status = status;
    }
}
