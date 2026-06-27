namespace AIS.WebApi.Models;

public class Status
{
    public int StatusID { get; set; }
    public string StatusName { get; set; } = null!;
}

public class Specialty
{
    public int SpecialtyID { get; set; }
    public string SpecialtyName { get; set; } = null!;
}

public class Role
{
    public int RoleID { get; set; }
    public string RoleName { get; set; } = null!;
}

public class Employee
{
    public int EmployeeID { get; set; }
    public string LastName { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string? MiddleName { get; set; }
    public string Email { get; set; } = null!;
    public int? StatusID { get; set; }
    public int? SpecialtyID { get; set; }
    public string Login { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string? PhotoPath { get; set; }
    public byte[]? PhotoData { get; set; }
    public int? RoleID { get; set; }

    public Status? Status { get; set; }
    public Specialty? Specialty { get; set; }
    public Role? Role { get; set; }
}

public class Discipline
{
    public int DisciplineID { get; set; }
    public string DisciplineName { get; set; } = null!;
    public int? SpecialtyID { get; set; }
    public Specialty? Specialty { get; set; }
}

public class StudentGroup
{
    public int GroupID { get; set; }
    public string GroupName { get; set; } = null!;
    public int? SpecialtyID { get; set; }
    public int? DepartmentHeadID { get; set; }
    public Specialty? Specialty { get; set; }
    public Employee? DepartmentHead { get; set; }
}

public class Student
{
    public int StudentID { get; set; }
    public string LastName { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string? MiddleName { get; set; }
    public int? GroupID { get; set; }
    public StudentGroup? Group { get; set; }
}

public class AcademicLoad
{
    public int LoadID { get; set; }
    public int EmployeeID { get; set; }
    public int DisciplineID { get; set; }
    public int GroupID { get; set; }
    public Employee? Employee { get; set; }
    public Discipline? Discipline { get; set; }
    public StudentGroup? Group { get; set; }
}

public class Schedule
{
    public int ScheduleID { get; set; }
    public int LoadID { get; set; }
    public DateOnly ClassDate { get; set; }
    public int ClassNumber { get; set; }
    public string? RoomNumber { get; set; }
    public AcademicLoad? Load { get; set; }
}

public class JournalEntry
{
    public int JournalID { get; set; }
    public int StudentID { get; set; }
    public int ScheduleID { get; set; }
    public string? Grade { get; set; }
    public string? Comment { get; set; }
    public Student? Student { get; set; }
    public Schedule? Schedule { get; set; }
}
