using Gam106Backend.Models;
using Gam106Backend.Services;

namespace Gam106Backend.Data;

public static class DbInitializer
{
    public static void Seed(AppDbContext db)
    {
        if (db.Teacher.Any()) return;

        var hash = PasswordHasher.Hash("Abc@123");

        var t1 = new Teacher { MSGV = "GV001", FullName = "Nguyễn Văn A", Email = "gva@gam106.edu.vn", PasswordHash = hash };
        var t2 = new Teacher { MSGV = "GV002", FullName = "Trần Thị B", Email = "ttb@gam106.edu.vn", PasswordHash = hash };

        var c1 = new Classroom { ClassCode = "LOP01", ClassName = "Lập trình Game 01", Teacher = t1 };
        var c2 = new Classroom { ClassCode = "LOP02", ClassName = "Lập trình Game 02", Teacher = t1 };
        var c3 = new Classroom { ClassCode = "LOP03", ClassName = "Backend Game 03", Teacher = t2 };

        var students = new[]
        {
            new Student { MSSV = "SV001", FullName = "Lê Văn C",  DateOfBirth = new DateOnly(2003, 1, 5),  Email = "sv001@gam106.edu.vn", PasswordHash = hash, Classroom = c1 },
            new Student { MSSV = "SV002", FullName = "Phạm Thị D", DateOfBirth = new DateOnly(2003, 2, 11), Email = "sv002@gam106.edu.vn", PasswordHash = hash, Classroom = c1 },
            new Student { MSSV = "SV003", FullName = "Hoàng Văn E",DateOfBirth = new DateOnly(2004, 3, 20), Email = "sv003@gam106.edu.vn", PasswordHash = hash, Classroom = c1 },
            new Student { MSSV = "SV004", FullName = "Đặng Thị F", DateOfBirth = new DateOnly(2003, 4, 2),  Email = "sv004@gam106.edu.vn", PasswordHash = hash, Classroom = c1 },
            new Student { MSSV = "SV005", FullName = "Bùi Văn G",  DateOfBirth = new DateOnly(2004, 5, 17), Email = "sv005@gam106.edu.vn", PasswordHash = hash, Classroom = c2 },
            new Student { MSSV = "SV006", FullName = "Vũ Thị H",   DateOfBirth = new DateOnly(2003, 6, 8),  Email = "sv006@gam106.edu.vn", PasswordHash = hash, Classroom = c2 },
            new Student { MSSV = "SV007", FullName = "Ngô Văn I",  DateOfBirth = new DateOnly(2005, 7, 30), Email = "sv007@gam106.edu.vn", PasswordHash = hash, Classroom = c2 },
            new Student { MSSV = "SV008", FullName = "Dương Thị K",DateOfBirth = new DateOnly(2003, 8, 14), Email = "sv008@gam106.edu.vn", PasswordHash = hash, Classroom = c3 },
            new Student { MSSV = "SV009", FullName = "Lý Văn L",   DateOfBirth = new DateOnly(2004, 9, 23), Email = "sv009@gam106.edu.vn", PasswordHash = hash, Classroom = c3 },
            new Student { MSSV = "SV010", FullName = "Trịnh Thị M",DateOfBirth = new DateOnly(2003, 10, 1), Email = "sv010@gam106.edu.vn", PasswordHash = hash, Classroom = c3 }
        };

        db.AddRange(t1, t2, c1, c2, c3);
        db.AddRange(students);
        db.SaveChanges();
    }
}
