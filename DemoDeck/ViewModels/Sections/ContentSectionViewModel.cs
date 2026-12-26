using DemoDeck.Helpers;
using DemoDeck.Models;
using DemoDeck.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Media;

namespace DemoDeck.ViewModels.Sections
{
    public class ContentSectionViewModel : SectionViewModel
    {
        private readonly INavigationService _navigationService;
        private readonly ScreenLayoutViewModel? _layout;
        private SectionContentViewModel _content;

        public bool IsEditing => _layout != null;

        public bool IsSelected
        {
            get => Get(false);
            set => Set(value);
        }

        public SectionContentViewModel Content
        {
            get => _content;
            set
            {
                _content.PropertyChanged -= Content_PropertyChanged;
                _content = value;
                _content.PropertyChanged += Content_PropertyChanged;
                OnPropertyChanged(nameof(Content));
                NotifyTileChanged();
                _layout?.NotifyChanged();
            }
        }

        public string Label
        {
            get => Get(string.Empty);
            set => SetOption(value);
        }

        public string Colour
        {
            get => Get(string.Empty);
            set => SetOption(value);
        }

        public OptionalChoiceViewModel TapTarget { get; }

        // Web pages handle their own taps.
        public bool CanBeTile => Content.Type != SectionType.Web;
        public bool CanHaveColour => CanBeTile && Content.Type != SectionType.Markdown;
        public bool IsTile => CanBeTile && TapTarget.Value.Length > 0;
        public bool HasLabel => CanBeTile && Label.Length > 0;
        public bool IsOnlyLabel => Content.Type == SectionType.Empty;
        public bool UsesAccent => CanHaveColour && IsTile && CustomBackground == null;
        public bool IsColoured => UsesAccent || CustomBackground != null;

        public Brush? CustomBackground
        {
            get
            {
                Color? colour = CanHaveColour ? ColourHelper.Parse(Colour) : null;
                return colour == null ? null : new SolidColorBrush(colour.Value);
            }
        }

        public ICommand Tap => new RelayCommand(GoToScreen);
        public ICommand Select => new RelayCommand(() => _layout?.Select(this));
        public ICommand SplitLeftRight => new RelayCommand(() => _layout?.Split(this, SplitDirection.LeftRight));
        public ICommand SplitTopBottom => new RelayCommand(() => _layout?.Split(this, SplitDirection.TopBottom));
        public ICommand Remove => new RelayCommand(() => _layout?.Remove(this));

        public ContentSectionViewModel(Section section, SectionContentViewModel content, INavigationService navigationService, ScreenLayoutViewModel? layout)
        {
            _navigationService = navigationService;
            _layout = layout;
            _content = content;
            _content.PropertyChanged += Content_PropertyChanged;

            TileSection? tile = section as TileSection;
            Set(tile?.Label, nameof(Label));
            Set(tile?.Colour, nameof(Colour));
            TapTarget = new OptionalChoiceViewModel(tile?.TapScreenId ?? string.Empty);
            TapTarget.PropertyChanged += TapTarget_PropertyChanged;
        }

        public override Section ToModel()
        {
            Section section = Content.ToModel();
            if (section is TileSection tile)
            {
                tile.Label = Label;
                tile.Colour = Colour;
                tile.TapScreenId = TapTarget.Value;
            }
            return section;
        }

        public override IEnumerable<ContentSectionViewModel> GetContentSections()
        {
            yield return this;
        }

        private void GoToScreen()
        {
            if (IsTile && IsEditing == false)
            {
                _navigationService.GoTo(TapTarget.Value);
            }
        }

        private void SetOption(string value, [CallerMemberName] string propertyName = "")
        {
            Set(value, propertyName);
            NotifyTileChanged();
            _layout?.NotifyChanged($"{GetHashCode()}.{propertyName}");
        }

        private void NotifyTileChanged()
        {
            OnPropertyChanged(nameof(CanBeTile));
            OnPropertyChanged(nameof(CanHaveColour));
            OnPropertyChanged(nameof(IsTile));
            OnPropertyChanged(nameof(HasLabel));
            OnPropertyChanged(nameof(IsOnlyLabel));
            OnPropertyChanged(nameof(CustomBackground));
            OnPropertyChanged(nameof(UsesAccent));
            OnPropertyChanged(nameof(IsColoured));
        }

        // Typing joins into one undo step, but each choice of screen is its own.
        private void TapTarget_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(OptionalChoiceViewModel.Value))
            {
                NotifyTileChanged();
                _layout?.NotifyChanged();
            }
        }

        private void Content_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            _layout?.NotifyChanged($"{Content.GetHashCode()}.{e.PropertyName}");
        }
    }
}
