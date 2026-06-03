using System;

namespace CourseManagementSystem.Exceptions;

public class MaxCourseException : Exception
{
    public MaxCourseException(string message) : base(message) { }
}
