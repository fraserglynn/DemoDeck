using DemoDeck.Helpers;

namespace DemoDeck.Tests.Helpers
{
    public class WebAddressHelperTests
    {
        [Theory]
        [InlineData("example.com", "https://example.com/")]
        [InlineData(" http://localhost:5000/demo ", "http://localhost:5000/demo")]
        [InlineData("", null)]
        [InlineData("file:///C:/Windows", null)]
        [InlineData("not a site", null)]
        [InlineData("about:blank", null)]
        [InlineData("blob:https://example.com/1234", null)]
        public void Parse_ReturnsWebAddressesOnly(string address, string? expected)
        {
            Assert.Equal(expected, WebAddressHelper.Parse(address)?.AbsoluteUri);
        }

        [Theory]
        [InlineData("https://example.com/page", true)]
        [InlineData("https://www.example.com/", true)]
        [InlineData("https://login.partner.com/", true)]
        [InlineData("https://notexample.com/", false)]
        [InlineData("https://example.com.evil.com/", false)]
        [InlineData("file:///C:/Windows", false)]
        public void IsAllowed_LimitsToListedSites(string address, bool expected)
        {
            Assert.Equal(expected, WebAddressHelper.IsAllowed(address, "example.com", new[] { "partner.com" }));
        }

        [Fact]
        public void IsAllowed_AllowsEverythingWithoutAList()
        {
            Assert.True(WebAddressHelper.IsAllowed("https://anywhere.com/", "example.com", Array.Empty<string>()));
        }
    }
}
