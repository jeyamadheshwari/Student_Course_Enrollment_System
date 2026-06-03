using System;
using System.Text.RegularExpressions;
using CourseManagementSystem.Exceptions;

namespace CourseManagementSystem.Shared;

public struct CourseCode
{
    private readonly string _code;

    public string Code => _code ?? string.Empty;

    public CourseCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new CourseCodeException("Course code cannot be empty.");
        }

        // Validate format: e.g. CS-101, MATH-202 (capital letters followed by dash and digits)
        string cleaned = code.Trim().ToUpper();
        if (!Regex.IsMatch(cleaned, @"^[A-Z]+-\d+$"))
        {
            throw new CourseCodeException($"Invalid Course Code format '{code}'. Must be like 'CS-101' or 'MATH-202'.");
        }

        _code = cleaned;
    }

    public override string ToString() => Code;

    public static implicit operator string(CourseCode courseCode) => courseCode.Code;
    public static explicit operator CourseCode(string code) => new CourseCode(code);

    public override bool Equals(object? obj) => obj is CourseCode other && Code == other.Code;
    public override int GetHashCode() => Code.GetHashCode();

    public static bool operator ==(CourseCode left, CourseCode right) => left.Equals(right);
    public static bool operator !=(CourseCode left, CourseCode right) => !left.Equals(right);
}
