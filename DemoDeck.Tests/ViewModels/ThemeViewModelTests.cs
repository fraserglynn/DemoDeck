using DemoDeck.Models;
using DemoDeck.ViewModels;

namespace DemoDeck.Tests.ViewModels
{
    public class ThemeViewModelTests
    {
        [Fact]
        public void ToModel_KeepsEveryValue()
        {
            DeckTheme theme = CreateTheme();

            Assert.Equivalent(theme, new ThemeViewModel(theme).ToModel(), true);
        }

        [Fact]
        public void Changing_LeavesTheOriginalThemeAlone()
        {
            DeckTheme theme = CreateTheme();
            ThemeViewModel viewModel = new ThemeViewModel(theme);

            viewModel.Accent.Value = "#000000";
            viewModel.TextSize = 60;

            Assert.Equivalent(CreateTheme(), theme, true);
            Assert.Equal("#000000", viewModel.ToModel().Accent);
            Assert.Equal(60, viewModel.ToModel().TextSize);
        }

        [Fact]
        public void Reset_ShowsTheDefaults()
        {
            ThemeViewModel viewModel = new ThemeViewModel(CreateTheme());
            List<string?> themeChanges = new List<string?>();
            List<string?> colourChanges = new List<string?>();
            viewModel.PropertyChanged += (_, e) => themeChanges.Add(e.PropertyName);
            viewModel.Accent.PropertyChanged += (_, e) => colourChanges.Add(e.PropertyName);

            viewModel.Reset.Execute(null);

            Assert.Equivalent(new DeckTheme(), viewModel.ToModel(), true);
            Assert.Contains(string.Empty, themeChanges);
            Assert.Contains(nameof(ThemeColourViewModel.Value), colourChanges);
        }

        [Fact]
        public void Options_IncludeValuesThisMachineDoesNotOffer()
        {
            ThemeViewModel viewModel = new ThemeViewModel(CreateTheme());

            Assert.Contains("Missing Font", viewModel.Fonts);
            Assert.Contains(33, viewModel.TextSizes);
        }

        [Fact]
        public void IsValid_ChecksEveryColour()
        {
            ThemeViewModel viewModel = new ThemeViewModel(new DeckTheme());
            Assert.Equal(5, viewModel.Colours.Count);

            foreach (ThemeColourViewModel colour in viewModel.Colours)
            {
                string value = colour.Value;
                colour.Value = "purple-ish";
                Assert.False(viewModel.IsValid);
                colour.Value = value;
                Assert.True(viewModel.IsValid);
            }
        }

        private static DeckTheme CreateTheme()
        {
            return new DeckTheme
            {
                Background = "#111111",
                SectionBackground = "#222222",
                Text = "#333333",
                Accent = "#444444",
                AccentText = "#555555",
                FontFamily = "Missing Font",
                TextSize = 33,
                SectionGap = 4,
                SectionCornerRadius = 6,
                HomeButtonPosition = HomeButtonPosition.TopRight
            };
        }
    }
}
