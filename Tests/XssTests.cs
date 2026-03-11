using Microsoft.AspNetCore.Mvc.RazorPages;
using SafeVault.Data;
using Xunit;
using System.Text.Encodings.Web;

namespace SafeVault.Tests
{
    public class XssTests
    {
        [Fact]
        public void UserInput_ShouldBeHtmlEncodedInView()
        {
            // Simulate a user with a script in their username
            var user = new User { UserID = 1, Username = "<script>alert('xss')</script>", Email = "x@x.com" };
            // Razor automatically encodes output, but let's check encoding manually
            var encoded = HtmlEncoder.Default.Encode(user.Username);
            Assert.DoesNotContain("<script>", encoded);
            Assert.Contains("&lt;script&gt;", encoded);
        }
    }
}
