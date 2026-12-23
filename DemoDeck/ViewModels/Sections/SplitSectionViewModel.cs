using DemoDeck.Models;

namespace DemoDeck.ViewModels.Sections
{
    public class SplitSectionViewModel : SectionViewModel
    {
        private readonly ScreenEditorViewModel? _editor;

        public SplitDirection Direction { get; }
        public bool IsEditing => _editor != null;

        public double Ratio
        {
            get => Get(0.5);
            set => Set(Math.Clamp(value, 0.05, 0.95));
        }

        public SectionViewModel First
        {
            get => _first;
            private set
            {
                _first = value;
                _first.Parent = this;
                OnPropertyChanged(nameof(First));
            }
        }
        private SectionViewModel _first;

        public SectionViewModel Second
        {
            get => _second;
            private set
            {
                _second = value;
                _second.Parent = this;
                OnPropertyChanged(nameof(Second));
            }
        }
        private SectionViewModel _second;

        public SplitSectionViewModel(SplitDirection direction, double ratio, SectionViewModel first, SectionViewModel second, ScreenEditorViewModel? editor)
        {
            _editor = editor;
            _first = first;
            _second = second;
            _first.Parent = this;
            _second.Parent = this;
            Direction = direction;
            Ratio = ratio;
        }

        public void Resize(double ratio)
        {
            Ratio = ratio;
            _editor?.RecordChange();
        }

        public void Replace(SectionViewModel current, SectionViewModel replacement)
        {
            if (First == current)
            {
                First = replacement;
            }
            else if (Second == current)
            {
                Second = replacement;
            }
        }

        public override Section ToModel()
        {
            return new SplitSection
            {
                Direction = Direction,
                Ratio = Ratio,
                First = First.ToModel(),
                Second = Second.ToModel()
            };
        }

        public override IEnumerable<ContentSectionViewModel> GetContentSections()
        {
            return First.GetContentSections().Concat(Second.GetContentSections());
        }
    }
}
