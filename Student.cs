namespace StudentManagementSystem;

public sealed class Student
{
    public int StudentId { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public DateTime DateOfBirth { get; set; }
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = "";
    public DateTime EnrollmentDate { get; set; }
    public string FullName => $"{FirstName} {LastName}";
}

public sealed class Department
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = "";
    public override string ToString() => DepartmentName;
}
