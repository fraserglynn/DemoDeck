using DemoDeck.Helpers;
using DemoDeck.Models;
using DemoDeck.Resources;
using DemoDeck.Services;
using DemoDeck.Stores;
using System.Windows.Input;

namespace DemoDeck.ViewModels
{
    public class ScreenEditorViewModel : EditModeViewModel
    {
        private readonly DeckStore _deckStore;
        private readonly IDeckSaveService _deckSaveService;
        private readonly IDialogService _dialogService;
        private readonly Screen _screen;
        private readonly EditHistory _history;
        private bool _isRecordingPaused;

        public string ScreenId => _screen.Id;
        public bool IsSaved { get; private set; }
        public Screen? NextScreen { get; private set; }
        public List<ScreenDraft> NewScreens { get; }
        public bool IsSettingsRequested { get; private set; }
        public ScreenLayoutViewModel Layout { get; }
        public List<ScreenOptionViewModel> Screens { get; } = new List<ScreenOptionViewModel>();

        public string SelectedScreenId
        {
            get => ScreenId;
            set
            {
                if (value != ScreenId && Screens.Any(s => s.Id == value))
                {
                    SwitchTo(value);
                    OnPropertyChanged(nameof(SelectedScreenId));
                }
            }
        }

        public string Title
        {
            get => Get(string.Empty);
            set
            {
                Set(value);
                Screens.First(s => s.Id == ScreenId).Title = value;
                RecordChange(nameof(Title));
            }
        }

        public bool IsChanged => _history.IsChanged;
        public bool CanUndo => _history.CanUndo;
        public bool CanRedo => _history.CanRedo;

        protected override bool HasUnsavedChanges => HasNewScreens || IsChanged;
        protected override string DiscardMessage => HasNewScreens ? Strings.DiscardNewScreens : base.DiscardMessage;
        private bool HasNewScreens => NewScreens.Count > 0;

        public ICommand AddScreen => new RelayCommand(OpenNewScreen);
        public ICommand OpenSettings => new RelayCommand(LeaveForSettings);
        public ICommand Undo => new RelayCommand(UndoChange);
        public ICommand Redo => new RelayCommand(RedoChange);

        public ScreenEditorViewModel(Screen screen, List<ScreenDraft> newScreens, DeckStore deckStore, IDeckSaveService deckSaveService, IDialogService dialogService, ISectionViewModelFactory sectionFactory) : base(dialogService)
        {
            _deckStore = deckStore;
            _deckSaveService = deckSaveService;
            _dialogService = dialogService;
            _screen = screen;
            NewScreens = newScreens;

            foreach (Screen existing in deckStore.Deck.Screens.Concat(newScreens.Select(s => s.Screen)))
            {
                Screens.Add(new ScreenOptionViewModel(existing.Id, existing.Title));
            }

            Set(screen.Title, nameof(Title));
            Layout = new ScreenLayoutViewModel(GetNewScreen(screen.Id) ?? new ScreenDraft { Screen = screen }, sectionFactory);
            Layout.Changed += Layout_Changed;
            _history = new EditHistory(CreateState());
        }

        protected override bool SaveChanges()
        {
            KeepNewScreen();
            List<ScreenDraft> screens = NewScreens.ToList();
            if (GetNewScreen(ScreenId) == null)
            {
                screens.Add(CreateDraft(ScreenHelper.TidyTitle(Title)));
            }

            if (_deckSaveService.SaveScreens(screens) == false)
            {
                return false;
            }

            NewScreens.Clear();
            IsSaved = true;
            return true;
        }

        private void SwitchTo(string screenId)
        {
            if (CanLeaveScreen())
            {
                NextScreen = GetNewScreen(screenId)?.Screen ?? _deckStore.Deck.Screens.First(s => s.Id == screenId);
                Close();
            }
        }

        private void OpenNewScreen()
        {
            if (CanLeaveScreen())
            {
                NextScreen = ScreenHelper.Create(Strings.NewScreenTitle);
                NewScreens.Add(new ScreenDraft { Screen = NextScreen });
                Close();
            }
        }

        private void LeaveForSettings()
        {
            if (HasUnsavedChanges == false || SaveOrDiscard(HasNewScreens ? Strings.SaveNewScreensBeforeLeaving : Strings.SaveBeforeLeaving))
            {
                IsSettingsRequested = true;
                Close();
            }
        }

        // New screens are kept until something is saved, so that other screens can go to them straight away.
        private bool CanLeaveScreen()
        {
            if (GetNewScreen(ScreenId) != null)
            {
                KeepNewScreen();
                return true;
            }
            return IsChanged == false || SaveOrDiscard(Strings.SaveBeforeLeaving);
        }

        private bool SaveOrDiscard(string message)
        {
            bool? shouldSave = _dialogService.AskToSave(message);
            if (shouldSave == true)
            {
                return SaveChanges();
            }
            return shouldSave == false;
        }

        private ScreenDraft? GetNewScreen(string screenId)
        {
            return NewScreens.FirstOrDefault(s => s.Screen.Id == screenId);
        }

        private void KeepNewScreen()
        {
            int index = NewScreens.FindIndex(s => s.Screen.Id == ScreenId);
            if (index >= 0)
            {
                NewScreens[index] = CreateDraft(ScreenHelper.TidyTitle(Title));
            }
        }

        private ScreenDraft CreateDraft(string title)
        {
            Screen screen = JsonHelper.Clone(_screen);
            screen.Title = title;
            screen.Root = Layout.Root.ToModel();
            return new ScreenDraft { Screen = screen, Markdown = Layout.GetMarkdown() };
        }

        private void Layout_Changed(object? sender, string? change)
        {
            RecordChange(change);
        }

        private void RecordChange(string? change)
        {
            if (_isRecordingPaused == false)
            {
                _history.Record(CreateState(), change);
                NotifyHistoryChanged();
            }
        }

        private void UndoChange()
        {
            if (CanUndo)
            {
                _history.Undo();
                RestoreState();
            }
        }

        private void RedoChange()
        {
            if (CanRedo)
            {
                _history.Redo();
                RestoreState();
            }
        }

        private string CreateState()
        {
            return JsonHelper.Serialize(CreateDraft(Title));
        }

        private void RestoreState()
        {
            ScreenDraft state = JsonHelper.Deserialize<ScreenDraft>(_history.Current);

            _isRecordingPaused = true;
            Title = state.Screen.Title;
            Layout.Load(state);
            _isRecordingPaused = false;

            NotifyHistoryChanged();
        }

        private void NotifyHistoryChanged()
        {
            OnPropertyChanged(nameof(CanUndo));
            OnPropertyChanged(nameof(CanRedo));
        }
    }
}
