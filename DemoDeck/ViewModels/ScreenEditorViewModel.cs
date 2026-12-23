using DemoDeck.Helpers;
using DemoDeck.Models;
using DemoDeck.Resources;
using DemoDeck.Services;
using DemoDeck.Stores;
using DemoDeck.ViewModels.Sections;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Input;

namespace DemoDeck.ViewModels
{
    public class ScreenEditorViewModel : BaseViewModel
    {
        private static readonly Dictionary<string, string> _noMarkdown = new Dictionary<string, string>();

        private readonly DeckStore _deckStore;
        private readonly IDeckFileService _deckFileService;
        private readonly IDialogService _dialogService;
        private readonly ISectionViewModelFactory _sectionFactory;
        private readonly EditHistory _history;
        private List<Screen> _newScreens = new List<Screen>();
        private bool _isRecordingPaused;

        public event EventHandler? Closed;

        public string ScreenId { get; }
        public bool IsSaved { get; private set; }
        public Screen? NextScreen { get; private set; }
        public List<Option<SectionType>> SectionTypes { get; } = CreateSectionTypes();
        public ObservableCollection<ScreenOptionViewModel> Screens { get; } = new ObservableCollection<ScreenOptionViewModel>();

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
        public ICommand AddLinkedScreen => new RelayCommand(LinkNewScreen);
        public ICommand Undo => new RelayCommand(UndoChange);
        public ICommand Redo => new RelayCommand(RedoChange);
        public ICommand Save => new RelayCommand(SaveScreen);
        public ICommand Cancel => new RelayCommand(CancelChanges);

        public ScreenEditorViewModel(Screen screen, DeckStore deckStore, IDeckFileService deckFileService, IDialogService dialogService, ISectionViewModelFactory sectionFactory)
        {
            _deckStore = deckStore;
            _deckFileService = deckFileService;
            _dialogService = dialogService;
            _sectionFactory = sectionFactory;

            ScreenId = screen.Id;
            foreach (Screen existing in deckStore.Deck.Screens)
            {
                Screens.Add(new ScreenOptionViewModel(existing.Id, existing.Title));
            }
            if (Screens.Any(s => s.Id == screen.Id) == false)
            {
                Screens.Add(new ScreenOptionViewModel(screen.Id, screen.Title));
            }

            _isRecordingPaused = true;
            Title = screen.Title;
            _root = _sectionFactory.Create(screen.Root, this, _noMarkdown);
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
            SectionViewModel added = _sectionFactory.Create(new EmptySection(), this, _noMarkdown);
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
            return IsChanged == false || _dialogService.Confirm(Strings.DiscardChanges);
        }

        private void SwitchTo(string screenId)
        {
            // A screen added during this edit doesn't exist until the edit is saved, so discarding isn't an option.
            bool isNew = _newScreens.Any(s => s.Id == screenId);
            bool canLeave = isNew ? _dialogService.Confirm(Strings.SaveToOpenNewScreen) && SaveDeck() : SaveOrDiscard();
            if (canLeave)
            {
                Close(_deckStore.Deck.Screens.First(s => s.Id == screenId));
            }
        }

        private void OpenNewScreen()
        {
            if (SaveOrDiscard())
            {
                Close(CreateScreen(Strings.NewScreenTitle));
            }
        }

        private void LinkNewScreen()
        {
            if (SelectedSection != null)
            {
                string label = SelectedSection.Label.Trim();
                Screen screen = CreateScreen(label.Length > 0 ? label : Strings.NewScreenTitle);
                _newScreens.Add(screen);
                Screens.Add(new ScreenOptionViewModel(screen.Id, screen.Title));

                _isRecordingPaused = true;
                SelectedSection.TapScreenId = screen.Id;
                _isRecordingPaused = false;
                RecordChange();
            }
        }

        private static Screen CreateScreen(string title)
        {
            return new Screen { Id = IdHelper.Create(), Title = title };
        }

        private bool SaveOrDiscard()
        {
            if (IsChanged == false)
            {
                return true;
            }

            bool? shouldSave = _dialogService.AskToSave(Strings.SaveBeforeLeaving);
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
            EditState state = new EditState { Title = Title, Root = Root.ToModel(), NewScreens = _newScreens, Markdown = GetMarkdown() };
            return JsonHelper.Serialize(state);
        }

        private void RestoreState()
        {
            EditState state = JsonHelper.Deserialize<EditState>(_history.Current);

            _isRecordingPaused = true;
            Title = state.Title;
            RestoreNewScreens(state.NewScreens);
            Root = _sectionFactory.Create(state.Root, this, state.Markdown);
            Select(Root.GetContentSections().First());
            _isRecordingPaused = false;

            NotifyHistoryChanged();
        }

        private void RestoreNewScreens(List<Screen> newScreens)
        {
            foreach (Screen removed in _newScreens.Where(s => newScreens.Any(n => n.Id == s.Id) == false))
            {
                Screens.Remove(Screens.First(s => s.Id == removed.Id));
            }
            foreach (Screen added in newScreens.Where(n => _newScreens.Any(s => s.Id == n.Id) == false))
            {
                Screens.Add(new ScreenOptionViewModel(added.Id, added.Title));
            }
            _newScreens = newScreens;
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
            OnPropertyChanged(nameof(IsChanged));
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
            Screen? screen = deck.Screens.FirstOrDefault(s => s.Id == ScreenId);
            if (screen == null)
            {
                screen = new Screen { Id = ScreenId };
                deck.Screens.Add(screen);
            }
            screen.Title = Title.Trim().Length > 0 ? Title.Trim() : Strings.NewScreenTitle;
            screen.Root = Root.ToModel();
            deck.Screens.AddRange(_newScreens);

            try
            {
                foreach (KeyValuePair<string, string> markdown in GetMarkdown())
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
