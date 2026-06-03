# Course Management System (CMS) 🎓

Welcome to the **Course Management System (CMS)**, an advanced C# console application targeting **.NET 10.0**. This enterprise-grade repository implements a professional feature-sliced layered architecture, comprehensive custom exception layers, and state-of-the-art C# language paradigms (OOP, Structs, Records, and Generics).

---

## 🎨 Premium Visual Console Interface

The application features a beautifully polished console rendering framework designed for visual excellence:

*   💡 **Visual Highlighting System:** Editable table columns (Course Name, Credits, Max Seats) dynamically render in high-contrast **YELLOW** text, while fixed rows remain gray/white.
*   🛡️ **Double-Border Boxes & Custom Menus:** Menus are wrapped inside styled `DarkCyan` double-line frames (`╔═════╗`), and keyboard inputs typed by the user are bolded in **YELLOW**.
*   🔔 **Framed Action Banners:** Success and error messages are framed inside color-highlighted dynamic alert panels (`┌─────┐`).
*   ❓ **Explicit Confirmation Guards:** State-changing commands (course edits, enrollments, drops, logouts) present a confirmation panel (`y/n`) with dynamic width sizing.
*   📊 **Unified Grid Layout:** A custom grid/table generator automatically handles cell alignment, padding, and displays active roster sizes.

---

## 🏗️ System Folder Structure

```text
CourseManagementSystem/
│
├── Program.cs                      # Main entry point and service bootstrap
├── CourseManagementSystem.csproj    # Project file targeting .NET 10.0
│
├── Features/
│   ├── Authentication/
│   │   ├── User.cs                 # BaseUser, AdminUser, FacultyUser, StudentUser models, Credentials struct
│   │   ├── AuthService.cs          # Register/Login service
│   │   └── LoginScreen.cs          # Login and registration menus, polymorphic dashboard dispatcher
│   ├── Admin/
│   │   └── AdminDashboard.cs       # Admin dashboard, overview metrics, and multi-format reports export
│   ├── Faculty/
│   │   └── FacultyDashboard.cs     # Course addition, modifications, and delete commands (interactive grid)
│   ├── Students/
│   │   └── StudentDashboard.cs     # Enrollment commands, drop courses, and auditing logs
│   ├── Courses/
│   │   ├── BaseCourse.cs           # Abstract course model mapping core properties
│   │   ├── Course.cs               # Course record and model inheriting from BaseCourse
│   │   └── CourseService.cs        # Course CRUD commands throwing custom exceptions
│   └── Enrollments/
│       ├── Enrollment.cs           # Enrollment details linking student to course
│       ├── EnrollmentHistory.cs    # Transaction logging
│       ├── EnrollmentService.cs    # Core rules engine enforcing credit loads, duplicates, and seating
│       └── IEnrollable.cs          # Decoupled interface contract
│
├── Exceptions/
│   ├── CapacityException.cs        # Capacity seat boundary errors
│   ├── CourseCodeException.cs      # Invalid code format errors
│   ├── CourseNotFoundException.cs  # Undefined course references
│   ├── CreditsException.cs         # Out-of-bounds credit value or overload errors
│   ├── DeleteCourseException.cs    # Blocks deleting courses with active student rosters
│   ├── DurationException.cs        # Custom term duration exceptions
│   ├── DuplicateEnrollmentException.cs# Re-enrollment blocks
│   ├── EnrollmentException.cs      # General enrollment faults
│   ├── MaxCourseException.cs       # Limit student to maximum of 4 active courses
│   └── SeatUnavailableException.cs # Seat counts full checks
│
├── Shared/
│   ├── ConsoleHelper.cs            # Dynamic coloring and table printers
│   ├── CourseCode.cs               # Struct value object validating course code patterns
│   ├── DataStore.cs                # JSON deserialization mapper and seeds
│   └── ValidationHelper.cs         # Input format tests
│
└── Storage/
    └── FileStorage.cs              # General file read/write serialization utility
```

---

## 💎 Deep Dive: OOP Concepts, Structs, Records, & Collections

### 1. Object-Oriented Programming (OOP) Paradigms

This project adheres strictly to **Domain-Driven Design (DDD)** and core OOP principles:

*   **Abstraction & Abstract Classes:** 
    *   *Where:* [BaseUser.cs](file:///l:/Student_Course_Enrollment_System/Features/Authentication/User.cs) and [BaseCourse.cs](file:///l:/Student_Course_Enrollment_System/Features/Courses/BaseCourse.cs).
    *   *Why:* By defining common features, properties, and constructors in abstract base classes, we ensure code reuse and establish standard behavior contracts. E.g., `BaseUser` mandates the abstract method `GetDashboardWelcomeMessage()`.
*   **Inheritance:**
    *   *Where:* `StudentUser`, `FacultyUser`, and `AdminUser` inherit from `BaseUser`. `Course` inherits from `BaseCourse`.
    *   *Why:* Establishes type hierarchies and promotes polymorphism. Standard user management can address any account type as a `BaseUser` while specializing attributes (`Major` on `StudentUser`, `Department` on `FacultyUser`).
*   **Polymorphism (Dynamic Dispatch):**
    *   *Where:* Polymorphic welcome banners are rendered in [LoginScreen.cs](file:///l:/Student_Course_Enrollment_System/Features/Authentication/LoginScreen.cs#L85-L101) during login.
    *   *Why:* The dashboard dispatcher accepts a generic `BaseUser` object and triggers the appropriate polymorphic screen behavior depending on the specific subclass runtime type.
*   **Encapsulation & Validation:**
    *   *Where:* Throughout all services and backing properties (e.g., [EnrollmentService.cs](file:///l:/Student_Course_Enrollment_System/Features/Enrollments/EnrollmentService.cs)).
    *   *Why:* Restricts direct state modification and protects internal invariants. Modifying course capacity or enrolling students must run through rules engines that throw structured domain exceptions instead of setting values directly.

#### 📝 Full OOP Code Snippet ([User.cs](file:///l:/Student_Course_Enrollment_System/Features/Authentication/User.cs)):
```csharp
public abstract class BaseUser
{
    public int Id { get; set; }
    public UserCredentials Credentials { get; set; }
    public Role UserRole { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }

    protected BaseUser()
    {
        Name = string.Empty;
        Email = string.Empty;
    }

    public abstract string GetDashboardWelcomeMessage();
}

public sealed class StudentUser : BaseUser
{
    public string Major { get; set; } = string.Empty;

    public StudentUser() : base() { UserRole = Role.Student; }

    public override sealed string GetDashboardWelcomeMessage() => $"✔ Welcome Student {Name}";
}
```

---

### 2. Structs (C# Value Objects)

*   **Where:** [CourseCode.cs](file:///l:/Student_Course_Enrollment_System/Shared/CourseCode.cs) and `UserCredentials` inside [User.cs](file:///l:/Student_Course_Enrollment_System/Features/Authentication/User.cs).
*   **Why Structs are Used here:**
    1.  **Value-Based Semantics:** Course codes (like `"CS-101"`) and user credentials are characterized solely by their values, not by their identity in memory. Structs provide built-in value equality.
    2.  **Memory Optimization:** Structs are stack-allocated, avoiding garbage collection (GC) overhead and heap fragmentation associated with short-lived reference objects.
    3.  **Strict Domain Invariance:** A `CourseCode` struct contains validation logic inside its constructor. It is impossible to instantiate an invalid `CourseCode` (e.g., `invalidcode` throws a `CourseCodeException`), ensuring that invalid codes never circulate in memory.

#### 📝 Full Struct Code Snippet ([CourseCode.cs](file:///l:/Student_Course_Enrollment_System/Shared/CourseCode.cs)):
```csharp
public struct CourseCode
{
    private readonly string _code;

    public string Code => _code ?? string.Empty;

    public CourseCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new CourseCodeException("Course code cannot be empty.");

        string cleaned = code.Trim().ToUpper();
        if (!Regex.IsMatch(cleaned, @"^[A-Z]+-\d+$"))
            throw new CourseCodeException($"Invalid Course Code format '{code}'.");

        _code = cleaned;
    }

    public override string ToString() => Code;
    public static implicit operator string(CourseCode courseCode) => courseCode.Code;
}
```

---

### 3. Records (C# Immutable Data Types)

*   **Where:** `CourseRecord` inside [Course.cs](file:///l:/Student_Course_Enrollment_System/Features/Courses/Course.cs) and `EnrollmentHistory` inside [EnrollmentHistory.cs](file:///l:/Student_Course_Enrollment_System/Features/Enrollments/EnrollmentHistory.cs).
*   **Why Records are Used here:**
    1.  **Data Transfer (DTOs):** In C#, records provide a clean, concise syntax for immutable read-only objects. They are ideal for conveying database events or snapshots (like historical transactions).
    2.  **Compiler-Synthesized Features:** The C# compiler automatically generates positional parameters, properties, `Equals`, `GetHashCode`, and a descriptive `ToString` override, drastically reducing boilerplate code.
    3.  **Non-Destructive Mutation:** Records facilitate cloning with modifications using the C# `with` keyword, retaining thread-safety and predictability.

#### 📝 Full Record Code Snippet ([Course.cs](file:///l:/Student_Course_Enrollment_System/Features/Courses/Course.cs#L5)):
```csharp
// Declaring a lightweight, immutable Course DTO for UI presentation or serialization
public sealed record CourseRecord(
    int CourseId, 
    string CourseCode, 
    string CourseName, 
    int Credits, 
    int AvailableSeats
);

public class Course : BaseCourse
{
    public int FacultyId { get; set; }
    
    public CourseRecord ToRecord() => 
        new CourseRecord(CourseId, CourseCodeStr, CourseName, Credits, AvailableSeats);
}
```

---

### 4. Generics & Collections

*   **Where:** In [DataStore.cs](file:///l:/Student_Course_Enrollment_System/Shared/DataStore.cs) (management of lists), [ConsoleHelper.cs](file:///l:/Student_Course_Enrollment_System/Shared/ConsoleHelper.cs) (table rendering indexes), and [FileStorage.cs](file:///l:/Student_Course_Enrollment_System/Storage/FileStorage.cs) (decoupled JSON mapper).
*   **Why Collections & Generics are Used here:**
    1.  **Type-Safe Dynamic Storage (`List<T>`):** The lists of courses, students, and enrollments grow dynamically as users register and register for classes. Generic lists provide compile-time safety and eliminate expensive boxing/unboxing costs.
    2.  **O(1) Fast Index Verification (`HashSet<T>`):** In [ConsoleHelper.PrintTable](file:///l:/Student_Course_Enrollment_System/Shared/ConsoleHelper.cs#L226), we use a generic `HashSet<int> editableColIndices` to highlight yellow columns. Lookup operations in a `HashSet` occur in O(1) time complexity, ensuring instant screen refreshes compared to an O(N) array scan.
    3.  **Generic Data Serialization (`FileStorage<T>`):** Generic classes enable decoupling storage concerns from specific entities, allowing one codebase to save/load lists of students, faculty, or courses seamlessly.

#### 📝 Full Collections & Generics Code Snippet ([FileStorage.cs](file:///l:/Student_Course_Enrollment_System/Storage/FileStorage.cs)):
```csharp
public static class FileStorage
{
    // A completely generic load helper that deserializes lists of any type
    public static List<T> LoadList<T>(string fileName)
    {
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
        if (!File.Exists(path))
            return new List<T>();

        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
    }

    // A completely generic save helper that serializes lists of any type
    public static void SaveList<T>(string fileName, List<T> list)
    {
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
        string json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(path, json);
    }
}
```

---

## 📡 Advanced C# Generic Asynchronous Delegates & Events

To facilitate decoupled communication and robust background logging without blocking the main rendering loop, the application integrates a high-performance **Generic Asynchronous Event Broker**.

### 1. Asynchronous Delegate Definition
In standard C#, events returning `async void` are highly discouraged because exceptions cannot be caught easily, and callers cannot await task completion. We resolve this by declaring a generic asynchronous delegate returning a `Task`:

```csharp
public delegate Task AsyncEventHandler<TSender, TEventArgs>(TSender sender, TEventArgs e) 
    where TEventArgs : EventArgs;
```

### 2. Thread-Safe Event Broker (`AsyncEventBroker.cs`)
Subscribers can register high-performance handlers returning `Task`. When an event occurs, handlers are invoked concurrently using `Task.WhenAll`:

```csharp
public static class AsyncEventBroker
{
    public static class Publisher<TEventArgs> where TEventArgs : EventArgs
    {
        private static readonly List<Func<object, TEventArgs, Task>> _handlers = new();
        private static readonly object _lock = new();

        public static void Subscribe(Func<object, TEventArgs, Task> handler)
        {
            lock (_lock) { if (!_handlers.Contains(handler)) _handlers.Add(handler); }
        }

        public static async Task RaiseAsync(object sender, TEventArgs e)
        {
            List<Func<object, TEventArgs, Task>> handlersToInvoke;
            lock (_lock) { handlersToInvoke = _handlers.ToList(); }
            
            if (handlersToInvoke.Count == 0) return;
            var tasks = handlersToInvoke.Select(handler => handler(sender, e));
            await Task.WhenAll(tasks);
        }
    }
}
```

### 3. Asynchronous Subscriptions in `Program.cs`
Subscribers register handler callbacks to execute asynchronously when courses are added or student enrollment events are raised:
```csharp
AsyncEventBroker.Publisher<StudentEnrolledEventArgs>.Subscribe(async (sender, e) =>
{
    await Task.Run(() => {
        ConsoleHelper.LogOperation($"[EVENT] Student '{e.StudentId}' enrolled in '{e.CourseId}'.");
    });
});
```

---

## 🛢 SQL Server Database Integration & Connection (LAKSHAYA)

The system includes a state-of-the-art database layer connected using ADO.NET and SQL Server pointing to the system named **LAKSHAYA**.

### 1. Connection String Config (`SqlDatabaseService.cs`)
The DB client uses connection pooling and security properties to query the SQL Server instance:
```csharp
private const string ConnectionString = "Server=LAKSHAYA;Database=CourseEnrollmentDB;Trusted_Connection=True;TrustServerCertificate=True;Max Pool Size=100;";
```

### 2. Graceful Fallback Architecture
If the server `LAKSHAYA` is reachable at runtime, the application automatically routes all calls into SQL Server repositories. Otherwise, it gracefully falls back to the JSON/In-Memory database layer, preventing application crashes:
```csharp
if (SqlDatabaseService.TestConnection())
{
    UseSql = true;
    CourseRepository = new SqlCourseRepository();
    EnrollmentRepository = new SqlEnrollmentRepository();
    UserRepository = new SqlUserRepository();
}
```

---

## ⚡ Filtered Indexes & Stored Procedures (db_schema.sql)

The complete SQL database code is supplied in [db_schema.sql](file:///l:/Team%20Project/Student_Course_Enrollment_System/db_schema.sql) at the root of the project.

### 1. Optimized Filtered Index
To speed up active registration lookups and reduce index sizes, the system uses a **Filtered Index** in SQL Server:
```sql
CREATE NONCLUSTERED INDEX IX_ActiveEnrollments_Status 
ON Enrollments (StudentId, CourseId) 
INCLUDE (EnrollDate)
WHERE Status = 'Active';
```

### 2. Transactional Stored Procedure (`sp_EnrollStudent`)
All enrollment business policies (checking active credits, verifying maximum of 4 active courses, duplicate enrollment validations, decrementing seats) are encapsulated in a single, transactional stored procedure:
```sql
CREATE PROCEDURE sp_EnrollStudent
    @StudentId INT,
    @CourseId INT,
    @Success BIT OUTPUT,
    @ErrorMessage NVARCHAR(255) OUTPUT
AS
...
```

---

## 🚀 Build & Run Instructions

To compile and launch the application locally on Windows, execute the following commands:

```powershell
# Restore dependencies and build the net10.0 project
dotnet build

# Launch the interactive console application
dotnet run
```

### 🔑 Seeded Demo Accounts
Use the credentials below to log in and test specific system roles (Admin, Faculty, or Student):

*   **System Administrator:**
    *   Username: `admin-101`
    *   Password: `Admin@123`
*   **Faculty Member:**
    *   Username: `faculty-101`
    *   Password: `Faculty@123`
*   **Student Account:**
    *   Username: `student-101`
    *   Password: `Student@123`
*   **Student Account (Secondary):**
    *   Username: `student-102`
    *   Password: `Student@123`

---

> [!TIP]
> **Edge Case Automated Testing:** Select **Option 3** from the Main Gateway screen to launch the built-in, comprehensive automated test suite. This suite programmatically checks username format validation, course code structures, re-enrollment blocks, credit-hour checks, and seat capacity limits under stress scenarios.

