using Microsoft.Data.SqlClient;

namespace StudentRecords;

public class StudentRepository
{
    private readonly string _connectionString;

    public StudentRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void Add(Student s)
    {
        const string sql = "INSERT INTO Students (Name, Grade) VALUES (@name, @grade)";
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@name", s.Name);
        cmd.Parameters.AddWithValue("@grade", s.Grade);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public List<Student> GetAll()
    {
        var list = new List<Student>();
        const string sql = "SELECT Id, Name, Grade FROM Students ORDER BY Name";
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(new Student(reader.GetInt32(0), reader.GetString(1), reader.GetInt32(2)));
        return list;
    }

    public bool Update(Student s)
    {
        const string sql = "UPDATE Students SET Name=@name, Grade=@grade WHERE Id=@id";
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@name", s.Name);
        cmd.Parameters.AddWithValue("@grade", s.Grade);
        cmd.Parameters.AddWithValue("@id", s.Id);
        conn.Open();
        return cmd.ExecuteNonQuery() == 1;
    }

    public bool Delete(int id)
    {
        const string sql = "DELETE FROM Students WHERE Id=@id";
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        conn.Open();
        return cmd.ExecuteNonQuery() == 1;
    }
}