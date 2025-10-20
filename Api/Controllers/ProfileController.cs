using Microsoft.AspNetCore.Mvc;
using Api.Models;
using Api.Helpers;
using Api.Repositories;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfileController : ControllerBase
    {
        private readonly UserRepository _repo;
        public ProfileController(UserRepository repo) => _repo = repo;

        [HttpGet("{userId:int}")]
        public async Task<ActionResult<UserProfileDto>> Get(int userId, CancellationToken ct)
        {
            var profile = await _repo.GetProfileAsync(userId, ct);
            if (profile is null) return NotFound();

            // Encode potentially unsafe properties before returning to HTML views (if you render them server-side).
            // For pure JSON API, return raw; consumers must encode on display.
            return Ok(profile);
        }

        [HttpPost("{userId:int}")]
        public async Task<IActionResult> Update(int userId, [FromBody] UpdateProfileRequest req, CancellationToken ct)
        {
            if (req is null) return BadRequest("Payload required.");

            // DisplayName: plain text — validate (letters/digits plus spaces and some symbols)
            var display = req.DisplayName?.Trim() ?? string.Empty;
            if (display.Length > 200 || !ValidationHelpers.IsValidInput(display.Replace(" ", ""), "._-@+"))
                return BadRequest("Invalid display name.");

            // Bio: allow limited HTML -> sanitize
            var safeBio = XssGuards.SanitizeHtml(req.Bio);

            var affected = await _repo.UpdateProfileAsync(userId, display, safeBio, ct);
            return affected > 0 ? NoContent() : NotFound();
        }
    }
}
