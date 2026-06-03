using System;
using System.Collections.Generic;
using System.Linq;
using CourseManagementSystem.Features.Authentication;
using CourseManagementSystem.Features.Courses;
using CourseManagementSystem.Features.Enrollments;
using CourseManagementSystem.Exceptions;

namespace CourseManagementSystem.Shared;

public static class SystemTestSuite
{
    public static void RunTests()
    {
        ConsoleHelper.PrintHeader("SYSTEM AUTOMATED TEST SUITE & EDGE CASES VERIFICATION");
        Console.WriteLine("Executing comprehensive system edge-case validations...");
        Console.WriteLine("--------------------------------------------------------------------\n");

        var logLines = new System.Text.StringBuilder();
        logLines.AppendLine("====================================================================");
        logLines.AppendLine($"TEST SUITE RUNTIME AUDIT RECORD: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        logLines.AppendLine("====================================================================");

        int passed = 0;
        int failed = 0;

        // Run all programmatic test cases
        RunTest("1. Validate Username Regex Formats", TestUsernameValidation, ref passed, ref failed, logLines);
        RunTest("2. Course Code Struct Pattern Enforcement", TestCourseCodeValidation, ref passed, ref failed, logLines);
        RunTest("3. Prevent Duplicate Course Enrollments", TestDuplicateEnrollment, ref passed, ref failed, logLines);
        RunTest("4. Enforce Seat Capacity Availability Bounds", TestSeatCapacityBounds, ref passed, ref failed, logLines);
        RunTest("5. Enforce 15-Credit Enrollment Overload Restriction", TestCreditOverloadBounds, ref passed, ref failed, logLines);
        RunTest("6. Enforce 4-Course Max Limit Constraint", TestMaxCourseLimitBounds, ref passed, ref failed, logLines);
        RunTest("7. Prevent Course Deletion with Active Students", TestDeleteCourseWithActiveStudents, ref passed, ref failed, logLines);

        string divPad = ConsoleHelper.GetCenterPadding(68);
        Console.Write(divPad); Console.WriteLine("--------------------------------------------------------------------");
        Console.Write(divPad); Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"TEST RESULTS SUMMARY: {passed} PASSED, {failed} FAILED.");
        Console.ResetColor();
        Console.Write(divPad); Console.WriteLine("--------------------------------------------------------------------");

        logLines.AppendLine("--------------------------------------------------------------------");
        logLines.AppendLine($"SUMMARY: {passed} PASSED, {failed} FAILED.");
        logLines.AppendLine("====================================================================\n");

        try
        {
            string reportsDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "reports");
            System.IO.Directory.CreateDirectory(reportsDir);
            string logPath = System.IO.Path.Combine(reportsDir, "test_results_log.txt");
            System.IO.File.AppendAllText(logPath, logLines.ToString());
            ConsoleHelper.PrintSuccess($"Test suite audit record appended and maintained at: {logPath}");
        }
        catch (Exception ex)
        {
            ConsoleHelper.PrintError($"Failed to write test logs: {ex.Message}");
        }

        ConsoleHelper.PressAnyKeyToContinue();
    }

    private static void RunTest(string testName, Action testAction, ref int passed, ref int failed, System.Text.StringBuilder logLines)
    {
        string pad = ConsoleHelper.GetCenterPadding(70);
        Console.Write($"{pad}{testName.PadRight(55)}: ");
        try
        {
            testAction();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✔ PASSED");
            Console.ResetColor();
            passed++;
            logLines.AppendLine($"{testName.PadRight(55)}: ✔ PASSED");
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"✘ FAILED ({ex.Message})");
            Console.ResetColor();
            failed++;
            logLines.AppendLine($"{testName.PadRight(55)}: ✘ FAILED ({ex.Message})");
        }
    }

    private static void TestUsernameValidation()
    {
        // Happy paths
        if (!ValidationHelper.IsValidUsername("user-101")) throw new Exception("Failed to accept 'user-101'");
        if (!ValidationHelper.IsValidUsername("student-202")) throw new Exception("Failed to accept 'student-202'");
        if (!ValidationHelper.IsValidUsername("faculty-999")) throw new Exception("Failed to accept 'faculty-999'");

        // Unhappy paths / Edge cases
        if (ValidationHelper.IsValidUsername("user101")) throw new Exception("Incorrectly accepted 'user101' (missing dash)");
        if (ValidationHelper.IsValidUsername("student-abc")) throw new Exception("Incorrectly accepted 'student-abc' (letters instead of digits)");
        if (ValidationHelper.IsValidUsername("101-user")) throw new Exception("Incorrectly accepted '101-user' (digits first)");
    }

    private static void TestCourseCodeValidation()
    {
        // Happy path
        var code = new CourseCode("CS-101");
        if (code.Code != "CS-101") throw new Exception("CourseCode struct conversion failed.");

        // Unhappy paths / Edge cases
        try
        {
            new CourseCode("invalidcode");
            throw new Exception("Incorrectly accepted 'invalidcode' course code without error.");
        }
        catch (CourseCodeException)
        {
            // Expected exception
        }
    }

    private static void TestDuplicateEnrollment()
    {
        // Setup temporary test entities
        var courseService = new CourseService();
        var enrollService = new EnrollmentService(courseService);

        // Ensure temp student and course exist
        var testStudent = new StudentUser { Id = 9991, Name = "Test Student A", Email = "testa@cms.edu", Major = "CS" };
        testStudent.Credentials = new UserCredentials("teststudent-9991", "PasswordHash");
        if (!DataStore.Students.Any(s => s.Id == testStudent.Id)) DataStore.Students.Add(testStudent);

        var testCourse = new Course(9991, "TEST-991", "Test Course Duplicate", 3, 10, 101);
        if (!DataStore.Courses.Any(c => c.CourseId == testCourse.CourseId)) DataStore.Courses.Add(testCourse);

        // Clear pre-existing enrollments for this test student
        DataStore.Enrollments.RemoveAll(e => e.StudentId == testStudent.Id);

        // Enroll first time
        enrollService.Enroll(testStudent.Id, testCourse.CourseId);

        // Try to enroll second time -> Should throw DuplicateEnrollmentException
        try
        {
            enrollService.Enroll(testStudent.Id, testCourse.CourseId);
            throw new Exception("Incorrectly allowed duplicate enrollment.");
        }
        catch (DuplicateEnrollmentException)
        {
            // Expected exception
        }
        finally
        {
            // Cleanup
            DataStore.Enrollments.RemoveAll(e => e.StudentId == testStudent.Id);
            DataStore.Courses.RemoveAll(c => c.CourseId == testCourse.CourseId);
            DataStore.Students.RemoveAll(s => s.Id == testStudent.Id);
        }
    }

    private static void TestSeatCapacityBounds()
    {
        var courseService = new CourseService();
        var enrollService = new EnrollmentService(courseService);

        var testStudent = new StudentUser { Id = 9992, Name = "Test Student B", Email = "testb@cms.edu", Major = "CS" };
        testStudent.Credentials = new UserCredentials("teststudent-9992", "PasswordHash");
        DataStore.Students.Add(testStudent);

        // Create course with 0 seats left
        var testCourse = new Course(9992, "TEST-992", "Test Course Empty", 3, 10, 101);
        testCourse.AvailableSeats = 0;
        DataStore.Courses.Add(testCourse);

        try
        {
            enrollService.Enroll(testStudent.Id, testCourse.CourseId);
            throw new Exception("Incorrectly allowed enrollment when AvailableSeats = 0.");
        }
        catch (SeatUnavailableException)
        {
            // Expected exception
        }
        finally
        {
            DataStore.Courses.RemoveAll(c => c.CourseId == testCourse.CourseId);
            DataStore.Students.RemoveAll(s => s.Id == testStudent.Id);
        }
    }

    private static void TestCreditOverloadBounds()
    {
        var courseService = new CourseService();
        var enrollService = new EnrollmentService(courseService);

        var testStudent = new StudentUser { Id = 9993, Name = "Test Student C", Email = "testc@cms.edu", Major = "CS" };
        testStudent.Credentials = new UserCredentials("teststudent-9993", "PasswordHash");
        DataStore.Students.Add(testStudent);

        // Create multiple large courses
        var c1 = new Course(99931, "TEST-931", "Big Course A", 5, 20, 101);
        var c2 = new Course(99932, "TEST-932", "Big Course B", 5, 20, 101);
        var c3 = new Course(99933, "TEST-933", "Big Course C", 5, 20, 101);
        var c4 = new Course(99934, "TEST-934", "Big Course D", 3, 20, 101); // Enrolling c4 would load total to 18 credits (exceeding 15 max)

        DataStore.Courses.Add(c1);
        DataStore.Courses.Add(c2);
        DataStore.Courses.Add(c3);
        DataStore.Courses.Add(c4);

        // Clear pre-existing enrollments
        DataStore.Enrollments.RemoveAll(e => e.StudentId == testStudent.Id);

        try
        {
            enrollService.Enroll(testStudent.Id, c1.CourseId);
            enrollService.Enroll(testStudent.Id, c2.CourseId);
            enrollService.Enroll(testStudent.Id, c3.CourseId);

            // Enroll fourth course -> should exceed 15 credits limit and throw CreditsException
            enrollService.Enroll(testStudent.Id, c4.CourseId);
            throw new Exception("Incorrectly allowed enrollment exceeding the 15-credit limit.");
        }
        catch (CreditsException)
        {
            // Expected exception
        }
        finally
        {
            DataStore.Enrollments.RemoveAll(e => e.StudentId == testStudent.Id);
            DataStore.Courses.RemoveAll(c => c.CourseId == c1.CourseId || c.CourseId == c2.CourseId || c.CourseId == c3.CourseId || c.CourseId == c4.CourseId);
            DataStore.Students.RemoveAll(s => s.Id == testStudent.Id);
        }
    }

    private static void TestMaxCourseLimitBounds()
    {
        var courseService = new CourseService();
        var enrollService = new EnrollmentService(courseService);

        var testStudent = new StudentUser { Id = 9994, Name = "Test Student D", Email = "testd@cms.edu", Major = "CS" };
        testStudent.Credentials = new UserCredentials("teststudent-9994", "PasswordHash");
        DataStore.Students.Add(testStudent);

        // Create 5 small courses
        var c1 = new Course(99941, "TEST-941", "Small Course A", 3, 20, 101);
        var c2 = new Course(99942, "TEST-942", "Small Course B", 3, 20, 101);
        var c3 = new Course(99943, "TEST-943", "Small Course C", 3, 20, 101);
        var c4 = new Course(99944, "TEST-944", "Small Course D", 3, 20, 101);
        var c5 = new Course(99945, "TEST-945", "Small Course E", 3, 20, 101); // Enrolling c5 would exceed 4 courses limit

        DataStore.Courses.Add(c1); DataStore.Courses.Add(c2); DataStore.Courses.Add(c3); DataStore.Courses.Add(c4); DataStore.Courses.Add(c5);

        DataStore.Enrollments.RemoveAll(e => e.StudentId == testStudent.Id);

        try
        {
            enrollService.Enroll(testStudent.Id, c1.CourseId);
            enrollService.Enroll(testStudent.Id, c2.CourseId);
            enrollService.Enroll(testStudent.Id, c3.CourseId);
            enrollService.Enroll(testStudent.Id, c4.CourseId); // Exactly 4 courses

            // Enrolling fifth -> should throw MaxCourseException
            enrollService.Enroll(testStudent.Id, c5.CourseId);
            throw new Exception("Incorrectly allowed enrollment exceeding the 4-course maximum limit.");
        }
        catch (MaxCourseException)
        {
            // Expected exception
        }
        finally
        {
            DataStore.Enrollments.RemoveAll(e => e.StudentId == testStudent.Id);
            DataStore.Courses.RemoveAll(c => c.CourseId == c1.CourseId || c.CourseId == c2.CourseId || c.CourseId == c3.CourseId || c.CourseId == c4.CourseId || c.CourseId == c5.CourseId);
            DataStore.Students.RemoveAll(s => s.Id == testStudent.Id);
        }
    }

    private static void TestDeleteCourseWithActiveStudents()
    {
        var courseService = new CourseService();
        var enrollService = new EnrollmentService(courseService);

        var testStudent = new StudentUser { Id = 9995, Name = "Test Student E", Email = "teste@cms.edu", Major = "CS" };
        testStudent.Credentials = new UserCredentials("teststudent-9995", "PasswordHash");
        DataStore.Students.Add(testStudent);

        var testCourse = new Course(9995, "TEST-995", "Test Active Delete", 3, 20, 101);
        DataStore.Courses.Add(testCourse);

        enrollService.Enroll(testStudent.Id, testCourse.CourseId);

        try
        {
            // Attempt deleting the course while student is enrolled
            courseService.DeleteCourse(testCourse.CourseId);
            throw new Exception("Incorrectly allowed course deletion while students were actively enrolled.");
        }
        catch (DeleteCourseException)
        {
            // Expected exception
        }
        finally
        {
            DataStore.Enrollments.RemoveAll(e => e.StudentId == testStudent.Id);
            DataStore.Courses.RemoveAll(c => c.CourseId == testCourse.CourseId);
            DataStore.Students.RemoveAll(s => s.Id == testStudent.Id);
        }
    }
}
