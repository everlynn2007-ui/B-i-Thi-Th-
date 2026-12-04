namespace Gam106Backend.Models;

public class Teacher
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public List<Classroom> Classes { get; set; } = [];
}

public class Classroom
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;
    public List<Student> Students { get; set; } = [];
}

public class Student
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string FullName { get; set; } = "";
    public DateOnly DateOfBirth { get; set; }
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public int ClassroomId { get; set; }
    public Classroom Classroom { get; set; } = null!;
}
