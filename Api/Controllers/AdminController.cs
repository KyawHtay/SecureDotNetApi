using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    [Authorize(Policy = "RequireAdmin")]
    [HttpGet("dashboard")]
    public IActionResult Dashboard() => Ok(new { message = "Admin dashboard visible." });

    [Authorize(Policy = "EmailVerified")]
    [HttpGet("verified-only")]
    public IActionResult VerifiedOnly() => Ok(new { message = "Email-verified users can see this." });
}
