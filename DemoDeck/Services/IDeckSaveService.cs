using DemoDeck.Models;

namespace DemoDeck.Services
{
    /// <summary>
    /// Saves changes to the deck.
    /// </summary>
    public interface IDeckSaveService
    {
        /// <summary>
        /// Applies changes to a copy of the deck and saves it. If that fails, shows an error, keeps the deck as it was and returns false.
        /// </summary>
        bool Save(Action<Deck> applyChanges);

        /// <summary>
        /// Saves new and changed screens along with their Markdown. If that fails, shows an error, keeps the deck as it was and returns false.
        /// </summary>
        bool SaveScreens(IReadOnlyCollection<ScreenDraft> screens);

        /// <summary>
        /// Deletes media and Markdown that the saved deck has stopped using.
        /// </summary>
        Task RemoveUnusedFilesAsync();
    }
}
