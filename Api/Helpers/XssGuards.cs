using System;

namespace Api.Helpers
{
    public static class XssGuards
    {
        public static bool IsValidXssInput(string? input)
        {
            if (string.IsNullOrEmpty(input)) return true;
            ReadOnlySpan<char> s = input.AsSpan();
            return !(Contains(s,"<script") || Contains(s,"<iframe") || Contains(s,"javascript:")
                     || Contains(s,"onerror=") || Contains(s,"onload="));
        }

        // Temporary: no sanitizer without the package. Always HTML-encode on output when rendering.
        public static string SanitizeHtml(string? html) => html ?? string.Empty;

        private static bool Contains(ReadOnlySpan<char> hay, string needle)
            => hay.IndexOf(needle.AsSpan(), StringComparison.OrdinalIgnoreCase) >= 0;
    }
}
