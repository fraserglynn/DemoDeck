using DemoDeck.Helpers;
using System.Windows.Media;

namespace DemoDeck.ViewModels
{
    public class ThemeColourViewModel : BaseViewModel
    {
        private readonly Func<string> _getValue;
        private readonly Action<string> _setValue;

        public string Name { get; }

        public string Value
        {
            get => _getValue();
            set
            {
                _setValue(value);
                Refresh();
            }
        }

        public bool IsValid => ColourHelper.Parse(Value) != null;
        public Brush Brush => ColourHelper.CreateBrush(Value, "#00FFFFFF");

        public ThemeColourViewModel(string name, Func<string> getValue, Action<string> setValue)
        {
            _getValue = getValue;
            _setValue = setValue;
            Name = name;
        }

        public void Refresh()
        {
            OnPropertyChanged(nameof(Value));
            OnPropertyChanged(nameof(IsValid));
            OnPropertyChanged(nameof(Brush));
        }
    }
}
