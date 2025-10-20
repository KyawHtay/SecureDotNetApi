namespace Api.Models
{
    public sealed class LoginRequest
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
    }

    public sealed class LoginResponse
    {
        public required bool Success { get; set; }
        public string? Message { get; set; }
        // Add JWT/token properties here if you issue tokens
    }
}
