namespace DemoDeck.Services
{
    /// <summary>
    /// Moves between the deck's screens.
    /// </summary>
    public interface INavigationService
    {
        event EventHandler? CurrentScreenChanged;

        string CurrentScreenId { get; }

        /// <summary>
        /// Goes to a screen, or does nothing if it doesn't exist.
        /// </summary>
        void GoTo(string screenId);

        /// <summary>
        /// Goes to the home screen.
        /// </summary>
        void GoHome();
    }
}
