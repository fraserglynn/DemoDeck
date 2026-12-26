using DemoDeck.Resources;

namespace DemoDeck.ViewModels.Sections
{
    public class CaptureDeviceViewModel : OptionalChoiceViewModel
    {
        private readonly Func<Task<List<string>>> _findDevices;
        private List<string>? _connected;

        public string Name { get; }
        public string AllowText { get; }

        public List<string> Devices
        {
            get => Get(new List<string>());
            private set => Set(value);
        }

        public string Hint
        {
            get
            {
                if (_connected == null)
                {
                    return string.Empty;
                }
                if (Value.Length > 0 && _connected.Contains(Value) == false)
                {
                    return Strings.DeviceNotConnected;
                }
                return _connected.Count == 0 ? Strings.DeviceNoneFound : string.Empty;
            }
        }

        public CaptureDeviceViewModel(string name, string allowText, string device, Func<Task<List<string>>> findDevices) : base(device)
        {
            _findDevices = findDevices;
            Name = name;
            AllowText = allowText;
            Devices = AddChosen(new List<string>());
            PropertyChanged += (_, e) => NotifyHintChanged(e.PropertyName);
        }

        public async Task LoadDevicesAsync()
        {
            _connected = await _findDevices();
            Devices = AddChosen(_connected);
            OnPropertyChanged(nameof(Hint));
        }

        // The list only keeps showing the chosen device if it's in there, connected or not.
        private List<string> AddChosen(List<string> devices)
        {
            if (Value.Length == 0 || devices.Contains(Value))
            {
                return devices;
            }
            return devices.Prepend(Value).ToList();
        }

        private void NotifyHintChanged(string? change)
        {
            if (change == nameof(Value))
            {
                OnPropertyChanged(nameof(Hint));
            }
        }
    }
}
