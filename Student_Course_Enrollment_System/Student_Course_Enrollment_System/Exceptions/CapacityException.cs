using System;

namespace CourseManagementSystem.Exceptions;

public class CapacityException : EnrollmentException
{
    public CapacityException(string message) : base(message) { }
}
