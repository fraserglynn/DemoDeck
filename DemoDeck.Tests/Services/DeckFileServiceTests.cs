using DemoDeck.Helpers;
using DemoDeck.Models;
using DemoDeck.Tests.Helpers;
using System.IO;
using System.Text.Json;

namespace DemoDeck.Tests.Services
{
    public class DeckFileServiceTests : IDisposable
    {
        private readonly TestDeck _deck = new TestDeck();
        private readonly string _sourceFolder = Directory.CreateTempSubdirectory("DemoDeck.Tests").FullName;

        public void Dispose()
        {
            _deck.Dispose();
            Directory.Delete(_sourceFolder, true);
        }

        [Fact]
        public void Load_CreatesAStarterDeck()
        {
            Deck deck = _deck.Files.Load();

            Assert.Equal("home", deck.HomeScreenId);
            List<Section> sections = deck.Screens.SelectMany(s => SectionHelper.GetAll(s.Root)).ToList();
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
                    First = new WebSection { Url = "https://example.com", AllowedSites = { "partner.com" }, Camera = "Webcam", Microphone = "Headset", ShareSiteData = true, ProfileId = Guid.NewGuid() },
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

        [Fact]
        public void Load_GivesEveryWebSectionItsOwnProfile()
        {
            Guid profile = Guid.NewGuid();
            Deck deck = SaveAndLoad(
                new WebSection { ProfileId = profile },
                new SplitSection { First = new WebSection(), Second = new WebSection() },
                new WebSection { ProfileId = profile });

            List<Guid> profiles = GetProfiles(deck);
            Assert.Equal(profile, profiles[0]);
            Assert.Equal(4, profiles.Distinct().Count());
            Assert.DoesNotContain(Guid.Empty, profiles);
            Assert.Equal(profiles, GetProfiles(_deck.Files.Load()));
        }

        [Fact]
        public void Load_WorksWhenNewProfilesCannotBeSaved()
        {
            _deck.Files.Save(_deck.Store.Deck);
            string path = GetPath("deck.json");
            string saved = File.ReadAllText(path);
            File.SetAttributes(path, FileAttributes.ReadOnly);

            try
            {
                Assert.DoesNotContain(Guid.Empty, GetProfiles(_deck.Files.Load()));
                Assert.Equal(saved, File.ReadAllText(path));
            }
            finally
            {
                File.SetAttributes(path, FileAttributes.Normal);
            }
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
        public async Task ImportMedia_KeepsBothFilesWhenOnlyNamesMatch()
        {
            string first = await _deck.Files.ImportMediaAsync(CreateFile("photo.png", "first"));
            string second = await _deck.Files.ImportMediaAsync(CreateFile("photo.png", "other"));

            Assert.Equal("media/photo.png", first);
            Assert.NotEqual(first, second);
            Assert.Equal("first", File.ReadAllText(GetPath(first)));
            Assert.Equal("other", File.ReadAllText(GetPath(second)));
        }

        [Fact]
        public async Task ImportMedia_ReusesCopiesAlreadyInTheDeck()
        {
            string firstSource = CreateFile("photo.png", "first");
            string secondSource = CreateFile("photo.png", "other");
            string first = await _deck.Files.ImportMediaAsync(firstSource);
            string second = await _deck.Files.ImportMediaAsync(secondSource);

            Assert.Equal(first, await _deck.Files.ImportMediaAsync(firstSource));
            Assert.Equal(second, await _deck.Files.ImportMediaAsync(secondSource));
            Assert.Equal(2, Directory.GetFiles(Path.Combine(_deck.Folder, "media")).Length);
        }

        [Fact]
        public async Task ImportMedia_UsesFilesInsideTheDeckWhereTheyAre()
        {
            string path = WriteMedia("logo.png");

            Assert.Equal("media/logo.png", await _deck.Files.ImportMediaAsync(path));
            Assert.Single(Directory.GetFiles(Path.Combine(_deck.Folder, "media")));
        }

        [Fact]
        public async Task RemoveUnusedFiles_DeletesOnlyWhatTheDeckStoppedUsing()
        {
            WriteMedia("old.png");
            WriteMedia("kept.png");
            WriteMedia("in text.png");
            WriteMedia("in old text.png");
            WriteMedia("never used.png");
            _deck.Files.WriteMarkdown("markdown/kept.md", "![](media/in%20text.png)");
            _deck.Files.WriteMarkdown("markdown/old.md", "![](media/in%20old%20text.png)");
            Deck deck = SaveAndLoad(new ImageSection { File = "media/old.png" }, new VideoSection { File = "media/kept.png" }, new MarkdownSection { File = "markdown/kept.md" }, new MarkdownSection { File = "markdown/old.md" });

            deck.Screens.RemoveAll(s => s.Root is FileSection file && file.File.Contains("old"));
            await _deck.Files.RemoveUnusedFilesAsync(deck);

            string[] remaining = Directory.GetFiles(_deck.Folder, "*", SearchOption.AllDirectories).Select(f => Path.GetRelativePath(_deck.Folder, f)).Order(StringComparer.Ordinal).ToArray();
            Assert.Equal(new[] { "deck.json", @"markdown\kept.md", @"media\in text.png", @"media\kept.png", @"media\never used.png" }, remaining);
        }

        [Fact]
        public async Task RemoveUnusedFiles_DeletesNothingWhenMarkdownCannotBeRead()
        {
            string image = WriteMedia("old.png");
            _deck.Files.WriteMarkdown("markdown/a.md", "Hello");
            Deck deck = SaveAndLoad(new ImageSection { File = "media/old.png" }, new MarkdownSection { File = "markdown/a.md" });
            deck.Screens.RemoveAt(0);

            using (File.Open(GetPath("markdown/a.md"), FileMode.Open, FileAccess.Read, FileShare.None))
            {
                await _deck.Files.RemoveUnusedFilesAsync(deck);
            }

            Assert.True(File.Exists(image));
        }

        [Fact]
        public async Task RemoveUnusedFiles_WaitsForAFileThatIsStillOpen()
        {
            string video = WriteMedia("demo.mp4");
            Deck deck = SaveAndLoad(new VideoSection { File = "media/demo.mp4" });
            deck.Screens.Clear();

            Task removal;
            using (File.OpenRead(video))
            {
                removal = _deck.Files.RemoveUnusedFilesAsync(deck);
                await Task.Delay(100);
                Assert.True(File.Exists(video));
            }
            await removal;

            Assert.False(File.Exists(video));
        }

        [Fact]
        public async Task RemoveUnusedFiles_KeepsAFileChosenAgainWhileWaiting()
        {
            string source = CreateFile("demo.mp4", "video");
            string file = await _deck.Files.ImportMediaAsync(source);

            Task removal;
            using (File.OpenRead(GetPath(file)))
            {
                removal = _deck.Files.RemoveUnusedFilesAsync(new Deck());
                await Task.Delay(100);
                Assert.Equal(file, await _deck.Files.ImportMediaAsync(source));
            }
            await removal;

            Assert.True(File.Exists(GetPath(file)));
        }

        [Fact]
        public async Task RemoveUnusedFiles_KeepsAFilePutInTheFolderByHand()
        {
            string path = WriteMedia("logo.png");
            await _deck.Files.ImportMediaAsync(path);

            await _deck.Files.RemoveUnusedFilesAsync(new Deck());

            Assert.True(File.Exists(path));
        }

        private string CreateFile(string name, string text)
        {
            string path = Path.Combine(Directory.CreateDirectory(Path.Combine(_sourceFolder, Guid.NewGuid().ToString("N"))).FullName, name);
            File.WriteAllText(path, text);
            return path;
        }

        private string WriteMedia(string name)
        {
            string path = GetPath($"media/{name}");
            Directory.CreateDirectory(Path.Combine(_deck.Folder, "media"));
            File.WriteAllText(path, name);
            return path;
        }

        private string GetPath(string file)
        {
            return Path.Combine(_deck.Folder, file.Replace('/', Path.DirectorySeparatorChar));
        }

        private Deck SaveAndLoad(params Section[] sections)
        {
            _deck.Store.Deck.Screens = sections.Select((s, i) => new Screen { Id = $"screen{i}", Root = s }).ToList();
            _deck.Files.Save(_deck.Store.Deck);
            return _deck.Files.Load();
        }

        private static List<Guid> GetProfiles(Deck deck)
        {
            return deck.Screens.SelectMany(s => SectionHelper.GetAll(s.Root)).OfType<WebSection>().Select(w => w.ProfileId).ToList();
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
    }
}
