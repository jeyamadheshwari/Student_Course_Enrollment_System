using System;

namespace CourseManagementSystem.Exceptions;

public class CourseNotFoundException : Exception
{
    public CourseNotFoundException(string message) : base(message) { }
}
