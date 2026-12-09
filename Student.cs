namespace StudentRecords;

public class Student
{
    private string _name = string.Empty;
    private int _grade;

    public int Id { get; private set; }

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name cannot be blank.");
            _name = value.Trim();
        }
    }

    public int Grade
    {
        get => _grade;
        set
        {
            if (value < 0 || value > 100)
                throw new ArgumentOutOfRangeException(nameof(value), "Grade must be 0 to 100.");
            _grade = value;
        }
    }

    public Student() { }

    public Student(int id, string name, int grade)
    {
        Id = id;
        Name = name;
        Grade = grade;
    }
}