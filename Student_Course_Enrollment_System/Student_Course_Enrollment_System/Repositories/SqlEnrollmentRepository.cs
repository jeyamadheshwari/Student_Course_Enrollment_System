using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using CourseManagementSystem.Features.Enrollments;
using CourseManagementSystem.Storage;
using CourseManagementSystem.Exceptions;

namespace CourseManagementSystem.Repositories;

public class SqlEnrollmentRepository : IEnrollmentRepository
{
    public async Task EnrollAsync(int studentId, int courseId)
    {
        using var conn = SqlDatabaseService.GetConnection();
        using var cmd = new SqlCommand("sp_EnrollStudent", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.AddWithValue("@StudentId", studentId);
        cmd.Parameters.AddWithValue("@CourseId", courseId);

        var successParam = new SqlParameter("@Success", SqlDbType.Bit) { Direction = ParameterDirection.Output };
        var errMsgParam = new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 255) { Direction = ParameterDirection.Output };
        
        cmd.Parameters.Add(successParam);
        cmd.Parameters.Add(errMsgParam);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();

        bool success = (bool)successParam.Value;
        if (!success)
        {
            string errMsg = errMsgParam.Value != DBNull.Value ? (string)errMsgParam.Value : "Failed to enroll student.";
            throw new EnrollmentException(errMsg);
        }
    }

    public async Task DropAsync(int studentId, int courseId)
    {
        using var conn = SqlDatabaseService.GetConnection();
        await conn.OpenAsync();
        
        using var transaction = conn.BeginTransaction();
        try
        {
            // Update enrollment status to Dropped
            using var cmdUpdate = new SqlCommand(
                "UPDATE Enrollments SET Status = 'Dropped' WHERE StudentId = @StudentId AND CourseId = @CourseId AND Status = 'Active'", 
                conn, transaction);
            cmdUpdate.Parameters.AddWithValue("@StudentId", studentId);
            cmdUpdate.Parameters.AddWithValue("@CourseId", courseId);
            int rowsAffected = await cmdUpdate.ExecuteNonQueryAsync();

            if (rowsAffected == 0)
            {
                throw new EnrollmentException("No active enrollment found to drop.");
            }

            // Restore Seat
            using var cmdSeat = new SqlCommand(
                "UPDATE Courses SET AvailableSeats = CASE WHEN AvailableSeats < MaxSeats THEN AvailableSeats + 1 ELSE MaxSeats END WHERE CourseId = @CourseId", 
                conn, transaction);
            cmdSeat.Parameters.AddWithValue("@CourseId", courseId);
            await cmdSeat.ExecuteNonQueryAsync();

            // Log history
            using var cmdHistory = new SqlCommand(
                "INSERT INTO EnrollmentHistory (StudentId, CourseId, Action) VALUES (@StudentId, @CourseId, 'Dropped')", 
                conn, transaction);
            cmdHistory.Parameters.AddWithValue("@StudentId", studentId);
            cmdHistory.Parameters.AddWithValue("@CourseId", courseId);
            await cmdHistory.ExecuteNonQueryAsync();

            await transaction.CommitAsync();
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<IEnumerable<Enrollment>> GetStudentActiveEnrollmentsAsync(int studentId)
    {
        var list = new List<Enrollment>();
        using var conn = SqlDatabaseService.GetConnection();
        using var cmd = new SqlCommand("SELECT EnrollmentId, StudentId, CourseId, EnrollDate, Status FROM Enrollments WHERE StudentId = @StudentId AND Status = 'Active'", conn);
        cmd.Parameters.AddWithValue("@StudentId", studentId);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new Enrollment
            {
                EnrollmentId = reader.GetInt32(0),
                StudentId = reader.GetInt32(1),
                CourseId = reader.GetInt32(2),
                EnrollDate = reader.GetDateTime(3),
                Status = Enum.Parse<EnrollmentStatus>(reader.GetString(4))
            });
        }
        return list;
    }

    public async Task<IEnumerable<EnrollmentHistory>> GetStudentHistoryAsync(int studentId)
    {
        var list = new List<EnrollmentHistory>();
        using var conn = SqlDatabaseService.GetConnection();
        using var cmd = new SqlCommand("SELECT StudentId, CourseId, Action, Timestamp FROM EnrollmentHistory WHERE StudentId = @StudentId ORDER BY Timestamp DESC", conn);
        cmd.Parameters.AddWithValue("@StudentId", studentId);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new EnrollmentHistory(
                reader.GetInt32(0),
                reader.GetInt32(1),
                reader.GetString(2)
            ) { Timestamp = reader.GetDateTime(3) });
        }
        return list;
    }

    public async Task<int> GetStudentCreditsAsync(int studentId)
    {
        using var conn = SqlDatabaseService.GetConnection();
        // Leverages the Filtered Index automatically on execution
        using var cmd = new SqlCommand(
            "SELECT COALESCE(SUM(c.Credits), 0) FROM Enrollments e JOIN Courses c ON e.CourseId = c.CourseId WHERE e.StudentId = @StudentId AND e.Status = 'Active'", 
            conn);
        cmd.Parameters.AddWithValue("@StudentId", studentId);

        await conn.OpenAsync();
        var res = await cmd.ExecuteScalarAsync();
        return res != null ? Convert.ToInt32(res) : 0;
    }
}
