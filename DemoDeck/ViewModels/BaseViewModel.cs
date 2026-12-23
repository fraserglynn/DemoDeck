using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DemoDeck.ViewModels
{
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        private readonly Dictionary<string, object?> _properties = new Dictionary<string, object?>();

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void Set(object? value, [CallerMemberName] string propertyName = "")
        {
            if (_properties.TryGetValue(propertyName, out object? current) && Equals(current, value))
            {
                return;
            }

            _properties[propertyName] = value;
            OnPropertyChanged(propertyName);
        }

        protected T Get<T>(T defaultValue, [CallerMemberName] string propertyName = "")
        {
            if (_properties.TryGetValue(propertyName, out object? value) && value is T typedValue)
            {
                return typedValue;
            }
            return defaultValue;
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
