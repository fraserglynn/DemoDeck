using DemoDeck.Helpers;
using DemoDeck.Models;
using DemoDeck.Resources;
using DemoDeck.Services;
using DemoDeck.Stores;
using DemoDeck.ViewModels.Sections;
using System.IO;
using System.Windows.Input;

namespace DemoDeck.ViewModels
{
    public class ScreenEditorViewModel : BaseViewModel
    {
        private readonly DeckStore _deckStore;
        private readonly IDeckFileService _deckFileService;
        private readonly IDialogService _dialogService;
        private readonly ISectionViewModelFactory _sectionFactory;
        private readonly EditHistory _history;
        private bool _isRecordingPaused;

        public event EventHandler? Closed;

        public string ScreenId { get; }
        public bool IsSaved { get; private set; }
        public Screen? NextScreen { get; private set; }
        public List<UnsavedScreen> NewScreens { get; }
        public bool IsSettingsRequested { get; private set; }
        public List<Option<SectionType>> SectionTypes { get; } = CreateSectionTypes();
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

        public SectionViewModel Root
        {
            get => _root;
            private set
            {
                _root = value;
                _root.Parent = null;
                OnPropertyChanged(nameof(Root));
            }
        }
        private SectionViewModel _root;

        public ContentSectionViewModel? SelectedSection
        {
            get => Get<ContentSectionViewModel?>(null);
            private set
            {
                Set(value);
                OnPropertyChanged(nameof(SelectedType));
            }
        }

        public SectionType SelectedType
        {
            get => SelectedSection?.Content.Type ?? SectionType.Empty;
            set
            {
                if (SelectedSection != null && value != SelectedType)
                {
                    SelectedSection.Content = _sectionFactory.CreateContent(value);
                    OnPropertyChanged(nameof(SelectedType));
                }
            }
        }

        public bool IsChanged => _history.IsChanged;
        public bool CanUndo => _history.CanUndo;
        public bool CanRedo => _history.CanRedo;

        public ICommand AddScreen => new RelayCommand(OpenNewScreen);
        public ICommand ResetLayout => new RelayCommand(ResetSizes);
        public ICommand OpenSettings => new RelayCommand(LeaveForSettings);
        public ICommand Undo => new RelayCommand(UndoChange);
        public ICommand Redo => new RelayCommand(RedoChange);
        public ICommand Save => new RelayCommand(SaveScreen);
        public ICommand Cancel => new RelayCommand(CancelChanges);

        public ScreenEditorViewModel(Screen screen, List<UnsavedScreen> newScreens, DeckStore deckStore, IDeckFileService deckFileService, IDialogService dialogService, ISectionViewModelFactory sectionFactory)
        {
            _deckStore = deckStore;
            _deckFileService = deckFileService;
            _dialogService = dialogService;
            _sectionFactory = sectionFactory;
            NewScreens = newScreens;

            ScreenId = screen.Id;
            foreach (Screen existing in deckStore.Deck.Screens.Concat(newScreens.Select(s => s.Screen)))
            {
                Screens.Add(new ScreenOptionViewModel(existing.Id, existing.Title));
            }

            _isRecordingPaused = true;
            Title = screen.Title;
            UnsavedScreen? newScreen = GetNewScreen(screen.Id);
            _root = newScreen == null ? _sectionFactory.Create(screen.Root, this) : _sectionFactory.Create(screen.Root, this, newScreen.Markdown);
            _isRecordingPaused = false;

            _history = new EditHistory(CreateState());
            Select(_root.GetContentSections().First());
        }

        public void Select(ContentSectionViewModel section)
        {
            if (SelectedSection != null)
            {
                SelectedSection.IsSelected = false;
            }
            SelectedSection = section;
            section.IsSelected = true;
        }

        public void Split(ContentSectionViewModel section, SplitDirection direction)
        {
            SplitSectionViewModel? parent = section.Parent;
            SectionViewModel added = _sectionFactory.Create(new EmptySection(), this);
            SplitSectionViewModel split = new SplitSectionViewModel(direction, 0.5, section, added, this);

            Replace(parent, section, split);
            Select(added.GetContentSections().First());
            RecordChange();
        }

        public void Remove(ContentSectionViewModel section)
        {
            SplitSectionViewModel? parent = section.Parent;
            if (parent == null)
            {
                Select(section);
                SelectedType = SectionType.Empty;
                return;
            }

            SectionViewModel remaining = parent.First == section ? parent.Second : parent.First;
            Replace(parent.Parent, parent, remaining);
            Select(remaining.GetContentSections().First());
            RecordChange();
        }

        public void RecordChange(string? change = null)
        {
            if (_isRecordingPaused)
            {
                return;
            }

            _history.Record(CreateState(), change);
            NotifyHistoryChanged();
        }

        public bool CanDiscard()
        {
            if (NewScreens.Count > 0)
            {
                return _dialogService.Confirm(Strings.DiscardNewScreens);
            }
            return IsChanged == false || _dialogService.Confirm(Strings.DiscardChanges);
        }

        private void ResetSizes()
        {
            if (Root is SplitSectionViewModel split)
            {
                split.ResetLayout();
                RecordChange();
            }
        }

        private void SwitchTo(string screenId)
        {
            if (CanLeaveScreen())
            {
                Close(GetNewScreen(screenId)?.Screen ?? _deckStore.Deck.Screens.First(s => s.Id == screenId));
            }
        }

        private void OpenNewScreen()
        {
            if (CanLeaveScreen())
            {
                Screen screen = new Screen { Id = IdHelper.Create(), Title = Strings.NewScreenTitle };
                NewScreens.Add(new UnsavedScreen { Screen = screen });
                Close(screen);
            }
        }

        private void LeaveForSettings()
        {
            bool hasNewScreens = NewScreens.Count > 0;
            if ((IsChanged == false && hasNewScreens == false) || SaveOrDiscard(hasNewScreens ? Strings.SaveNewScreensBeforeLeaving : Strings.SaveBeforeLeaving))
            {
                IsSettingsRequested = true;
                Close(null);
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

        private UnsavedScreen? GetNewScreen(string screenId)
        {
            return NewScreens.FirstOrDefault(s => s.Screen.Id == screenId);
        }

        private void KeepNewScreen()
        {
            UnsavedScreen? newScreen = GetNewScreen(ScreenId);
            if (newScreen != null)
            {
                newScreen.Screen = CreateScreen();
                newScreen.Markdown = GetMarkdown();
            }
        }

        private Screen CreateScreen()
        {
            string title = Title.Trim();
            return new Screen { Id = ScreenId, Title = title.Length > 0 ? title : Strings.NewScreenTitle, Root = Root.ToModel() };
        }

        private bool SaveOrDiscard(string message)
        {
            bool? shouldSave = _dialogService.AskToSave(message);
            if (shouldSave == true)
            {
                return SaveDeck();
            }
            return shouldSave == false;
        }

        private void Close(Screen? nextScreen)
        {
            NextScreen = nextScreen;
            Closed?.Invoke(this, EventArgs.Empty);
        }

        private void Replace(SplitSectionViewModel? parent, SectionViewModel current, SectionViewModel replacement)
        {
            if (parent == null)
            {
                Root = replacement;
            }
            else
            {
                parent.Replace(current, replacement);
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
            EditState state = new EditState { Title = Title, Root = Root.ToModel(), Markdown = GetMarkdown() };
            return JsonHelper.Serialize(state);
        }

        private void RestoreState()
        {
            EditState state = JsonHelper.Deserialize<EditState>(_history.Current);

            _isRecordingPaused = true;
            Title = state.Title;
            Root = _sectionFactory.Create(state.Root, this, state.Markdown);
            Select(Root.GetContentSections().First());
            _isRecordingPaused = false;

            NotifyHistoryChanged();
        }

        private Dictionary<string, string> GetMarkdown()
        {
            Dictionary<string, string> markdown = new Dictionary<string, string>();
            foreach (ContentSectionViewModel section in Root.GetContentSections())
            {
                if (section.Content is MarkdownContentViewModel content)
                {
                    markdown[content.File] = content.Text;
                }
            }
            return markdown;
        }

        private void NotifyHistoryChanged()
        {
            OnPropertyChanged(nameof(CanUndo));
            OnPropertyChanged(nameof(CanRedo));
        }

        private void SaveScreen()
        {
            if (SaveDeck())
            {
                Close(null);
            }
        }

        private bool SaveDeck()
        {
            Deck deck = JsonHelper.Clone(_deckStore.Deck);
            int index = deck.Screens.FindIndex(s => s.Id == ScreenId);
            if (index >= 0)
            {
                deck.Screens[index] = CreateScreen();
            }
            KeepNewScreen();
            deck.Screens.AddRange(NewScreens.Select(s => s.Screen));

            try
            {
                foreach (KeyValuePair<string, string> markdown in GetMarkdown().Concat(NewScreens.SelectMany(s => s.Markdown)))
                {
                    _deckFileService.WriteMarkdown(markdown.Key, markdown.Value);
                }
                _deckFileService.Save(deck);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                _dialogService.ShowError(string.Format(Strings.SaveFailed, exception.Message));
                return false;
            }

            _deckStore.Deck = deck;
            NewScreens.Clear();
            IsSaved = true;
            return true;
        }

        private void CancelChanges()
        {
            if (CanDiscard())
            {
                Close(null);
            }
        }

        private static List<Option<SectionType>> CreateSectionTypes()
        {
            return new List<Option<SectionType>>
            {
                new Option<SectionType>(SectionType.Empty, Strings.TypeEmpty),
                new Option<SectionType>(SectionType.Markdown, Strings.TypeMarkdown),
                new Option<SectionType>(SectionType.Web, Strings.TypeWeb),
                new Option<SectionType>(SectionType.Image, Strings.TypeImage),
                new Option<SectionType>(SectionType.Video, Strings.TypeVideo)
            };
        }
    }
}
