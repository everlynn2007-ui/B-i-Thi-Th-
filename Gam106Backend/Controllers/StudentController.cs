using Gam106Backend.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gam106Backend.Controllers;

[Route("api/student")]
[Authorize(Roles = "Student")]
public class StudentController(AppDbContext db) : ApiControllerBase
{
    [HttpGet("class")]
    public async Task<IActionResult> GetClass()
    {
        var student = await db.Student
            .Include(s => s.Classroom)
            .ThenInclude(c => c.Teacher)
            .FirstOrDefaultAsync(s => s.StudentId == CurrentId);
        if (student is null) return Unauthorized();

        return Ok(new
        {
            classroom = new { code = student.Classroom.ClassCode, name = student.Classroom.ClassName },
            teacher = new { code = student.Classroom.Teacher.MSGV, student.Classroom.Teacher.FullName, student.Classroom.Teacher.Email }
        });
    }

    [HttpGet("classmates")]
    public async Task<IActionResult> GetClassmates()
    {
        var me = await db.Student.FirstOrDefaultAsync(s => s.StudentId == CurrentId);
        if (me is null) return Unauthorized();

        var classmates = await db.Student
            .Where(s => s.ClassId == me.ClassId && s.StudentId != CurrentId)
            .OrderBy(s => s.MSSV)
            .Select(s => new { code = s.MSSV, s.FullName })
            .ToListAsync();
        return Ok(classmates);
    }
}
