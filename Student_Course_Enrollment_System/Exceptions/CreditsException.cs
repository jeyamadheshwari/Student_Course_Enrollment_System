using System;

namespace CourseManagementSystem.Exceptions;

public class CreditsException : Exception
{
    public CreditsException(string message) : base(message) { }
}
