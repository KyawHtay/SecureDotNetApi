using Api.Helpers;
using NUnit.Framework;

namespace Api.Tests
{
    public class XssGuardsTests
    {
        [Test]
        public void IsValidXssInput_DetectsScript()
        {
            Assert.False(XssGuards.IsValidXssInput("<script>alert(1)</script>"));
        }

        [Test]
        public void SanitizeHtml_AllowsBasicTags()
        {
            var input = "<b>Bold</b><script>alert(1)</script>";
            var sanitized = XssGuards.SanitizeHtml(input);
            Assert.That(sanitized, Does.Contain("<b>Bold</b>"));
            Assert.That(sanitized, Does.Not.Contain("<script"));
        }
    }
}
