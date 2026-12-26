using DemoDeck.Models;
using DemoDeck.ViewModels;
using DemoDeck.ViewModels.Sections;

namespace DemoDeck.Services
{
    public class SectionViewModelFactory : ISectionViewModelFactory
    {
        private static readonly Dictionary<string, string> _noMarkdown = new Dictionary<string, string>();

        private readonly ICaptureDeviceService _captureDeviceService;
        private readonly IDeckFileService _deckFileService;
        private readonly IDialogService _dialogService;
        private readonly IMarkdownRenderer _markdownRenderer;
        private readonly INavigationService _navigationService;
        private readonly IWebEnvironmentService _webEnvironmentService;

        public SectionViewModelFactory(ICaptureDeviceService captureDeviceService, IDeckFileService deckFileService, IDialogService dialogService, IMarkdownRenderer markdownRenderer, INavigationService navigationService, IWebEnvironmentService webEnvironmentService)
        {
            _captureDeviceService = captureDeviceService;
            _deckFileService = deckFileService;
            _dialogService = dialogService;
            _markdownRenderer = markdownRenderer;
            _navigationService = navigationService;
            _webEnvironmentService = webEnvironmentService;
        }

        public SectionViewModel Create(Section section, ScreenLayoutViewModel? layout)
        {
            return Create(section, layout, _noMarkdown);
        }

        public SectionViewModel Create(Section section, ScreenLayoutViewModel? layout, IReadOnlyDictionary<string, string> unsavedMarkdown)
        {
            if (section is SplitSection split)
            {
                SectionViewModel first = Create(split.First, layout, unsavedMarkdown);
                SectionViewModel second = Create(split.Second, layout, unsavedMarkdown);
                return new SplitSectionViewModel(split.Direction, split.Ratio, first, second, layout);
            }
            return new ContentSectionViewModel(section, CreateContent(section, unsavedMarkdown), _navigationService, layout);
        }

        public SectionContentViewModel CreateContent(SectionType type)
        {
            switch (type)
            {
                case SectionType.Empty:
                    return CreateContent(new EmptySection(), _noMarkdown);
                case SectionType.Markdown:
                    return CreateContent(new MarkdownSection(), _noMarkdown);
                case SectionType.Web:
                    return CreateContent(new WebSection(), _noMarkdown);
                case SectionType.Image:
                    return CreateContent(new ImageSection(), _noMarkdown);
                case SectionType.Video:
                    return CreateContent(new VideoSection(), _noMarkdown);
                default:
                    throw new NotSupportedException($"{type} sections can't be created.");
            }
        }

        private SectionContentViewModel CreateContent(Section section, IReadOnlyDictionary<string, string> unsavedMarkdown)
        {
            switch (section)
            {
                case EmptySection:
                    return new EmptyContentViewModel();
                case MarkdownSection markdown:
                    return CreateMarkdown(markdown, unsavedMarkdown);
                case WebSection web:
                    return new WebContentViewModel(web, _webEnvironmentService, _captureDeviceService);
                case ImageSection image:
                    return new ImageContentViewModel(image, _deckFileService, _dialogService);
                case VideoSection video:
                    return new VideoContentViewModel(video, _deckFileService, _dialogService);
                default:
                    // Showing it as an empty section would lose it the next time the screen is saved.
                    throw new NotSupportedException($"{section.GetType().Name} can't be shown.");
            }
        }

        private MarkdownContentViewModel CreateMarkdown(MarkdownSection section, IReadOnlyDictionary<string, string> unsavedMarkdown)
        {
            if (unsavedMarkdown.TryGetValue(section.File, out string? text) == false)
            {
                text = _deckFileService.ReadMarkdown(section.File);
            }
            return new MarkdownContentViewModel(section, text, _markdownRenderer, _deckFileService, _dialogService);
        }
    }
}
