using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using CourseManagementSystem.Features.Courses;
using CourseManagementSystem.Storage;

namespace CourseManagementSystem.Repositories;

public class SqlCourseRepository : ICourseRepository
{
    public async Task<IEnumerable<Course>> GetAllAsync()
    {
        var courses = new List<Course>();
        using var conn = SqlDatabaseService.GetConnection();
        using var cmd = new SqlCommand("SELECT CourseId, CourseCode, CourseName, Credits, MaxSeats, AvailableSeats, FacultyId FROM Courses", conn);
        
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            courses.Add(new Course(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetInt32(3),
                reader.GetInt32(4),
                reader.IsDBNull(6) ? 0 : reader.GetInt32(6)
            ) { AvailableSeats = reader.GetInt32(5) });
        }
        return courses;
    }

    public async Task<Course?> GetByIdAsync(int id)
    {
        using var conn = SqlDatabaseService.GetConnection();
        using var cmd = new SqlCommand("SELECT CourseId, CourseCode, CourseName, Credits, MaxSeats, AvailableSeats, FacultyId FROM Courses WHERE CourseId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Course(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetInt32(3),
                reader.GetInt32(4),
                reader.IsDBNull(6) ? 0 : reader.GetInt32(6)
            ) { AvailableSeats = reader.GetInt32(5) };
        }
        return null;
    }

    public async Task<Course?> GetByCodeAsync(string code)
    {
        using var conn = SqlDatabaseService.GetConnection();
        using var cmd = new SqlCommand("SELECT CourseId, CourseCode, CourseName, Credits, MaxSeats, AvailableSeats, FacultyId FROM Courses WHERE CourseCode = @Code", conn);
        cmd.Parameters.AddWithValue("@Code", code.Trim().ToUpper());

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Course(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetInt32(3),
                reader.GetInt32(4),
                reader.IsDBNull(6) ? 0 : reader.GetInt32(6)
            ) { AvailableSeats = reader.GetInt32(5) };
        }
        return null;
    }

    public async Task<IEnumerable<Course>> SearchAsync(string query)
    {
        var courses = new List<Course>();
        using var conn = SqlDatabaseService.GetConnection();
        using var cmd = new SqlCommand("SELECT CourseId, CourseCode, CourseName, Credits, MaxSeats, AvailableSeats, FacultyId FROM Courses WHERE CourseCode LIKE @Query OR CourseName LIKE @Query", conn);
        cmd.Parameters.AddWithValue("@Query", $"%{query}%");

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            courses.Add(new Course(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetInt32(3),
                reader.GetInt32(4),
                reader.IsDBNull(6) ? 0 : reader.GetInt32(6)
            ) { AvailableSeats = reader.GetInt32(5) });
        }
        return courses;
    }

    public async Task AddAsync(Course course)
    {
        using var conn = SqlDatabaseService.GetConnection();
        using var cmd = new SqlCommand("INSERT INTO Courses (CourseCode, CourseName, Credits, MaxSeats, AvailableSeats, FacultyId) VALUES (@Code, @Name, @Credits, @MaxSeats, @AvailableSeats, @FacultyId); SELECT SCOPE_IDENTITY();", conn);
        cmd.Parameters.AddWithValue("@Code", course.CourseCodeStr);
        cmd.Parameters.AddWithValue("@Name", course.CourseName);
        cmd.Parameters.AddWithValue("@Credits", course.Credits);
        cmd.Parameters.AddWithValue("@MaxSeats", course.MaxSeats);
        cmd.Parameters.AddWithValue("@AvailableSeats", course.MaxSeats);
        cmd.Parameters.AddWithValue("@FacultyId", course.FacultyId == 0 ? (object)DBNull.Value : course.FacultyId);

        await conn.OpenAsync();
        var id = await cmd.ExecuteScalarAsync();
        if (id != null)
        {
            course.CourseId = Convert.ToInt32(id);
        }
    }

    public async Task UpdateAsync(Course course)
    {
        using var conn = SqlDatabaseService.GetConnection();
        using var cmd = new SqlCommand("UPDATE Courses SET CourseName = @Name, Credits = @Credits, MaxSeats = @MaxSeats, AvailableSeats = @AvailableSeats, FacultyId = @FacultyId WHERE CourseId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", course.CourseId);
        cmd.Parameters.AddWithValue("@Name", course.CourseName);
        cmd.Parameters.AddWithValue("@Credits", course.Credits);
        cmd.Parameters.AddWithValue("@MaxSeats", course.MaxSeats);
        cmd.Parameters.AddWithValue("@AvailableSeats", course.AvailableSeats);
        cmd.Parameters.AddWithValue("@FacultyId", course.FacultyId == 0 ? (object)DBNull.Value : course.FacultyId);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(int courseId)
    {
        using var conn = SqlDatabaseService.GetConnection();
        using var cmd = new SqlCommand("DELETE FROM Courses WHERE CourseId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", courseId);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }
}
