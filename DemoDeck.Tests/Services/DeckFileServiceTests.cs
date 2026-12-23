using DemoDeck.Models;
using DemoDeck.Services;
using DemoDeck.Tests.Helpers;
using System.IO;
using System.Text.Json;

namespace DemoDeck.Tests.Services
{
    public class DeckFileServiceTests : IDisposable
    {
        private readonly TestDeck _deck = new TestDeck();

        public void Dispose()
        {
            _deck.Dispose();
        }

        [Fact]
        public void Load_CreatesAStarterDeck()
        {
            Deck deck = _deck.Files.Load();

            MarkdownSection welcome = Assert.IsType<MarkdownSection>(Assert.Single(deck.Screens).Root);
            Assert.Contains("DemoDeck", _deck.Files.ReadMarkdown(welcome.File));
            Assert.True(File.Exists(Path.Combine(_deck.Folder, "deck.json")));
        }

        [Fact]
        public void SaveAndLoad_KeepEverySectionType()
        {
            SplitSection root = new SplitSection
            {
                Direction = SplitDirection.TopBottom,
                Ratio = 0.3,
                First = new SplitSection
                {
                    First = new WebSection { Url = "https://example.com", AllowedSites = { "partner.com" } },
                    Second = new ImageSection { File = "media/a.png", Fill = true, Label = "Photo", TapScreenId = "product" }
                },
                Second = new SplitSection
                {
                    First = new VideoSection { File = "media/a.mp4", Loop = false },
                    Second = new SplitSection
                    {
                        First = new EmptySection { Label = "Go", TapScreenId = "home", Colour = "#123456" },
                        Second = new MarkdownSection { File = "markdown/a.md" }
                    }
                }
            };
            _deck.Store.Deck.Screens[0].Root = root;

            _deck.Files.Save(_deck.Store.Deck);
            Deck loaded = _deck.Files.Load();

            Assert.Equivalent(root, loaded.Screens[0].Root, true);
            Assert.Equal("home", loaded.HomeScreenId);
        }

        [Fact]
        public void Load_FailsOnABrokenDeckWithoutChangingIt()
        {
            Directory.CreateDirectory(_deck.Folder);
            string path = Path.Combine(_deck.Folder, "deck.json");
            File.WriteAllText(path, "{ broken");

            Assert.ThrowsAny<JsonException>(() => _deck.Files.Load());
            Assert.Equal("{ broken", File.ReadAllText(path));
        }

        [Fact]
        public void Load_UsesTheFirstScreenWhenHomeIsMissing()
        {
            _deck.Store.Deck.HomeScreenId = "missing";
            _deck.Files.Save(_deck.Store.Deck);

            Assert.Equal("home", _deck.Files.Load().HomeScreenId);
        }

        [Theory]
        [InlineData("media/a.png", true)]
        [InlineData("../a.png", false)]
        [InlineData("C:/Windows/a.png", false)]
        [InlineData("", false)]
        public void GetFullPath_StaysInsideTheDeck(string file, bool isInside)
        {
            Assert.Equal(isInside, _deck.Files.GetFullPath(file) != null);
        }

        [Fact]
        public void ImportMedia_KeepsBothFilesWhenNamesMatch()
        {
            Directory.CreateDirectory(_deck.Folder);
            string source = Path.Combine(_deck.Folder, "photo.png");
            File.WriteAllText(source, "image");

            string first = _deck.Files.ImportMedia(source);
            string second = _deck.Files.ImportMedia(source);

            Assert.Equal("media/photo.png", first);
            Assert.NotEqual(first, second);
            Assert.True(File.Exists(_deck.Files.GetFullPath(second)));
        }
    }
}
