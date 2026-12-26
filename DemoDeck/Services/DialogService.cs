using DemoDeck.Resources;
using Microsoft.Win32;
using System.Windows;

namespace DemoDeck.Services
{
    public class DialogService : IDialogService
    {
        public string? PickFile(string filter)
        {
            OpenFileDialog dialog = new OpenFileDialog { Filter = filter };
            if (dialog.ShowDialog() == true)
            {
                return dialog.FileName;
            }
            return null;
        }

        public bool Confirm(string message)
        {
            // Without an owner, it could open behind the main window, which stays on top.
            return MessageBox.Show(Application.Current.MainWindow, message, Strings.AppName, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
        }

        public bool? AskToSave(string message)
        {
            switch (MessageBox.Show(message, Strings.AppName, MessageBoxButton.YesNoCancel, MessageBoxImage.Question))
            {
                case MessageBoxResult.Yes:
                    return true;
                case MessageBoxResult.No:
                    return false;
                default:
                    return null;
            }
        }

        public void ShowError(string message)
        {
            MessageBox.Show(message, Strings.AppName, MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
