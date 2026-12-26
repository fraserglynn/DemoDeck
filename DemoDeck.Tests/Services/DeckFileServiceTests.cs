using DemoDeck.Models;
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

            Assert.Equal("home", deck.HomeScreenId);
            List<Section> sections = deck.Screens.SelectMany(s => GetSections(s.Root)).ToList();
            foreach (Section section in sections)
            {
                AssertIsComplete(section, deck);
            }
        }

        [Fact]
        public void Load_KeepsFilesAlreadyInTheFolder()
        {
            _deck.Files.WriteMarkdown("markdown/welcome.md", "Mine");

            _deck.Files.Load();

            Assert.Equal("Mine", _deck.Files.ReadMarkdown("markdown/welcome.md"));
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
        public async Task ImportMedia_KeepsBothFilesWhenNamesMatch()
        {
            Directory.CreateDirectory(_deck.Folder);
            string source = Path.Combine(_deck.Folder, "photo.png");
            File.WriteAllText(source, "image");

            string first = await _deck.Files.ImportMediaAsync(source);
            string second = await _deck.Files.ImportMediaAsync(source);

            Assert.Equal("media/photo.png", first);
            Assert.NotEqual(first, second);
            Assert.True(File.Exists(_deck.Files.GetFullPath(second)));
        }

        private void AssertIsComplete(Section section, Deck deck)
        {
            switch (section)
            {
                case MarkdownSection markdown:
                    Assert.NotEmpty(_deck.Files.ReadMarkdown(markdown.File));
                    break;
                case ImageSection image:
                    Assert.True(File.Exists(_deck.Files.GetFullPath(image.File)), image.File);
                    break;
                case VideoSection video:
                    Assert.True(File.Exists(_deck.Files.GetFullPath(video.File)), video.File);
                    break;
            }
            if (section is TileSection { TapScreenId.Length: > 0 } tile)
            {
                Assert.Contains(deck.Screens, s => s.Id == tile.TapScreenId);
            }
        }

        private static IEnumerable<Section> GetSections(Section section)
        {
            return section is SplitSection split ? GetSections(split.First).Concat(GetSections(split.Second)) : new Section[] { section };
        }
    }
}
