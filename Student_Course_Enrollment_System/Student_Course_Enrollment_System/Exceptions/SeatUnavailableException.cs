using System;

namespace CourseManagementSystem.Exceptions;

public class SeatUnavailableException : EnrollmentException
{
    public SeatUnavailableException(string message) : base(message) { }
}
