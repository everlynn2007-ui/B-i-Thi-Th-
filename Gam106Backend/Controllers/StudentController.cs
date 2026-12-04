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
        var student = await db.Students
            .Include(s => s.Classroom)
            .ThenInclude(c => c.Teacher)
            .FirstOrDefaultAsync(s => s.Id == CurrentId);
        if (student is null) return Unauthorized();

        return Ok(new
        {
            classroom = new { student.Classroom.Code, student.Classroom.Name },
            teacher = new { student.Classroom.Teacher.Code, student.Classroom.Teacher.FullName, student.Classroom.Teacher.Email }
        });
    }

    [HttpGet("classmates")]
    public async Task<IActionResult> GetClassmates()
    {
        var me = await db.Students.FirstOrDefaultAsync(s => s.Id == CurrentId);
        if (me is null) return Unauthorized();

        var classmates = await db.Students
            .Where(s => s.ClassroomId == me.ClassroomId && s.Id != CurrentId)
            .OrderBy(s => s.Code)
            .Select(s => new { s.Code, s.FullName })
            .ToListAsync();
        return Ok(classmates);
    }
}
