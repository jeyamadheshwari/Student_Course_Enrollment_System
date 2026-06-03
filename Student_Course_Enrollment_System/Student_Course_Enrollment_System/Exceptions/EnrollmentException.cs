using System;

namespace CourseManagementSystem.Exceptions;

public class EnrollmentException : Exception
{
    public EnrollmentException(string message) : base(message) { }
    public EnrollmentException(string message, Exception innerException) : base(message, innerException) { }
}
