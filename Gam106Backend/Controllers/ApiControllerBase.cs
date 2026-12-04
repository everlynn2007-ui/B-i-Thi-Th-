using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace Gam106Backend.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected int CurrentId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
    protected string CurrentRole => User.FindFirstValue(ClaimTypes.Role) ?? "";
}
