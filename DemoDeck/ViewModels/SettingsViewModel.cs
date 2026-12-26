using DemoDeck.Helpers;
using DemoDeck.Models;
using DemoDeck.Resources;
using DemoDeck.Services;
using DemoDeck.Stores;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Input;

namespace DemoDeck.ViewModels
{
    public class SettingsViewModel : BaseViewModel
    {
        private readonly DeckStore _deckStore;
        private readonly IDeckFileService _deckFileService;
        private readonly IDialogService _dialogService;
        private readonly string _original;

        public event EventHandler? Closed;

        public string? ScreenToEdit { get; private set; }

        public ThemeColourViewModel Background { get; }
        public ThemeColourViewModel SectionBackground { get; }
        public ThemeColourViewModel Text { get; }
        public ThemeColourViewModel Accent { get; }
        public ThemeColourViewModel AccentText { get; }
        public List<ThemeColourViewModel> Colours { get; }

        public List<string> Fonts { get; } = System.Windows.Media.Fonts.SystemFontFamilies.Select(f => f.Source).Order().ToList();
        public List<double> TextSizes { get; } = new List<double> { 16, 20, 24, 28, 32, 40, 48, 60, 72 };
        public List<Option<HomeButtonPosition>> HomeButtonPositions { get; } = CreateHomeButtonPositions();
        public ObservableCollection<ScreenItemViewModel> Screens { get; } = new ObservableCollection<ScreenItemViewModel>();
        public UpdateViewModel Updates { get; }

        public string FontFamily
        {
            get => Get(string.Empty);
            set => Set(value);
        }

        public double TextSize
        {
            get => Get(24.0);
            set => Set(value);
        }

        public double SectionGap
        {
            get => Get(0.0);
            set
            {
                Set(value);
                OnPropertyChanged(nameof(PreviewMargin));
            }
        }

        public double SectionCornerRadius
        {
            get => Get(0.0);
            set
            {
                Set(value);
                OnPropertyChanged(nameof(PreviewCornerRadius));
            }
        }

        public Thickness PreviewMargin => new Thickness(SectionGap / 2);
        public CornerRadius PreviewCornerRadius => new CornerRadius(SectionCornerRadius);

        public HomeButtonPosition HomeButtonPosition
        {
            get => Get(HomeButtonPosition.BottomLeft);
            set => Set(value);
        }

        public ICommand AddScreen => new RelayCommand(CreateScreen);
        public ICommand ResetTheme => new RelayCommand(() => ShowTheme(new DeckTheme()));
        public ICommand Save => new RelayCommand(() => SaveSettings());
        public ICommand Cancel => new RelayCommand(CancelChanges);

        public SettingsViewModel(DeckStore deckStore, IDeckFileService deckFileService, IDialogService dialogService, IUpdateService updateService)
        {
            _deckStore = deckStore;
            _deckFileService = deckFileService;
            _dialogService = dialogService;
            Updates = new UpdateViewModel(updateService);

            Deck deck = deckStore.Deck;
            Background = new ThemeColourViewModel(Strings.ColourBackground, deck.Theme.Background);
            SectionBackground = new ThemeColourViewModel(Strings.ColourSection, deck.Theme.SectionBackground);
            Text = new ThemeColourViewModel(Strings.ColourText, deck.Theme.Text);
            Accent = new ThemeColourViewModel(Strings.ColourAccent, deck.Theme.Accent);
            AccentText = new ThemeColourViewModel(Strings.ColourAccentText, deck.Theme.AccentText);
            Colours = new List<ThemeColourViewModel> { Background, SectionBackground, Text, Accent, AccentText };
            ShowTheme(deck.Theme);

            foreach (Screen screen in deck.Screens)
            {
                Screens.Add(new ScreenItemViewModel(screen, screen.Id == deck.HomeScreenId, this));
            }

            _original = JsonHelper.Serialize(CreateDeck());
        }

        public void EditScreen(ScreenItemViewModel item)
        {
            ScreenToEdit = item.Screen.Id;
            if (SaveSettings() == false)
            {
                ScreenToEdit = null;
            }
        }

        public void MakeHome(ScreenItemViewModel item)
        {
            foreach (ScreenItemViewModel screen in Screens)
            {
                screen.IsHome = screen == item;
            }
        }

        public void DeleteScreen(ScreenItemViewModel item)
        {
            if (item.IsHome == false && _dialogService.Confirm(string.Format(Strings.DeleteScreen, item.Title)))
            {
                Screens.Remove(item);
            }
        }

        public bool CanDiscard()
        {
            return JsonHelper.Serialize(CreateDeck()) == _original || _dialogService.Confirm(Strings.DiscardChanges);
        }

        private void CreateScreen()
        {
            Screen screen = new Screen { Id = IdHelper.Create(), Title = Strings.NewScreenTitle };
            Screens.Add(new ScreenItemViewModel(screen, false, this));
        }

        private void ShowTheme(DeckTheme theme)
        {
            Background.Value = theme.Background;
            SectionBackground.Value = theme.SectionBackground;
            Text.Value = theme.Text;
            Accent.Value = theme.Accent;
            AccentText.Value = theme.AccentText;
            FontFamily = theme.FontFamily;
            TextSize = theme.TextSize;
            SectionGap = theme.SectionGap;
            SectionCornerRadius = theme.SectionCornerRadius;
            HomeButtonPosition = theme.HomeButtonPosition;

            AddMissingOptions(theme);
        }

        // The deck may come from another machine or be edited by hand, so keep values this machine wouldn't offer.
        private void AddMissingOptions(DeckTheme theme)
        {
            if (Fonts.Contains(theme.FontFamily) == false)
            {
                Fonts.Insert(0, theme.FontFamily);
            }
            if (TextSizes.Contains(theme.TextSize) == false)
            {
                TextSizes.Insert(0, theme.TextSize);
            }
        }

        private Deck CreateDeck()
        {
            return new Deck
            {
                HomeScreenId = Screens.First(s => s.IsHome).Screen.Id,
                Theme = new DeckTheme
                {
                    Background = Background.Value,
                    SectionBackground = SectionBackground.Value,
                    Text = Text.Value,
                    Accent = Accent.Value,
                    AccentText = AccentText.Value,
                    FontFamily = FontFamily,
                    TextSize = TextSize,
                    SectionGap = SectionGap,
                    SectionCornerRadius = SectionCornerRadius,
                    HomeButtonPosition = HomeButtonPosition
                },
                Screens = Screens.Select(CreateScreenModel).ToList()
            };
        }

        private Screen CreateScreenModel(ScreenItemViewModel item)
        {
            string title = item.Title.Trim();
            return new Screen
            {
                Id = item.Screen.Id,
                Title = title.Length > 0 ? title : Strings.NewScreenTitle,
                Root = item.Screen.Root
            };
        }

        private bool SaveSettings()
        {
            if (Colours.Any(c => c.IsValid == false))
            {
                _dialogService.ShowError(Strings.InvalidColour);
                return false;
            }

            Deck deck = CreateDeck();
            try
            {
                _deckFileService.Save(deck);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                _dialogService.ShowError(string.Format(Strings.SaveFailed, exception.Message));
                return false;
            }

            _deckStore.Deck = deck;
            Closed?.Invoke(this, EventArgs.Empty);
            return true;
        }

        private void CancelChanges()
        {
            if (CanDiscard())
            {
                Closed?.Invoke(this, EventArgs.Empty);
            }
        }

        private static List<Option<HomeButtonPosition>> CreateHomeButtonPositions()
        {
            return new List<Option<HomeButtonPosition>>
            {
                new Option<HomeButtonPosition>(HomeButtonPosition.TopLeft, Strings.PositionTopLeft),
                new Option<HomeButtonPosition>(HomeButtonPosition.TopRight, Strings.PositionTopRight),
                new Option<HomeButtonPosition>(HomeButtonPosition.BottomLeft, Strings.PositionBottomLeft),
                new Option<HomeButtonPosition>(HomeButtonPosition.BottomRight, Strings.PositionBottomRight)
            };
        }
    }
}
