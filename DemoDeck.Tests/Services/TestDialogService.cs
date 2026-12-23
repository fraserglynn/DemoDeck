using DemoDeck.Services;

namespace DemoDeck.Tests.Services
{
    public class TestDialogService : IDialogService
    {
        public string? FileToPick { get; set; }
        public bool ConfirmAnswer { get; set; } = true;
        public bool? SaveAnswer { get; set; } = true;
        public int AskToSaveCount { get; private set; }
        public int ConfirmCount { get; private set; }
        public List<string> Errors { get; } = new List<string>();

        public string? PickFile(string filter)
        {
            return FileToPick;
        }

        public bool Confirm(string message)
        {
            ConfirmCount++;
            return ConfirmAnswer;
        }

        public bool? AskToSave(string message)
        {
            AskToSaveCount++;
            return SaveAnswer;
        }

        public void ShowError(string message)
        {
            Errors.Add(message);
        }
    }
}
