using DemoDeck.Models;
using DemoDeck.Services;

namespace DemoDeck.Tests.Services
{
    public class TestThemeService : IThemeService
    {
        public DeckTheme? AppliedTheme { get; private set; }

        public void Apply(DeckTheme theme)
        {
            AppliedTheme = theme;
        }
    }
}
