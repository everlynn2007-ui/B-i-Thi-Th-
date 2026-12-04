using System.ComponentModel.DataAnnotations;

namespace Gam106Backend.Models;

public record LoginRequest([Required] string Code, [Required] string Password);

public record ChangePasswordRequest([Required] string CurrentPassword, [Required] string NewPassword);

public record CreateClassRequest([Required] string Code, [Required] string Name);

public record UpdateClassNameRequest([Required] string Name);

public record CreateStudentRequest(
    [Required] string Code,
    [Required] string FullName,
    DateOnly DateOfBirth,
    [Required] string Email);

public record UpdateStudentRequest(
    [Required] string FullName,
    DateOnly DateOfBirth,
    [Required] string Email);

public record MoveStudentRequest(int TargetClassId);
