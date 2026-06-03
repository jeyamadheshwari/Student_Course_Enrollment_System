using System;
using System.Text.RegularExpressions;

namespace CourseManagementSystem.Shared;

public static class ValidationHelper
{
    // Username must contain format like user-101, student-101, etc. (prefix-number)
    private static readonly Regex UsernameRegex = new Regex(@"^[a-zA-Z]+-\d+$", RegexOptions.Compiled);
    private static readonly Regex EmailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    public static bool IsValidUsername(string username)
    {
        return !string.IsNullOrWhiteSpace(username) && UsernameRegex.IsMatch(username);
    }

    public static bool IsValidEmail(string email)
    {
        return !string.IsNullOrWhiteSpace(email) && EmailRegex.IsMatch(email);
    }

    public static bool IsValidPassword(string password)
    {
        return !string.IsNullOrWhiteSpace(password) && password.Length >= 6;
    }
}
