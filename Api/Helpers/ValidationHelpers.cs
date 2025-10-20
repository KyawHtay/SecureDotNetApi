using System.Linq;

namespace Api.Helpers
{
    public static class ValidationHelpers
    {
        /// <summary>Whitelist validator. Only letters/digits plus allowed specials.</summary>
        public static bool IsValidInput(string? input, string allowedSpecialCharacters = "")
        {
            if (string.IsNullOrEmpty(input)) return false;

            var validCharacters = allowedSpecialCharacters.ToHashSet();
            return input.All(c => char.IsLetterOrDigit(c) || validCharacters.Contains(c));
        }
    }
}
