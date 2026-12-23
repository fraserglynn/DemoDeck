using DemoDeck.Helpers;
using DemoDeck.Models;
using System.Windows;
using System.Windows.Media;

namespace DemoDeck.Services
{
    public class ThemeService : IThemeService
    {
        public void Apply(DeckTheme theme)
        {
            DeckTheme defaults = new DeckTheme();
            ResourceDictionary resources = Application.Current.Resources;

            resources[ThemeKeys.Background] = ColourHelper.CreateBrush(theme.Background, defaults.Background);
            resources[ThemeKeys.SectionBackground] = ColourHelper.CreateBrush(theme.SectionBackground, defaults.SectionBackground);
            resources[ThemeKeys.Text] = ColourHelper.CreateBrush(theme.Text, defaults.Text);
            resources[ThemeKeys.Accent] = ColourHelper.CreateBrush(theme.Accent, defaults.Accent);
            resources[ThemeKeys.AccentText] = ColourHelper.CreateBrush(theme.AccentText, defaults.AccentText);
            resources[ThemeKeys.FontFamily] = new FontFamily($"{theme.FontFamily}, {defaults.FontFamily}");

            double textSize = Math.Clamp(theme.TextSize, 8, 120);
            resources[ThemeKeys.TextSize] = textSize;
            resources[ThemeKeys.ButtonTextSize] = textSize * 1.4;
        }
    }
}
