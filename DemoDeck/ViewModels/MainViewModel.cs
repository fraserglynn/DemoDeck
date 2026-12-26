using DemoDeck.Helpers;
using DemoDeck.Models;
using DemoDeck.Resources;
using DemoDeck.Services;
using DemoDeck.Stores;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows.Input;

namespace DemoDeck.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly DeckStore _deckStore;
        private readonly IDeckFileService _deckFileService;
        private readonly IDialogService _dialogService;
        private readonly IKioskService _kioskService;
        private readonly INavigationService _navigationService;
        private readonly ISectionViewModelFactory _sectionFactory;
        private readonly IThemeService _themeService;
        private readonly IUpdateService _updateService;
        private bool _isInstallingUpdate;

        public event EventHandler? CloseRequested;

        // Screens stay here once opened, so their web pages are exactly as they were left.
        public ObservableCollection<ScreenViewModel> OpenScreens { get; } = new ObservableCollection<ScreenViewModel>();

        public ScreenEditorViewModel? Editor
        {
            get => Get<ScreenEditorViewModel?>(null);
            private set
            {
                Set(value);
                OnModeChanged();
            }
        }

        public SettingsViewModel? Settings
        {
            get => Get<SettingsViewModel?>(null);
            private set
            {
                Set(value);
                OnModeChanged();
            }
        }

        public bool IsPresenting => Editor == null && Settings == null;
        public bool IsHomeButtonVisible => IsPresenting && _navigationService.CurrentScreenId != _deckStore.Deck.HomeScreenId;
        public HomeButtonPosition HomeButtonPosition => _deckStore.Deck.Theme.HomeButtonPosition;

        public ICommand GoHome => new RelayCommand(_navigationService.GoHome);
        public ICommand Exit => new RelayCommand(RequestClose);

        public MainViewModel(DeckStore deckStore, IDeckFileService deckFileService, IDialogService dialogService, IKioskService kioskService, INavigationService navigationService, ISectionViewModelFactory sectionFactory, IThemeService themeService, IUpdateService updateService)
        {
            _deckStore = deckStore;
            _deckFileService = deckFileService;
            _dialogService = dialogService;
            _kioskService = kioskService;
            _navigationService = navigationService;
            _sectionFactory = sectionFactory;
            _themeService = themeService;
            _updateService = updateService;

            _navigationService.CurrentScreenChanged += NavigationService_CurrentScreenChanged;
            _kioskService.ShortcutPressed += KioskService_ShortcutPressed;
        }

        public void Start()
        {
            _themeService.Apply(_deckStore.Deck.Theme);
            _navigationService.GoHome();
            _kioskService.Lock();
        }

        public bool CanClose()
        {
            return _isInstallingUpdate || ((Editor == null || Editor.CanDiscard()) && (Settings == null || Settings.CanDiscard()));
        }

        private void KioskService_ShortcutPressed(object? sender, KioskShortcut shortcut)
        {
            switch (shortcut)
            {
                case KioskShortcut.Edit:
                    ToggleEditor();
                    break;
                case KioskShortcut.Exit:
                    RequestClose();
                    break;
            }
        }

        private void RequestClose()
        {
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }

        private void ToggleEditor()
        {
            if (Editor != null)
            {
                Editor.Cancel.Execute(null);
            }
            else if (Settings == null)
            {
                OpenEditor(GetScreen(_navigationService.CurrentScreenId), new List<UnsavedScreen>());
            }
        }

        private void OpenSettings()
        {
            SettingsViewModel settings = new SettingsViewModel(_deckStore, _deckFileService, _dialogService, _updateService);
            settings.Closed += Settings_Closed;
            settings.Updates.ReadyToInstall += Updates_ReadyToInstall;
            Settings = settings;
        }

        private Screen GetScreen(string screenId)
        {
            return _deckStore.Deck.Screens.First(s => s.Id == screenId);
        }

        private void OpenEditor(Screen screen, List<UnsavedScreen> newScreens)
        {
            ScreenEditorViewModel editor = new ScreenEditorViewModel(screen, newScreens, _deckStore, _deckFileService, _dialogService, _sectionFactory);
            editor.Closed += Editor_Closed;
            Editor = editor;
        }

        private void Editor_Closed(object? sender, EventArgs e)
        {
            ScreenEditorViewModel? editor = Editor;
            Editor = null;

            if (editor?.IsSaved == true)
            {
                CloseScreens(s => s.Id == editor.ScreenId);
                _navigationService.GoTo(editor.ScreenId);
            }
            if (editor?.NextScreen != null)
            {
                _navigationService.GoTo(editor.NextScreen.Id);
                OpenEditor(editor.NextScreen, editor.NewScreens);
            }
            else if (editor?.IsSettingsRequested == true)
            {
                OpenSettings();
            }
        }

        private void Settings_Closed(object? sender, EventArgs e)
        {
            string? screenToEdit = Settings?.ScreenToEdit;
            Settings?.Updates.Cancel();

            _themeService.Apply(_deckStore.Deck.Theme);
            CloseScreens(s => _deckStore.Deck.Screens.Any(screen => screen.Id == s.Id) == false);
            if (_deckStore.Deck.Screens.Any(s => s.Id == _navigationService.CurrentScreenId) == false)
            {
                _navigationService.GoHome();
            }

            Settings = null;

            if (screenToEdit != null)
            {
                _navigationService.GoTo(screenToEdit);
            }
            OpenEditor(GetScreen(_navigationService.CurrentScreenId), new List<UnsavedScreen>());
        }

        private void Updates_ReadyToInstall(object? sender, EventArgs e)
        {
            if (CanClose() == false)
            {
                return;
            }

            try
            {
                _updateService.Install();
            }
            catch (Exception exception) when (exception is Win32Exception or IOException)
            {
                _dialogService.ShowError(string.Format(Strings.UpdateInstallFailed, exception.Message));
                return;
            }

            _isInstallingUpdate = true;
            RequestClose();
        }

        private void NavigationService_CurrentScreenChanged(object? sender, EventArgs e)
        {
            string screenId = _navigationService.CurrentScreenId;
            if (OpenScreens.Any(s => s.Id == screenId) == false)
            {
                Screen screen = GetScreen(screenId);
                OpenScreens.Add(new ScreenViewModel(screenId, _sectionFactory.Create(screen.Root, null)));
            }

            foreach (ScreenViewModel screen in OpenScreens)
            {
                screen.IsActive = screen.Id == screenId;
            }
            OnPropertyChanged(nameof(IsHomeButtonVisible));
        }

        private void CloseScreens(Func<ScreenViewModel, bool> shouldClose)
        {
            foreach (ScreenViewModel screen in OpenScreens.Where(shouldClose).ToList())
            {
                OpenScreens.Remove(screen);
            }
        }

        private void OnModeChanged()
        {
            if (IsPresenting)
            {
                _kioskService.Lock();
            }
            else
            {
                _kioskService.Unlock();
            }

            OnPropertyChanged(nameof(IsPresenting));
            OnPropertyChanged(nameof(IsHomeButtonVisible));
            OnPropertyChanged(nameof(HomeButtonPosition));
        }
    }
}
