using DemoDeck.Helpers;
using DemoDeck.Models;
using DemoDeck.Resources;
using DemoDeck.Services;
using DemoDeck.ViewModels.Sections;
using System.Windows.Input;

namespace DemoDeck.ViewModels
{
    public class ScreenLayoutViewModel : BaseViewModel
    {
        private readonly ISectionViewModelFactory _sectionFactory;

        // Changes with the same name one after another are undone together.
        public event EventHandler<string?>? Changed;

        public List<Option<SectionType>> SectionTypes { get; } = CreateSectionTypes();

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

        public ICommand ResetSizes => new RelayCommand(ShareSpaceEvenly);

        public ScreenLayoutViewModel(ScreenDraft draft, ISectionViewModelFactory sectionFactory)
        {
            _sectionFactory = sectionFactory;
            _root = CreateRoot(draft);
            SelectFirst(_root);
        }

        public void Load(ScreenDraft draft)
        {
            Root = CreateRoot(draft);
            SelectFirst(Root);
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
            SelectFirst(added);
            NotifyChanged();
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
            SelectFirst(remaining);
            NotifyChanged();
        }

        public void NotifyChanged(string? change = null)
        {
            Changed?.Invoke(this, change);
        }

        public Dictionary<string, string> GetMarkdown()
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

        private SectionViewModel CreateRoot(ScreenDraft draft)
        {
            return _sectionFactory.Create(draft.Screen.Root, this, draft.Markdown);
        }

        private void SelectFirst(SectionViewModel section)
        {
            Select(section.GetContentSections().First());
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

        private void ShareSpaceEvenly()
        {
            if (Root is SplitSectionViewModel split)
            {
                split.ResetLayout();
                NotifyChanged();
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
