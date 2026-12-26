using DemoDeck.Helpers;

namespace DemoDeck.Tests.Helpers
{
    public class ReleaseNotesHelperTests
    {
        [Theory]
        [InlineData("## New\r\n\r\n- One **bold** thing\r\n- Two", "New\n\n•  One bold thing\n•  Two")]
        [InlineData("- See [the guide](https://example.com)", "•  See the guide")]
        [InlineData("- Fix \\*.zip \\& \\_name", "•  Fix *.zip & _name")]
        [InlineData(null, "")]
        public void ToPlainText_RemovesFormatting(string? markdown, string expected)
        {
            Assert.Equal(expected, ReleaseNotesHelper.ToPlainText(markdown));
        }
    }
}
