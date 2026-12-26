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
        private readonly IDeckSaveService _deckSaveService;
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

        public EditModeViewModel? EditMode
        {
            get => Get<EditModeViewModel?>(null);
            private set
            {
                Set(value);
                OnModeChanged();
            }
        }

        public ScreenEditorViewModel? Editor => EditMode as ScreenEditorViewModel;
        public SettingsViewModel? Settings => EditMode as SettingsViewModel;
        public bool IsPresenting => EditMode == null;
        public bool IsHomeButtonVisible => IsPresenting && _navigationService.CurrentScreenId != _deckStore.Deck.HomeScreenId;
        public HomeButtonPosition HomeButtonPosition => _deckStore.Deck.Theme.HomeButtonPosition;

        public ICommand GoHome => new RelayCommand(_navigationService.GoHome);
        public ICommand Exit => new RelayCommand(RequestClose);

        public MainViewModel(DeckStore deckStore, IDeckSaveService deckSaveService, IDialogService dialogService, IKioskService kioskService, INavigationService navigationService, ISectionViewModelFactory sectionFactory, IThemeService themeService, IUpdateService updateService)
        {
            _deckStore = deckStore;
            _deckSaveService = deckSaveService;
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

        public async Task CheckForUpdateAsync()
        {
            if (_updateService.CanUpdate == false)
            {
                return;
            }

            // Says nothing if the check fails, because there may be no internet connection.
            UpdateViewModel updates = new UpdateViewModel(_updateService);
            await updates.CheckAsync();

            if (updates.IsUpdateAvailable && IsPresenting && _dialogService.Confirm(string.Format(Strings.UpdateAsk, updates.NewVersion)))
            {
                OpenSettings(updates);
                await updates.UpdateAsync();
            }
        }

        public bool CanClose()
        {
            return _isInstallingUpdate || EditMode == null || EditMode.CanDiscard();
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
            else if (IsPresenting)
            {
                OpenEditor(GetScreen(_navigationService.CurrentScreenId), new List<ScreenDraft>());
            }
        }

        private void OpenSettings(UpdateViewModel updates)
        {
            SettingsViewModel settings = new SettingsViewModel(_deckStore, _deckSaveService, _dialogService, updates);
            settings.Closed += Settings_Closed;
            updates.ReadyToInstall += Updates_ReadyToInstall;
            EditMode = settings;
        }

        private Screen GetScreen(string screenId)
        {
            return _deckStore.Deck.Screens.First(s => s.Id == screenId);
        }

        private void OpenEditor(Screen screen, List<ScreenDraft> newScreens)
        {
            ScreenEditorViewModel editor = new ScreenEditorViewModel(screen, newScreens, _deckStore, _deckSaveService, _dialogService, _sectionFactory);
            editor.Closed += Editor_Closed;
            EditMode = editor;
        }

        private void Editor_Closed(object? sender, EventArgs e)
        {
            ScreenEditorViewModel? editor = Editor;
            EditMode = null;

            if (editor?.IsSaved == true)
            {
                CloseScreens(s => s.Id == editor.ScreenId);
                _navigationService.GoTo(editor.ScreenId);
            }
            if (editor?.NextScreen != null)
            {
                _navigationService.GoTo(editor.NextScreen.Id);
                OpenEditor(editor.NextScreen, editor.NewScreens);
                return;
            }

            // Not done between screens, because new screens that aren't saved yet use files too.
            _deckSaveService.RemoveUnusedFilesAsync();
            if (editor?.IsSettingsRequested == true)
            {
                OpenSettings(new UpdateViewModel(_updateService));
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

            EditMode = null;
            _deckSaveService.RemoveUnusedFilesAsync();

            if (screenToEdit != null)
            {
                _navigationService.GoTo(screenToEdit);
            }
            OpenEditor(GetScreen(_navigationService.CurrentScreenId), new List<ScreenDraft>());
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
