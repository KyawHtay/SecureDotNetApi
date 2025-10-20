using Api.Helpers;
using NUnit.Framework;

namespace Api.Tests
{
    public class ValidationHelpersTests
    {
        [TestCase("JohnDoe123", true)]
        [TestCase("User.Name", true)]
        [TestCase("User-Name_+@domain", true)]
        [TestCase("Bad Value!", false)]
        [TestCase("", false)]
        public void IsValidInput_Behaves(string input, bool expected)
        {
            var result = ValidationHelpers.IsValidInput(input.Replace(" ", ""), "._-@+");
            Assert.That(result, Is.EqualTo(expected));
        }
    }
}
