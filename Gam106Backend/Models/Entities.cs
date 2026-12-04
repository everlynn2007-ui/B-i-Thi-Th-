using System.ComponentModel.DataAnnotations;

namespace Gam106Backend.Models;

public class Teacher
{
    public int TeacherId { get; set; }
    [MaxLength(10)] public string MSGV { get; set; } = "";
    [MaxLength(100)] public string FullName { get; set; } = "";
    [MaxLength(100)] public string Email { get; set; } = "";
    [MaxLength(255)] public string PasswordHash { get; set; } = "";
    public List<Classroom> Classes { get; set; } = [];
}

public class Classroom
{
    public int ClassId { get; set; }
    [MaxLength(20)] public string ClassCode { get; set; } = "";
    [MaxLength(100)] public string ClassName { get; set; } = "";
    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;
    public List<Student> Students { get; set; } = [];
}

public class Student
{
    public int StudentId { get; set; }
    [MaxLength(10)] public string MSSV { get; set; } = "";
    [MaxLength(100)] public string FullName { get; set; } = "";
    public DateOnly DateOfBirth { get; set; }
    [MaxLength(100)] public string Email { get; set; } = "";
    [MaxLength(255)] public string PasswordHash { get; set; } = "";
    public int ClassId { get; set; }
    public Classroom Classroom { get; set; } = null!;
}
