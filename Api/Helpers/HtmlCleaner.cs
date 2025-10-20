// dotnet add package Ganss.HtmlSanitizer
using Ganss.Xss;

public static class HtmlCleaner
{
    private static readonly HtmlSanitizer Sanitizer;

    static HtmlCleaner()
    {
        Sanitizer = new HtmlSanitizer();
        Sanitizer.AllowedTags.Clear();
        Sanitizer.AllowedTags.Add("b");
        Sanitizer.AllowedTags.Add("i");
        Sanitizer.AllowedTags.Add("u");
        Sanitizer.AllowedTags.Add("strong");
        Sanitizer.AllowedTags.Add("em");
        Sanitizer.AllowedTags.Add("a");

        Sanitizer.AllowedAttributes.Clear();
        Sanitizer.AllowedAttributes.Add("href");
        Sanitizer.AllowedSchemes.Add("http");
        Sanitizer.AllowedSchemes.Add("https");

        // Prevent target=_blank tabnabbing unless you add rel attributes
        Sanitizer.AllowedAttributes.Add("rel");
    }

    public static string Sanitize(string? html) => html is null ? string.Empty : Sanitizer.Sanitize(html);
}
