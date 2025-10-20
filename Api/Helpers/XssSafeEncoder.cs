using System.Text.Encodings.Web;

namespace Api.Helpers
{
    public static class XssSafeEncoder
    {
        private static readonly HtmlEncoder Html = HtmlEncoder.Default;
        public static string Encode(string? raw) => raw is null ? string.Empty : Html.Encode(raw);
    }
}
