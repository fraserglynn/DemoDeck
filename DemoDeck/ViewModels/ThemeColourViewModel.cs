using DemoDeck.Helpers;
using System.Windows.Media;

namespace DemoDeck.ViewModels
{
    public class ThemeColourViewModel : BaseViewModel
    {
        public string Name { get; }

        public string Value
        {
            get => Get(string.Empty);
            set
            {
                Set(value);
                OnPropertyChanged(nameof(IsValid));
                OnPropertyChanged(nameof(Brush));
            }
        }

        public bool IsValid => ColourHelper.Parse(Value) != null;
        public Brush Brush => ColourHelper.CreateBrush(Value, "#00FFFFFF");

        public ThemeColourViewModel(string name, string value)
        {
            Name = name;
            Value = value;
        }
    }
}
