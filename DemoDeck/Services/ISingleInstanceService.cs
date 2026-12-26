namespace DemoDeck.Services
{
    /// <summary>
    /// Makes sure only one copy of DemoDeck is open at a time.
    /// </summary>
    public interface ISingleInstanceService
    {
        /// <summary>
        /// Raised on a background thread when someone tries to open another copy.
        /// </summary>
        event EventHandler? OpenedAgain;

        /// <summary>
        /// Returns false if another copy is open, after telling it. Waits up to the timeout in milliseconds, in case the other copy is closing.
        /// </summary>
        bool TryStart(int timeout);
    }
}
