using DemoDeck.Helpers;

namespace DemoDeck.Tests.Helpers
{
    public class WebDeviceHelperTests
    {
        [Fact]
        public void CreateScript_KeepsNamesFromBreakingOutOfTheirText()
        {
            string script = WebDeviceHelper.CreateScript("\"; alert(1); \"", "Headset \\ 'CHOSEN'");

            Assert.DoesNotContain("\"; alert(1)", script);
            Assert.Contains("\\u0022; alert(1); \\u0022", script);
            Assert.Contains("Headset \\\\ \\u0027CHOSEN\\u0027", script);
        }
    }
}
