using System;
using Microsoft.Data.SqlClient;

namespace CourseManagementSystem.Storage;

/// <summary>
/// Service providing SQL Server connection configuration targeting the system 'LAKSHAYA'.
/// </summary>
public static class SqlDatabaseService
{
    // High-performance connection string targeting the LAKSHAYA server as requested
    private const string ConnectionString = "Server=LAKSHAYA;Database=CourseEnrollmentDB;Trusted_Connection=True;TrustServerCertificate=True;Max Pool Size=100;Connect Timeout=30;";

    /// <summary>
    /// Creates and returns a new SqlConnection object.
    /// </summary>
    public static SqlConnection GetConnection()
    {
        return new SqlConnection(ConnectionString);
    }

    /// <summary>
    /// Helper to test if the connection can be successfully opened.
    /// </summary>
    public static bool TestConnection()
    {
        try
        {
            using var conn = GetConnection();
            conn.Open();
            return true;
        }
        catch
        {
            return false;
        }
    }
}
