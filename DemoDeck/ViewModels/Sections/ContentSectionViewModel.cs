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
        private readonly ScreenEditorViewModel? _editor;
        private SectionContentViewModel _content;

        public bool IsEditing => _editor != null;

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
                _editor?.RecordChange();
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

        public string TapScreenId
        {
            get => Get(string.Empty);
            set => SetOption(value);
        }

        // Web pages handle their own taps.
        public bool CanBeTile => Content.Type != SectionType.Web;
        public bool CanHaveColour => CanBeTile && Content.Type != SectionType.Markdown;
        public bool IsTile => CanBeTile && TapScreenId.Length > 0;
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
        public ICommand ClearTap => new RelayCommand(() => TapScreenId = string.Empty);
        public ICommand Select => new RelayCommand(() => _editor?.Select(this));
        public ICommand SplitLeftRight => new RelayCommand(() => _editor?.Split(this, SplitDirection.LeftRight));
        public ICommand SplitTopBottom => new RelayCommand(() => _editor?.Split(this, SplitDirection.TopBottom));
        public ICommand Remove => new RelayCommand(() => _editor?.Remove(this));

        public ContentSectionViewModel(Section section, SectionContentViewModel content, INavigationService navigationService, ScreenEditorViewModel? editor)
        {
            _navigationService = navigationService;
            _editor = editor;
            _content = content;
            _content.PropertyChanged += Content_PropertyChanged;

            if (section is TileSection tile)
            {
                Set(tile.Label, nameof(Label));
                Set(tile.Colour, nameof(Colour));
                Set(tile.TapScreenId, nameof(TapScreenId));
            }
        }

        public override Section ToModel()
        {
            Section section = Content.ToModel();
            if (section is TileSection tile)
            {
                tile.Label = Label;
                tile.Colour = Colour;
                tile.TapScreenId = TapScreenId;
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
                _navigationService.GoTo(TapScreenId);
            }
        }

        private void SetOption(string value, [CallerMemberName] string propertyName = "")
        {
            Set(value, propertyName);
            NotifyTileChanged();
            _editor?.RecordChange($"{GetHashCode()}.{propertyName}");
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

        private void Content_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            _editor?.RecordChange($"{Content.GetHashCode()}.{e.PropertyName}");
        }
    }
}
