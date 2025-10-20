using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IConfiguration _config;

    public AuthController(UserManager<ApplicationUser> userManager,
                          SignInManager<ApplicationUser> signInManager,
                          IConfiguration config)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _config = config;
    }

    public record RegisterRequest(string Email, string Password, string? UserName);
    public record LoginRequest(string Email, string Password);
    public record TokenResponse(string AccessToken, DateTime ExpiresUtc);

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
            return BadRequest("Email and password are required.");

        var user = new ApplicationUser
        {
            Email = req.Email,
            UserName = string.IsNullOrWhiteSpace(req.UserName) ? req.Email : req.UserName,
            EmailConfirmed = false // set true if you skip email confirmation for dev
        };

        var result = await _userManager.CreateAsync(user, req.Password);
        if (!result.Succeeded) return BadRequest(result.Errors);

        // Assign default role
        await _userManager.AddToRoleAsync(user, "User");

        return CreatedAtAction(nameof(Register), new { id = user.Id }, new { user.Id, user.Email });
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login(LoginRequest req)
    {
        var user = await _userManager.FindByEmailAsync(req.Email);
        if (user is null) return Unauthorized("Invalid credentials.");

        var passOk = await _userManager.CheckPasswordAsync(user, req.Password);
        if (!passOk) return Unauthorized("Invalid credentials.");

        var token = await GenerateJwtAsync(user);
        return Ok(token);
    }

    private async Task<TokenResponse> GenerateJwtAsync(ApplicationUser user)
    {
        var jwt = _config.GetSection("Jwt");
        var signingKey = _config["Jwt:SigningKey"]!;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));

        var roles = await _userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new("email_verified", user.EmailConfirmed ? "true" : "false"),
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var expires = DateTime.UtcNow.AddMinutes(int.Parse(jwt["AccessTokenMinutes"] ?? "15"));

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expires,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );

        var serialized = new JwtSecurityTokenHandler().WriteToken(token);
        return new TokenResponse(serialized, expires);
    }
}
