using System;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using CourseManagementSystem.Features.Authentication;
using CourseManagementSystem.Storage;

namespace CourseManagementSystem.Repositories;

public class SqlUserRepository : IUserRepository
{
    public async Task<BaseUser?> LoginAsync(string username, string passwordHash)
    {
        using var conn = SqlDatabaseService.GetConnection();
        await conn.OpenAsync();

        // 1. Try Admin
        using (var cmd = new SqlCommand("SELECT Id, Name, Email FROM Admins WHERE Username = @Username AND PasswordHash = @Hash", conn))
        {
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Hash", passwordHash);
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new AdminUser
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Email = reader.GetString(2),
                    Credentials = new UserCredentials(username, passwordHash)
                };
            }
        }

        // 2. Try Faculty
        using (var cmd = new SqlCommand("SELECT Id, Name, Email, Department FROM Faculty WHERE Username = @Username AND PasswordHash = @Hash", conn))
        {
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Hash", passwordHash);
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new FacultyUser
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Email = reader.GetString(2),
                    Department = reader.GetString(3),
                    Credentials = new UserCredentials(username, passwordHash)
                };
            }
        }

        // 3. Try Student
        using (var cmd = new SqlCommand("SELECT Id, Name, Email, Major FROM Students WHERE Username = @Username AND PasswordHash = @Hash", conn))
        {
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Hash", passwordHash);
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new StudentUser
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Email = reader.GetString(2),
                    Major = reader.GetString(3),
                    Credentials = new UserCredentials(username, passwordHash)
                };
            }
        }

        return null;
    }

    public async Task<bool> UsernameExistsAsync(string username)
    {
        using var conn = SqlDatabaseService.GetConnection();
        await conn.OpenAsync();

        using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Admins WHERE Username = @Username", conn))
        {
            cmd.Parameters.AddWithValue("@Username", username);
            if ((int)await cmd.ExecuteScalarAsync()! > 0) return true;
        }

        using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Faculty WHERE Username = @Username", conn))
        {
            cmd.Parameters.AddWithValue("@Username", username);
            if ((int)await cmd.ExecuteScalarAsync()! > 0) return true;
        }

        using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Students WHERE Username = @Username", conn))
        {
            cmd.Parameters.AddWithValue("@Username", username);
            if ((int)await cmd.ExecuteScalarAsync()! > 0) return true;
        }

        return false;
    }

    public async Task<bool> RegisterStudentAsync(StudentUser student)
    {
        using var conn = SqlDatabaseService.GetConnection();
        using var cmd = new SqlCommand("INSERT INTO Students (Username, PasswordHash, Name, Email, Major) VALUES (@Username, @Hash, @Name, @Email, @Major); SELECT SCOPE_IDENTITY();", conn);
        cmd.Parameters.AddWithValue("@Username", student.Credentials.Username);
        cmd.Parameters.AddWithValue("@Hash", student.Credentials.PasswordHash);
        cmd.Parameters.AddWithValue("@Name", student.Name);
        cmd.Parameters.AddWithValue("@Email", student.Email);
        cmd.Parameters.AddWithValue("@Major", student.Major);

        await conn.OpenAsync();
        var id = await cmd.ExecuteScalarAsync();
        if (id != null)
        {
            student.Id = Convert.ToInt32(id);
            return true;
        }
        return false;
    }

    public async Task<bool> RegisterFacultyAsync(FacultyUser faculty)
    {
        using var conn = SqlDatabaseService.GetConnection();
        using var cmd = new SqlCommand("INSERT INTO Faculty (Username, PasswordHash, Name, Email, Department) VALUES (@Username, @Hash, @Name, @Email, @Department); SELECT SCOPE_IDENTITY();", conn);
        cmd.Parameters.AddWithValue("@Username", faculty.Credentials.Username);
        cmd.Parameters.AddWithValue("@Hash", faculty.Credentials.PasswordHash);
        cmd.Parameters.AddWithValue("@Name", faculty.Name);
        cmd.Parameters.AddWithValue("@Email", faculty.Email);
        cmd.Parameters.AddWithValue("@Department", faculty.Department);

        await conn.OpenAsync();
        var id = await cmd.ExecuteScalarAsync();
        if (id != null)
        {
            faculty.Id = Convert.ToInt32(id);
            return true;
        }
        return false;
    }

    public async Task<BaseUser?> GetUserByIdAsync(int id, Role role)
    {
        using var conn = SqlDatabaseService.GetConnection();
        await conn.OpenAsync();

        if (role == Role.Admin)
        {
            using var cmd = new SqlCommand("SELECT Id, Username, PasswordHash, Name, Email FROM Admins WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new AdminUser
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(3),
                    Email = reader.GetString(4),
                    Credentials = new UserCredentials(reader.GetString(1), reader.GetString(2))
                };
            }
        }
        else if (role == Role.Faculty)
        {
            using var cmd = new SqlCommand("SELECT Id, Username, PasswordHash, Name, Email, Department FROM Faculty WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new FacultyUser
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(3),
                    Email = reader.GetString(4),
                    Department = reader.GetString(5),
                    Credentials = new UserCredentials(reader.GetString(1), reader.GetString(2))
                };
            }
        }
        else if (role == Role.Student)
        {
            using var cmd = new SqlCommand("SELECT Id, Username, PasswordHash, Name, Email, Major FROM Students WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new StudentUser
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(3),
                    Email = reader.GetString(4),
                    Major = reader.GetString(5),
                    Credentials = new UserCredentials(reader.GetString(1), reader.GetString(2))
                };
            }
        }

        return null;
    }
}
