using Gam106Backend.Data;
using Gam106Backend.Models;
using Gam106Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gam106Backend.Controllers;

[Route("api/auth")]
public class AuthController(AppDbContext db, TokenService tokens) : ApiControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var teacher = await db.Teachers.SingleOrDefaultAsync(t => t.Code == request.Code);
        if (teacher is not null)
        {
            if (!PasswordHasher.Verify(request.Password, teacher.PasswordHash)) return Unauthorized(new { message = "Sai tài khoản hoặc mật khẩu" });
            return SignIn(tokens.Create(teacher), teacher.Id, teacher.Code, teacher.FullName, "Teacher");
        }

        var student = await db.Students.SingleOrDefaultAsync(s => s.Code == request.Code);
        if (student is not null)
        {
            if (!PasswordHasher.Verify(request.Password, student.PasswordHash)) return Unauthorized(new { message = "Sai tài khoản hoặc mật khẩu" });
            return SignIn(tokens.Create(student), student.Id, student.Code, student.FullName, "Student");
        }

        return Unauthorized(new { message = "Sai tài khoản hoặc mật khẩu" });
    }

    private IActionResult SignIn(string token, int id, string code, string fullName, string role)
    {
        Response.Cookies.Append(TokenService.CookieName, token, new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            Expires = DateTimeOffset.UtcNow.AddHours(12)
        });

        return Ok(new { message = "Đăng nhập thành công", user = new { id, code, fullName, role } });
    }

    [HttpPost("logout"), Authorize]
    public IActionResult Logout()
    {
        Response.Cookies.Delete(TokenService.CookieName, new CookieOptions { Path = "/", SameSite = SameSiteMode.Lax });
        return Ok(new { message = "Đăng xuất thành công" });
    }

    [HttpGet("me"), Authorize]
    public async Task<IActionResult> Me()
    {
        if (CurrentRole == "Teacher")
        {
            var teacher = await db.Teachers.FindAsync(CurrentId);
            if (teacher is null) return Unauthorized();
            return Ok(new { id = teacher.Id, code = teacher.Code, fullName = teacher.FullName, email = teacher.Email, role = "Teacher" });
        }

        var student = await db.Students.Include(s => s.Classroom).FirstOrDefaultAsync(s => s.Id == CurrentId);
        if (student is null) return Unauthorized();
        return Ok(new
        {
            id = student.Id,
            code = student.Code,
            fullName = student.FullName,
            dateOfBirth = student.DateOfBirth,
            email = student.Email,
            role = "Student",
            className = student.Classroom.Name
        });
    }

    [HttpPost("change-password"), Authorize]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
    {
        if (CurrentRole == "Teacher")
        {
            var teacher = await db.Teachers.FindAsync(CurrentId);
            if (teacher is null) return Unauthorized();
            if (!PasswordHasher.Verify(request.CurrentPassword, teacher.PasswordHash)) return BadRequest(new { message = "Mật khẩu hiện tại không đúng" });
            teacher.PasswordHash = PasswordHasher.Hash(request.NewPassword);
        }
        else
        {
            var student = await db.Students.FindAsync(CurrentId);
            if (student is null) return Unauthorized();
            if (!PasswordHasher.Verify(request.CurrentPassword, student.PasswordHash)) return BadRequest(new { message = "Mật khẩu hiện tại không đúng" });
            student.PasswordHash = PasswordHasher.Hash(request.NewPassword);
        }

        await db.SaveChangesAsync();
        return Ok(new { message = "Đổi mật khẩu thành công" });
    }
}
