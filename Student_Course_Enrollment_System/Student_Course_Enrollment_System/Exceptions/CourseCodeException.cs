using System;

namespace CourseManagementSystem.Exceptions;

public class CourseCodeException : Exception
{
    public CourseCodeException(string message) : base(message) { }
}
