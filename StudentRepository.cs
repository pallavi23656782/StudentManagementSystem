using MySqlConnector;
using System.Data;

namespace StudentManagementSystem;

public sealed class StudentRepository
{
    private readonly string connectionString;
    public StudentRepository(string connectionString) => this.connectionString = connectionString;

    public async Task<List<Department>> GetDepartmentsAsync()
    {
        var result = new List<Department>();
        await using var connection = new MySqlConnection(connectionString);
        await using var command = new MySqlCommand("Department_List", connection) { CommandType = CommandType.StoredProcedure };
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            result.Add(new Department { DepartmentId = reader.GetInt32(0), DepartmentName = reader.GetString(1) });
        return result;
    }

    public async Task<List<Student>> SearchAsync(string search)
    {
        var result = new List<Student>();
        await using var connection = new MySqlConnection(connectionString);
        await using var command = new MySqlCommand("Student_Search", connection) { CommandType = CommandType.StoredProcedure };
        command.Parameters.Add("p_Search", MySqlDbType.VarChar, 120).Value = search.Trim();
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync()) result.Add(ReadStudent(reader));
        return result;
    }

    public async Task SaveAsync(Student student)
    {
        await using var connection = new MySqlConnection(connectionString);
        await using var command = new MySqlCommand(student.StudentId == 0 ? "Student_Add" : "Student_Update", connection) { CommandType = CommandType.StoredProcedure };
        if (student.StudentId != 0) command.Parameters.Add("p_StudentId", MySqlDbType.Int32).Value = student.StudentId;
        AddStudentParameters(command, student);
        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var connection = new MySqlConnection(connectionString);
        await using var command = new MySqlCommand("Student_Delete", connection) { CommandType = CommandType.StoredProcedure };
        command.Parameters.Add("p_StudentId", MySqlDbType.Int32).Value = id;
        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    private static void AddStudentParameters(MySqlCommand command, Student s)
    {
        command.Parameters.Add("p_FirstName", MySqlDbType.VarChar, 60).Value = s.FirstName.Trim();
        command.Parameters.Add("p_LastName", MySqlDbType.VarChar, 60).Value = s.LastName.Trim();
        command.Parameters.Add("p_Email", MySqlDbType.VarChar, 150).Value = s.Email.Trim();
        command.Parameters.Add("p_Phone", MySqlDbType.VarChar, 30).Value = s.Phone.Trim();
        command.Parameters.Add("p_DateOfBirth", MySqlDbType.Date).Value = s.DateOfBirth.Date;
        command.Parameters.Add("p_DepartmentId", MySqlDbType.Int32).Value = s.DepartmentId;
        command.Parameters.Add("p_EnrollmentDate", MySqlDbType.Date).Value = s.EnrollmentDate.Date;
    }

    private static Student ReadStudent(MySqlDataReader r) => new()
    {
        StudentId = r.GetInt32(r.GetOrdinal("StudentId")),
        FirstName = r.GetString(r.GetOrdinal("FirstName")),
        LastName = r.GetString(r.GetOrdinal("LastName")),
        Email = r.GetString(r.GetOrdinal("Email")),
        Phone = r.IsDBNull(r.GetOrdinal("Phone")) ? "" : r.GetString(r.GetOrdinal("Phone")),
        DateOfBirth = r.GetDateTime(r.GetOrdinal("DateOfBirth")),
        DepartmentId = r.GetInt32(r.GetOrdinal("DepartmentId")),
        DepartmentName = r.GetString(r.GetOrdinal("DepartmentName")),
        EnrollmentDate = r.GetDateTime(r.GetOrdinal("EnrollmentDate"))
    };
}
