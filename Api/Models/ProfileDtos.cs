namespace Api.Models
{
    public sealed class UpdateProfileRequest
    {
        public string? DisplayName { get; set; }
        public string? Bio { get; set; } // may contain limited HTML; will be sanitized
    }
}
