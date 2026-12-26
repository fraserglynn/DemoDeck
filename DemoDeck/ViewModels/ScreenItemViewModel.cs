using DemoDeck.Helpers;
using DemoDeck.Models;
using System.Windows.Input;

namespace DemoDeck.ViewModels
{
    public class ScreenItemViewModel : BaseViewModel
    {
        private readonly SettingsViewModel _settings;
        private readonly Screen _screen;

        public string Id => _screen.Id;

        public string Title
        {
            get => Get(string.Empty);
            set => Set(value);
        }

        public bool IsHome
        {
            get => Get(false);
            set
            {
                Set(value);
                OnPropertyChanged(nameof(CanDelete));
            }
        }

        public bool CanDelete => IsHome == false;

        public ICommand Edit => new RelayCommand(() => _settings.EditScreen(this));
        public ICommand MakeHome => new RelayCommand(() => _settings.MakeHome(this));
        public ICommand Delete => new RelayCommand(() => _settings.DeleteScreen(this));

        public ScreenItemViewModel(Screen screen, bool isHome, SettingsViewModel settings)
        {
            _settings = settings;
            _screen = screen;
            Title = screen.Title;
            IsHome = isHome;
        }

        public Screen ToModel()
        {
            Screen screen = JsonHelper.Clone(_screen);
            screen.Title = ScreenHelper.TidyTitle(Title);
            return screen;
        }
    }
}
