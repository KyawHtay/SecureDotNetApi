using Ganss.HtmlSanitizer;
using System;

namespace Api.Helpers
{
    public static class XssGuards
    {
        private static readonly HtmlSanitizer Sanitizer;

        static XssGuards()
        {
            Sanitizer = new HtmlSanitizer();
            Sanitizer.AllowedTags.Clear();
            Sanitizer.AllowedTags.Add("b"); Sanitizer.AllowedTags.Add("i");
            Sanitizer.AllowedTags.Add("u"); Sanitizer.AllowedTags.Add("strong");
            Sanitizer.AllowedTags.Add("em"); Sanitizer.AllowedTags.Add("a");

            Sanitizer.AllowedAttributes.Clear();
            Sanitizer.AllowedAttributes.Add("href");
            Sanitizer.AllowedSchemes.Add("http"); Sanitizer.AllowedSchemes.Add("https");
            Sanitizer.AllowedAttributes.Add("rel");
        }

        /// <summary>Return false if obvious XSS markers are present (advisory only).</summary>
        public static bool IsValidXssInput(string? input)
        {
            if (string.IsNullOrEmpty(input)) return true;
            ReadOnlySpan<char> s = input.AsSpan();
            return !(Contains(s,"<script") || Contains(s,"<iframe") || Contains(s,"javascript:")
                     || Contains(s,"onerror=") || Contains(s,"onload="));
        }

        public static string SanitizeHtml(string? html) => html is null ? string.Empty : Sanitizer.Sanitize(html);

        private static bool Contains(ReadOnlySpan<char> hay, string needle)
            => hay.IndexOf(needle.AsSpan(), StringComparison.OrdinalIgnoreCase) >= 0;
    }
}
