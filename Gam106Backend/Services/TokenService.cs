using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Gam106Backend.Models;
using Microsoft.IdentityModel.Tokens;

namespace Gam106Backend.Services;

public class TokenService(IConfiguration config)
{
    public const string CookieName = "gam106_token";

    public string Create(Teacher teacher) => Create(teacher.TeacherId, "Teacher", teacher.MSGV, teacher.FullName);

    public string Create(Student student) => Create(student.StudentId, "Student", student.MSSV, student.FullName);

    private string Create(int id, string role, string code, string fullName)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, id.ToString()),
            new Claim(ClaimTypes.Role, role),
            new Claim(ClaimTypes.Name, fullName),
            new Claim("code", code)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(12),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
