using DemoDeck.Models;

namespace DemoDeck.Services
{
    /// <summary>
    /// Applies the deck's colours and font to the app.
    /// </summary>
    public interface IThemeService
    {
        /// <summary>
        /// Applies a theme straight away.
        /// </summary>
        void Apply(DeckTheme theme);
    }
}
