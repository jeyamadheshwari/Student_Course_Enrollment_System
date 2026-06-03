using System;

namespace CourseManagementSystem.Features.Courses;

public sealed record CourseRecord(int CourseId, string CourseCode, string CourseName, int Credits, int AvailableSeats);

public class Course : BaseCourse
{
    public int FacultyId { get; set; }

    public Course() : base() { }

    public Course(int id, string code, string name, int credits, int maxSeats, int facultyId)
        : base(id, code, name, credits, maxSeats)
    {
        FacultyId = facultyId;
    }

    public override string GetCourseDetails() => 
        $"[{CourseCodeStr}] {CourseName} ({Credits} Credits) - Seats Available: {AvailableSeats}/{MaxSeats}";

    public CourseRecord ToRecord() => new CourseRecord(CourseId, CourseCodeStr, CourseName, Credits, AvailableSeats);
}
