using System.Windows.Input;

namespace DemoDeck.Helpers
{
    public class RelayCommand : ICommand
    {
        private readonly Action _action;

        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        public bool CanExecute(object? parameter) => true;

        public RelayCommand(Action action) => _action = action;

        public void Execute(object? parameter)
        {
            _action();
        }
    }
}
