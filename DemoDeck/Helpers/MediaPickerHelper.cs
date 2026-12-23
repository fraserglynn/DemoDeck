using DemoDeck.Services;
using System.IO;

namespace DemoDeck.Helpers
{
    public static class MediaPickerHelper
    {
        public static string? Pick(string filter, IDialogService dialogService, IDeckFileService deckFileService)
        {
            string? path = dialogService.PickFile(filter);
            if (path == null)
            {
                return null;
            }

            try
            {
                return deckFileService.ImportMedia(path);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                dialogService.ShowError(exception.Message);
                return null;
            }
        }
    }
}
