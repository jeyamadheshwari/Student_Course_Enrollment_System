using System;

namespace CourseManagementSystem.Exceptions;

public class DeleteCourseException : Exception
{
    public DeleteCourseException(string message) : base(message) { }
}
