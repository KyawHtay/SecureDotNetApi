using Api.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InputValidationController : ControllerBase
    {
        [HttpGet("check")]
        public IActionResult Validate([FromQuery] string value)
        {
            // Allowed special characters: @, #, $
            bool isValid = ValidationHelpers.IsValidInput(value, "@#$");

            return Ok(new
            {
                input = value,
                isValid,
                message = isValid
                    ? "✅ Input is valid (letters, digits, @, #, $ allowed)."
                    : "❌ Invalid input (only letters, digits, @, #, $ allowed)."
            });
        }
    }
}
