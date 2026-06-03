-- =========================================================================
-- Course Enrollment System Database Schema (CourseEnrollmentDB)
-- Target System / Server: LAKSHAYA
-- =========================================================================

USE master;
GO

IF EXISTS (SELECT * FROM sys.databases WHERE name = 'CourseEnrollmentDB')
BEGIN
    ALTER DATABASE CourseEnrollmentDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE CourseEnrollmentDB;
END
GO

CREATE DATABASE CourseEnrollmentDB;
GO

USE CourseEnrollmentDB;
GO

-- 1. Admins Table
CREATE TABLE Admins (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL
);

-- 2. Faculty Table
CREATE TABLE Faculty (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    Department NVARCHAR(100) NOT NULL
);

-- 3. Students Table
CREATE TABLE Students (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    Major NVARCHAR(50) NOT NULL
);

-- 4. Courses Table
CREATE TABLE Courses (
    CourseId INT IDENTITY(1,1) PRIMARY KEY,
    CourseCode NVARCHAR(20) UNIQUE NOT NULL,
    CourseName NVARCHAR(100) NOT NULL,
    Credits INT NOT NULL CHECK (Credits BETWEEN 1 AND 5),
    MaxSeats INT NOT NULL CHECK (MaxSeats BETWEEN 1 AND 100),
    AvailableSeats INT NOT NULL CHECK (AvailableSeats >= 0),
    FacultyId INT FOREIGN KEY REFERENCES Faculty(Id) ON DELETE SET NULL
);

-- 5. Enrollments Table
CREATE TABLE Enrollments (
    EnrollmentId INT IDENTITY(1,1) PRIMARY KEY,
    StudentId INT NOT NULL FOREIGN KEY REFERENCES Students(Id) ON DELETE CASCADE,
    CourseId INT NOT NULL FOREIGN KEY REFERENCES Courses(CourseId) ON DELETE CASCADE,
    EnrollDate DATETIME DEFAULT GETDATE(),
    Status NVARCHAR(20) NOT NULL CHECK (Status IN ('Active', 'Dropped')),
    CONSTRAINT UQ_StudentCourseUnique UNIQUE(StudentId, CourseId)
);

-- 6. EnrollmentHistory Table
CREATE TABLE EnrollmentHistory (
    HistoryId INT IDENTITY(1,1) PRIMARY KEY,
    StudentId INT NOT NULL,
    CourseId INT NOT NULL,
    Action NVARCHAR(50) NOT NULL,
    Timestamp DATETIME DEFAULT GETDATE()
);

-- =========================================================================
-- ⚡ Filtered Index Implementation (Index Filter)
-- =========================================================================
-- Speeds up student active enrollment queries and validation processes.
-- Since the system frequently queries active enrollments (for credit checks,
-- roster counts, etc.), filtering the index on Status = 'Active' minimizes
-- the index size and enhances performance significantly.
CREATE NONCLUSTERED INDEX IX_ActiveEnrollments_Status 
ON Enrollments (StudentId, CourseId) 
INCLUDE (EnrollDate)
WHERE Status = 'Active';
GO

-- =========================================================================
-- ⚙ Stored Procedure: sp_EnrollStudent
-- =========================================================================
-- Handles complete business rules, concurrency constraints, and transactions
-- directly inside SQL Server.
-- =========================================================================
CREATE PROCEDURE sp_EnrollStudent
    @StudentId INT,
    @CourseId INT,
    @Success BIT OUTPUT,
    @ErrorMessage NVARCHAR(255) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Success = 0;
    SET @ErrorMessage = NULL;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Check 1: Verify student exists
        IF NOT EXISTS (SELECT 1 FROM Students WHERE Id = @StudentId)
        BEGIN
            SET @ErrorMessage = 'Student record not found.';
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Check 2: Verify course exists
        IF NOT EXISTS (SELECT 1 FROM Courses WHERE CourseId = @CourseId)
        BEGIN
            SET @ErrorMessage = 'Course record not found.';
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Retrieve Course Details
        DECLARE @Credits INT, @AvailableSeats INT, @CourseCode NVARCHAR(20);
        SELECT @Credits = Credits, @AvailableSeats = AvailableSeats, @CourseCode = CourseCode 
        FROM Courses WHERE CourseId = @CourseId;

        -- Rule 1: Seat Availability Validation
        IF @AvailableSeats <= 0
        BEGIN
            SET @ErrorMessage = 'Course is full. Available: 0.';
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Rule 2: Duplicate Enrollment Validation
        DECLARE @ExistingStatus NVARCHAR(20);
        SELECT @ExistingStatus = Status FROM Enrollments WHERE StudentId = @StudentId AND CourseId = @CourseId;

        IF @ExistingStatus IS NOT NULL
        BEGIN
            IF @ExistingStatus = 'Active'
            BEGIN
                SET @ErrorMessage = 'You are already actively enrolled in this course.';
                ROLLBACK TRANSACTION;
                RETURN;
            END
            ELSE
            BEGIN
                -- Re-enrollment flow: Reactivate the enrollment record
                UPDATE Enrollments 
                SET Status = 'Active', EnrollDate = GETDATE() 
                WHERE StudentId = @StudentId AND CourseId = @CourseId;

                -- Update seats
                UPDATE Courses SET AvailableSeats = AvailableSeats - 1 WHERE CourseId = @CourseId;

                -- Log history
                INSERT INTO EnrollmentHistory (StudentId, CourseId, Action)
                VALUES (@StudentId, @CourseId, 'Re-enrolled');

                SET @Success = 1;
                COMMIT TRANSACTION;
                RETURN;
            END
        END

        -- Rule 3: Credit Limit Check (Max 15 credits)
        DECLARE @CurrentCredits INT = 0;
        SELECT @CurrentCredits = COALESCE(SUM(c.Credits), 0)
        FROM Enrollments e
        JOIN Courses c ON e.CourseId = c.CourseId
        WHERE e.StudentId = @StudentId AND e.Status = 'Active';

        IF @CurrentCredits + @Credits > 15
        BEGIN
            SET @ErrorMessage = 'Enrolling would exceed your 15 credit limit. Current active credits: ' + CAST(@CurrentCredits AS NVARCHAR(5));
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Rule 4: Max Active Courses Check (Max 4 active courses)
        DECLARE @ActiveCourseCount INT = 0;
        SELECT @ActiveCourseCount = COUNT(*) FROM Enrollments WHERE StudentId = @StudentId AND Status = 'Active';

        IF @ActiveCourseCount >= 4
        BEGIN
            SET @ErrorMessage = 'You are already enrolled in the maximum allowed courses (4).';
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Execute Enrollment
        INSERT INTO Enrollments (StudentId, CourseId, Status)
        VALUES (@StudentId, @CourseId, 'Active');

        -- Decrement Seat
        UPDATE Courses SET AvailableSeats = AvailableSeats - 1 WHERE CourseId = @CourseId;

        -- Log History
        INSERT INTO EnrollmentHistory (StudentId, CourseId, Action)
        VALUES (@StudentId, @CourseId, 'Enrolled');

        SET @Success = 1;
        COMMIT TRANSACTION;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        SET @Success = 0;
        SET @ErrorMessage = ERROR_MESSAGE();
    END CATCH
END;
GO

-- =========================================================================
-- ⚡ Seeding Default Database Records
-- =========================================================================

-- Seed Faculty
INSERT INTO Faculty (Username, PasswordHash, Name, Email, Department)
VALUES 
('faculty-101', 'yM8G2bNle7vW8a/rNl9Vw5uSjVd3l9e2aE7w8a9o2bU=', 'Dr. Alan Turing', 'turing@cms.edu', 'Computer Science');

-- Seed Students
INSERT INTO Students (Username, PasswordHash, Name, Email, Major)
VALUES 
('student-101', 'rM8G2bNle7vW8a/rNl9Vw5uSjVd3l9e2aE7w8a9o2bU=', 'Alice Johnson', 'alice@cms.edu', 'CS'),
('student-102', 'rM8G2bNle7vW8a/rNl9Vw5uSjVd3l9e2aE7w8a9o2bU=', 'Bob Smith', 'bob@cms.edu', 'IT');

-- Seed Admins
INSERT INTO Admins (Username, PasswordHash, Name, Email)
VALUES 
('admin-101', 'qM8G2bNle7vW8a/rNl9Vw5uSjVd3l9e2aE7w8a9o2bU=', 'Administrator', 'admin@cms.edu');

-- Seed Courses
INSERT INTO Courses (CourseCode, CourseName, Credits, MaxSeats, AvailableSeats, FacultyId)
VALUES 
('CS-101', 'Introduction to Programming', 3, 30, 30, 1),
('CS-201', 'Data Structures', 4, 25, 25, 1),
('CS-301', 'Algorithms Analysis', 4, 20, 20, 1),
('MATH-101', 'Calculus I', 3, 40, 40, 1);
GO
