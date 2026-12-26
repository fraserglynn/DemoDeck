using DemoDeck.Helpers;
using DemoDeck.Resources;
using DemoDeck.Services;
using System.Windows.Input;

namespace DemoDeck.ViewModels
{
    public abstract class EditModeViewModel : BaseViewModel
    {
        private readonly IDialogService _dialogService;

        public event EventHandler? Closed;

        protected abstract bool HasUnsavedChanges { get; }
        protected virtual string DiscardMessage => Strings.DiscardChanges;

        public ICommand Save => new RelayCommand(() => SaveAndClose());
        public ICommand Cancel => new RelayCommand(CancelChanges);

        protected EditModeViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService;
        }

        public bool CanDiscard()
        {
            return HasUnsavedChanges == false || _dialogService.Confirm(DiscardMessage);
        }

        protected abstract bool SaveChanges();

        protected bool SaveAndClose()
        {
            if (SaveChanges())
            {
                Close();
                return true;
            }
            return false;
        }

        protected void Close()
        {
            Closed?.Invoke(this, EventArgs.Empty);
        }

        private void CancelChanges()
        {
            if (CanDiscard())
            {
                Close();
            }
        }
    }
}
