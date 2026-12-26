using DemoDeck.Helpers;
using DemoDeck.Models;
using DemoDeck.Resources;
using System.Windows;
using System.Windows.Input;

namespace DemoDeck.ViewModels
{
    public class ThemeViewModel : BaseViewModel
    {
        private DeckTheme _theme;

        public List<ThemeColourViewModel> Colours { get; } = new List<ThemeColourViewModel>();
        public ThemeColourViewModel Background { get; }
        public ThemeColourViewModel SectionBackground { get; }
        public ThemeColourViewModel Text { get; }
        public ThemeColourViewModel Accent { get; }
        public ThemeColourViewModel AccentText { get; }

        public List<string> Fonts { get; } = System.Windows.Media.Fonts.SystemFontFamilies.Select(f => f.Source).Order().ToList();
        public List<double> TextSizes { get; } = new List<double> { 16, 20, 24, 28, 32, 40, 48, 60, 72 };
        public List<Option<HomeButtonPosition>> HomeButtonPositions { get; } = CreateHomeButtonPositions();

        public string FontFamily
        {
            get => _theme.FontFamily;
            set
            {
                _theme.FontFamily = value;
                OnPropertyChanged(nameof(FontFamily));
            }
        }

        public double TextSize
        {
            get => _theme.TextSize;
            set
            {
                _theme.TextSize = value;
                OnPropertyChanged(nameof(TextSize));
            }
        }

        public double SectionGap
        {
            get => _theme.SectionGap;
            set
            {
                _theme.SectionGap = value;
                OnPropertyChanged(nameof(SectionGap));
                OnPropertyChanged(nameof(PreviewMargin));
            }
        }

        public double SectionCornerRadius
        {
            get => _theme.SectionCornerRadius;
            set
            {
                _theme.SectionCornerRadius = value;
                OnPropertyChanged(nameof(SectionCornerRadius));
                OnPropertyChanged(nameof(PreviewCornerRadius));
            }
        }

        public HomeButtonPosition HomeButtonPosition
        {
            get => _theme.HomeButtonPosition;
            set
            {
                _theme.HomeButtonPosition = value;
                OnPropertyChanged(nameof(HomeButtonPosition));
            }
        }

        public Thickness PreviewMargin => new Thickness(SectionGap / 2);
        public CornerRadius PreviewCornerRadius => new CornerRadius(SectionCornerRadius);

        public bool IsValid => Colours.All(c => c.IsValid);

        public ICommand Reset => new RelayCommand(ShowDefaults);

        public ThemeViewModel(DeckTheme theme)
        {
            _theme = JsonHelper.Clone(theme);
            Background = AddColour(Strings.ColourBackground, () => _theme.Background, v => _theme.Background = v);
            SectionBackground = AddColour(Strings.ColourSection, () => _theme.SectionBackground, v => _theme.SectionBackground = v);
            Text = AddColour(Strings.ColourText, () => _theme.Text, v => _theme.Text = v);
            Accent = AddColour(Strings.ColourAccent, () => _theme.Accent, v => _theme.Accent = v);
            AccentText = AddColour(Strings.ColourAccentText, () => _theme.AccentText, v => _theme.AccentText = v);
            AddMissingOptions();
        }

        public DeckTheme ToModel()
        {
            return JsonHelper.Clone(_theme);
        }

        private ThemeColourViewModel AddColour(string name, Func<string> getValue, Action<string> setValue)
        {
            ThemeColourViewModel colour = new ThemeColourViewModel(name, getValue, setValue);
            Colours.Add(colour);
            return colour;
        }

        private void ShowDefaults()
        {
            _theme = new DeckTheme();
            AddMissingOptions();
            Colours.ForEach(c => c.Refresh());
            // An empty name means every property has changed.
            OnPropertyChanged(string.Empty);
        }

        // The deck may come from another machine or be edited by hand, so keep values this machine wouldn't offer.
        private void AddMissingOptions()
        {
            if (Fonts.Contains(FontFamily) == false)
            {
                Fonts.Insert(0, FontFamily);
            }
            if (TextSizes.Contains(TextSize) == false)
            {
                TextSizes.Insert(0, TextSize);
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
