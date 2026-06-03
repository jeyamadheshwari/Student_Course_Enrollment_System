using System;
using CourseManagementSystem.Shared;

namespace CourseManagementSystem.Features.Courses;

public abstract class BaseCourse
{
    public int CourseId { get; set; }
    public string CourseCodeStr { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public int Credits { get; set; }
    public int MaxSeats { get; set; }
    public int AvailableSeats { get; set; }

    protected BaseCourse() { }

    protected BaseCourse(int id, string code, string name, int credits, int maxSeats)
    {
        CourseId = id;
        CourseCodeStr = new CourseCode(code).Code;
        CourseName = name;
        Credits = credits;
        MaxSeats = maxSeats;
        AvailableSeats = maxSeats;
    }

    public abstract string GetCourseDetails();
}
