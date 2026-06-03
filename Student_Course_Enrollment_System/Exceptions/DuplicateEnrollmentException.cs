using System;

namespace CourseManagementSystem.Exceptions;

public class DuplicateEnrollmentException : EnrollmentException
{
    public DuplicateEnrollmentException(string message) : base(message) { }
}
