using DemoDeck.Models;
using DemoDeck.Services;
using System.IO;

namespace DemoDeck.ViewModels.Sections
{
    public abstract class SectionContentViewModel : BaseViewModel
    {
        public abstract SectionType Type { get; }
        public virtual bool CanBeTile => true;
        public virtual bool CanHaveColour => true;

        public bool IsImporting
        {
            get => Get(false);
            private set => Set(value);
        }

        public abstract Section ToModel();

        protected async Task<string?> PickMediaAsync(string filter, IDialogService dialogService, IDeckFileService deckFileService)
        {
            string? path = dialogService.PickFile(filter);
            if (path == null)
            {
                return null;
            }

            IsImporting = true;
            try
            {
                return await deckFileService.ImportMediaAsync(path);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                dialogService.ShowError(exception.Message);
                return null;
            }
            finally
            {
                IsImporting = false;
            }
        }
    }
}
