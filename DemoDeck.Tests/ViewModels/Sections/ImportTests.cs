using DemoDeck.Models;
using DemoDeck.Tests.Helpers;
using DemoDeck.ViewModels.Sections;
using System.IO;

namespace DemoDeck.Tests.ViewModels.Sections
{
    public class ImportTests : IDisposable
    {
        private readonly TestDeck _deck = new TestDeck();
        private readonly string _sourceFolder = Directory.CreateTempSubdirectory("DemoDeck.Tests").FullName;

        public void Dispose()
        {
            _deck.Dispose();
            Directory.Delete(_sourceFolder, true);
        }

        [Fact]
        public async Task ChoosingAnImage_CopiesItIntoTheDeck()
        {
            _deck.Dialogs.FileToPick = CreateFile("photo.png", "image");
            ImageContentViewModel image = Create<ImageContentViewModel>(SectionType.Image);

            await image.ChooseFileAsync();

            Assert.Equal("media/photo.png", image.File);
            Assert.True(File.Exists(_deck.Files.GetFullPath(image.File)));
        }

        [Fact]
        public async Task ChoosingAVideo_CopiesItIntoTheDeck()
        {
            _deck.Dialogs.FileToPick = CreateFile("demo.mp4", "video");
            VideoContentViewModel video = Create<VideoContentViewModel>(SectionType.Video);

            await video.ChooseFileAsync();

            Assert.Equal("media/demo.mp4", video.File);
            Assert.True(File.Exists(video.Source?.LocalPath));
        }

        [Fact]
        public async Task ChoosingAFile_ShowsThatItIsBeingCopied()
        {
            _deck.Dialogs.FileToPick = CreateFile("demo.mp4", "video");
            VideoContentViewModel video = Create<VideoContentViewModel>(SectionType.Video);
            List<bool> changes = new List<bool>();
            video.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(VideoContentViewModel.IsImporting))
                {
                    changes.Add(video.IsImporting);
                }
            };

            await video.ChooseFileAsync();

            Assert.Equal(new[] { true, false }, changes);
        }

        [Fact]
        public async Task CancellingThePicker_KeepsTheCurrentFile()
        {
            ImageContentViewModel image = Create<ImageContentViewModel>(SectionType.Image);
            image.File = "media/current.png";

            await image.ChooseFileAsync();

            Assert.Equal("media/current.png", image.File);
            Assert.Empty(_deck.Dialogs.Errors);
        }

        [Fact]
        public async Task ChoosingAMissingFile_ShowsAnError()
        {
            _deck.Dialogs.FileToPick = Path.Combine(_sourceFolder, "missing.png");
            ImageContentViewModel image = Create<ImageContentViewModel>(SectionType.Image);

            await image.ChooseFileAsync();

            Assert.Equal("", image.File);
            Assert.False(image.IsImporting);
            Assert.Single(_deck.Dialogs.Errors);
        }

        [Fact]
        public async Task Image_FailsOnlyWhenAChosenFileCannotBeShown()
        {
            ImageContentViewModel image = Create<ImageContentViewModel>(SectionType.Image);
            Assert.False(image.HasFailed);

            image.File = "media/missing.png";
            Assert.True(image.HasFailed);

            _deck.Dialogs.FileToPick = CreateFile("damaged.png", "not an image");
            await image.ChooseFileAsync();
            Assert.True(image.HasFailed);

            string picture = CreateFile("photo.png", "");
            File.WriteAllBytes(picture, Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg=="));
            _deck.Dialogs.FileToPick = picture;
            await image.ChooseFileAsync();
            Assert.False(image.HasFailed);
        }

        [Fact]
        public void ImportingMarkdown_ReplacesTheText()
        {
            _deck.Dialogs.FileToPick = CreateFile("about.md", "# About us");
            MarkdownContentViewModel markdown = Create<MarkdownContentViewModel>(SectionType.Markdown);
            markdown.Text = "Old";

            markdown.ImportText.Execute(null);

            Assert.Equal("# About us", markdown.Text);
        }

        [Fact]
        public async Task InsertingAnImage_AddsItToTheMarkdown()
        {
            _deck.Dialogs.FileToPick = CreateFile("team photo.png", "image");
            MarkdownContentViewModel markdown = Create<MarkdownContentViewModel>(SectionType.Markdown);
            markdown.Text = "Hello";

            await markdown.InsertImageAsync();

            Assert.StartsWith("Hello", markdown.Text);
            Assert.Contains("![](media/team%20photo.png)", markdown.Text);
            Assert.True(File.Exists(_deck.Files.GetFullPath("media/team photo.png")));
        }

        private string CreateFile(string name, string text)
        {
            string path = Path.Combine(_sourceFolder, name);
            File.WriteAllText(path, text);
            return path;
        }

        private T Create<T>(SectionType type)
        {
            return Assert.IsType<T>(_deck.SectionFactory.CreateContent(type));
        }
    }
}
