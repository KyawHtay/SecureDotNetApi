using Microsoft.AspNetCore.Mvc;
using Api.Models;
using Api.Security;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _auth;
        public AuthController(AuthService auth) => _auth = auth;

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest req, CancellationToken ct)
        {
            if (req is null || string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrEmpty(req.Password))
                return BadRequest(new LoginResponse { Success = false, Message = "Username and password are required." });

            var ok = await _auth.LoginUserAsync(req.Username, req.Password, ct);
            return Ok(new LoginResponse
            {
                Success = ok,
                Message = ok ? "Login successful." : "Invalid credentials."
            });
        }
    }
}
