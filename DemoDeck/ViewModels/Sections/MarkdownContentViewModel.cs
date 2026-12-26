using DemoDeck.Helpers;
using DemoDeck.Models;
using DemoDeck.Resources;
using DemoDeck.Services;
using System.IO;
using System.Windows.Documents;
using System.Windows.Input;

namespace DemoDeck.ViewModels.Sections
{
    public class MarkdownContentViewModel : SectionContentViewModel
    {
        private readonly IMarkdownRenderer _markdownRenderer;
        private readonly IDeckFileService _deckFileService;
        private readonly IDialogService _dialogService;

        public override SectionType Type => SectionType.Markdown;
        public override bool CanHaveColour => false;
        public string File { get; }

        public string Text
        {
            get => Get(string.Empty);
            set
            {
                Set(value);
                OnPropertyChanged(nameof(Document));
            }
        }

        // A document can only be shown in one place, so each view gets its own.
        public FlowDocument Document => _markdownRenderer.Render(Text);

        public ICommand ImportText => new RelayCommand(LoadText);
        public ICommand InsertImage => new RelayCommand(async () => await InsertImageAsync());

        public MarkdownContentViewModel(MarkdownSection section, string text, IMarkdownRenderer markdownRenderer, IDeckFileService deckFileService, IDialogService dialogService)
        {
            _markdownRenderer = markdownRenderer;
            _deckFileService = deckFileService;
            _dialogService = dialogService;
            File = section.File.Length > 0 ? section.File : $"{DeckFolders.Markdown}/{IdHelper.Create()}.md";
            Text = text;
        }

        public override Models.Section ToModel()
        {
            return new MarkdownSection { File = File };
        }

        private void LoadText()
        {
            string? path = _dialogService.PickFile(Strings.MarkdownFilter);
            if (path == null)
            {
                return;
            }

            try
            {
                Text = System.IO.File.ReadAllText(path);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                _dialogService.ShowError(exception.Message);
            }
        }

        public async Task InsertImageAsync()
        {
            string? file = await PickMediaAsync(Strings.ImageFilter, _dialogService, _deckFileService);
            if (file != null)
            {
                Text = $"{Text.TrimEnd()}\r\n\r\n![]({Uri.EscapeDataString(file).Replace("%2F", "/")})\r\n";
            }
        }
    }
}
