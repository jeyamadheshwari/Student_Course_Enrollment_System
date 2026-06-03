using System;

namespace CourseManagementSystem.Exceptions;

public class DurationException : Exception
{
    public DurationException(string message) : base(message) { }
}
