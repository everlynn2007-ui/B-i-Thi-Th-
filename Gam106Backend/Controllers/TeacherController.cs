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
        db.Classrooms.FirstOrDefaultAsync(c => c.Id == id && c.TeacherId == CurrentId);

    private Task<Student?> OwnedStudent(int id) =>
        db.Students.FirstOrDefaultAsync(s => s.Id == id && s.Classroom.TeacherId == CurrentId);

    [HttpGet("classes")]
    public async Task<IActionResult> GetClasses()
    {
        var classes = await db.Classrooms
            .Where(c => c.TeacherId == CurrentId)
            .Select(c => new { c.Id, c.Code, c.Name, studentCount = c.Students.Count })
            .ToListAsync();
        return Ok(classes);
    }

    [HttpPost("classes")]
    public async Task<IActionResult> CreateClass(CreateClassRequest request)
    {
        if (await db.Classrooms.AnyAsync(c => c.Code == request.Code)) return BadRequest(new { message = "Mã lớp đã tồn tại" });

        var classroom = new Classroom { Code = request.Code, Name = request.Name, TeacherId = CurrentId };
        db.Classrooms.Add(classroom);
        await db.SaveChangesAsync();
        return StatusCode(201, new { classroom.Id, classroom.Code, classroom.Name });
    }

    [HttpPut("classes/{id:int}/name")]
    public async Task<IActionResult> UpdateClassName(int id, UpdateClassNameRequest request)
    {
        var classroom = await OwnedClass(id);
        if (classroom is null) return NotFound(new { message = "Không tìm thấy lớp" });

        classroom.Name = request.Name;
        await db.SaveChangesAsync();
        return Ok(new { classroom.Id, classroom.Code, classroom.Name });
    }

    [HttpDelete("classes/{id:int}")]
    public async Task<IActionResult> DeleteClass(int id)
    {
        var classroom = await OwnedClass(id);
        if (classroom is null) return NotFound(new { message = "Không tìm thấy lớp" });
        if (await db.Students.AnyAsync(s => s.ClassroomId == id)) return BadRequest(new { message = "Lớp còn sinh viên, không thể xóa" });

        db.Classrooms.Remove(classroom);
        await db.SaveChangesAsync();
        return Ok(new { message = "Xóa lớp thành công" });
    }

    [HttpGet("classes/{id:int}/students")]
    public async Task<IActionResult> GetStudents(int id, [FromQuery] string? search)
    {
        var classroom = await OwnedClass(id);
        if (classroom is null) return NotFound(new { message = "Không tìm thấy lớp" });

        var students = await db.Students.Where(s => s.ClassroomId == id).ToListAsync();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            students = students.Where(s =>
                s.Code.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                s.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        return Ok(students.Select(s => new { s.Id, s.Code, s.FullName, s.DateOfBirth, s.Email }));
    }

    [HttpPost("classes/{id:int}/students")]
    public async Task<IActionResult> AddStudent(int id, CreateStudentRequest request)
    {
        var classroom = await OwnedClass(id);
        if (classroom is null) return NotFound(new { message = "Không tìm thấy lớp" });
        if (await db.Students.AnyAsync(s => s.Code == request.Code)) return BadRequest(new { message = "MSSV đã tồn tại" });

        var student = new Student
        {
            Code = request.Code,
            FullName = request.FullName,
            DateOfBirth = request.DateOfBirth,
            Email = request.Email,
            PasswordHash = PasswordHasher.Hash("Abc@123"),
            ClassroomId = id
        };
        db.Students.Add(student);
        await db.SaveChangesAsync();
        return StatusCode(201, new { student.Id, student.Code, student.FullName, student.Email });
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
        return Ok(new { student.Id, student.Code, student.FullName, student.DateOfBirth, student.Email });
    }

    [HttpPatch("students/{id:int}/class")]
    public async Task<IActionResult> MoveStudent(int id, MoveStudentRequest request)
    {
        var student = await OwnedStudent(id);
        if (student is null) return NotFound(new { message = "Không tìm thấy sinh viên" });
        if (await OwnedClass(request.TargetClassId) is null) return BadRequest(new { message = "Lớp đích không hợp lệ" });

        student.ClassroomId = request.TargetClassId;
        await db.SaveChangesAsync();
        return Ok(new { message = "Chuyển lớp thành công", student.Id, classroomId = student.ClassroomId });
    }

    [HttpDelete("students/{id:int}")]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        var student = await OwnedStudent(id);
        if (student is null) return NotFound(new { message = "Không tìm thấy sinh viên" });

        db.Students.Remove(student);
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
