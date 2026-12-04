using Gam106Backend.Data;
using Gam106Backend.Models;
using Gam106Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gam106Backend.Controllers;

[Route("api/teacher")]
[Authorize(Roles = "Teacher")]
public class TeacherController(AppDbContext db) : ApiControllerBase
{
    private Task<Classroom?> OwnedClass(int id) =>
        db.Class.FirstOrDefaultAsync(c => c.ClassId == id && c.TeacherId == CurrentId);

    private Task<Student?> OwnedStudent(int id) =>
        db.Student.FirstOrDefaultAsync(s => s.StudentId == id && s.Classroom.TeacherId == CurrentId);

    [HttpGet("classes")]
    public async Task<IActionResult> GetClasses()
    {
        var classes = await db.Class
            .Where(c => c.TeacherId == CurrentId)
            .Select(c => new { id = c.ClassId, code = c.ClassCode, name = c.ClassName, studentCount = c.Students.Count })
            .ToListAsync();
        return Ok(classes);
    }

    [HttpPost("classes")]
    public async Task<IActionResult> CreateClass(CreateClassRequest request)
    {
        if (await db.Class.AnyAsync(c => c.ClassCode == request.Code)) return BadRequest(new { message = "Mã lớp đã tồn tại" });

        var classroom = new Classroom { ClassCode = request.Code, ClassName = request.Name, TeacherId = CurrentId };
        db.Class.Add(classroom);
        await db.SaveChangesAsync();
        return StatusCode(201, new { id = classroom.ClassId, code = classroom.ClassCode, name = classroom.ClassName });
    }

    [HttpPut("classes/{id:int}/name")]
    public async Task<IActionResult> UpdateClassName(int id, UpdateClassNameRequest request)
    {
        var classroom = await OwnedClass(id);
        if (classroom is null) return NotFound(new { message = "Không tìm thấy lớp" });

        classroom.ClassName = request.Name;
        await db.SaveChangesAsync();
        return Ok(new { id = classroom.ClassId, code = classroom.ClassCode, name = classroom.ClassName });
    }

    [HttpDelete("classes/{id:int}")]
    public async Task<IActionResult> DeleteClass(int id)
    {
        var classroom = await OwnedClass(id);
        if (classroom is null) return NotFound(new { message = "Không tìm thấy lớp" });
        if (await db.Student.AnyAsync(s => s.ClassId == id)) return BadRequest(new { message = "Lớp còn sinh viên, không thể xóa" });

        db.Class.Remove(classroom);
        await db.SaveChangesAsync();
        return Ok(new { message = "Xóa lớp thành công" });
    }

    [HttpGet("classes/{id:int}/students")]
    public async Task<IActionResult> GetStudents(int id, [FromQuery] string? search)
    {
        var classroom = await OwnedClass(id);
        if (classroom is null) return NotFound(new { message = "Không tìm thấy lớp" });

        var students = await db.Student.Where(s => s.ClassId == id).ToListAsync();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            students = students.Where(s =>
                s.MSSV.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                s.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        return Ok(students.Select(s => new { id = s.StudentId, code = s.MSSV, s.FullName, s.DateOfBirth, s.Email }));
    }

    [HttpPost("classes/{id:int}/students")]
    public async Task<IActionResult> AddStudent(int id, CreateStudentRequest request)
    {
        var classroom = await OwnedClass(id);
        if (classroom is null) return NotFound(new { message = "Không tìm thấy lớp" });
        if (await db.Student.AnyAsync(s => s.MSSV == request.Code)) return BadRequest(new { message = "MSSV đã tồn tại" });

        var student = new Student
        {
            MSSV = request.Code,
            FullName = request.FullName,
            DateOfBirth = request.DateOfBirth,
            Email = request.Email,
            PasswordHash = PasswordHasher.Hash("Abc@123"),
            ClassId = id
        };
        db.Student.Add(student);
        await db.SaveChangesAsync();
        return StatusCode(201, new { id = student.StudentId, code = student.MSSV, student.FullName, student.Email });
    }

    [HttpPut("students/{id:int}")]
    public async Task<IActionResult> UpdateStudent(int id, UpdateStudentRequest request)
    {
        var student = await OwnedStudent(id);
        if (student is null) return NotFound(new { message = "Không tìm thấy sinh viên" });

        student.FullName = request.FullName;
        student.DateOfBirth = request.DateOfBirth;
        student.Email = request.Email;
        await db.SaveChangesAsync();
        return Ok(new { id = student.StudentId, code = student.MSSV, student.FullName, student.DateOfBirth, student.Email });
    }

    [HttpPatch("students/{id:int}/class")]
    public async Task<IActionResult> MoveStudent(int id, MoveStudentRequest request)
    {
        var student = await OwnedStudent(id);
        if (student is null) return NotFound(new { message = "Không tìm thấy sinh viên" });
        if (await OwnedClass(request.TargetClassId) is null) return BadRequest(new { message = "Lớp đích không hợp lệ" });
        if (student.ClassId == request.TargetClassId) return BadRequest(new { message = "Sinh viên đã thuộc lớp này" });

        student.ClassId = request.TargetClassId;
        await db.SaveChangesAsync();
        return Ok(new { message = "Chuyển lớp thành công", id = student.StudentId, classroomId = student.ClassId });
    }

    [HttpDelete("students/{id:int}")]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        var student = await OwnedStudent(id);
        if (student is null) return NotFound(new { message = "Không tìm thấy sinh viên" });

        db.Student.Remove(student);
        await db.SaveChangesAsync();
        return Ok(new { message = "Xóa sinh viên thành công" });
    }

    [HttpPost("students/{id:int}/reset-password")]
    public async Task<IActionResult> ResetPassword(int id)
    {
        var student = await OwnedStudent(id);
        if (student is null) return NotFound(new { message = "Không tìm thấy sinh viên" });

        student.PasswordHash = PasswordHasher.Hash("Abc@123");
        await db.SaveChangesAsync();
        return Ok(new { message = "Đặt lại mật khẩu thành Abc@123" });
    }
}
