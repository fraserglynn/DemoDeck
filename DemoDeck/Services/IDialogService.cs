namespace DemoDeck.Services
{
    /// <summary>
    /// Shows messages and file pickers.
    /// </summary>
    public interface IDialogService
    {
        /// <summary>
        /// Asks for a file, returning null if none is chosen.
        /// </summary>
        string? PickFile(string filter);

        /// <summary>
        /// Asks a yes or no question.
        /// </summary>
        bool Confirm(string message);

        /// <summary>
        /// Asks whether to save changes, returning null if the person wants to go back.
        /// </summary>
        bool? AskToSave(string message);

        /// <summary>
        /// Shows an error.
        /// </summary>
        void ShowError(string message);
    }
}
