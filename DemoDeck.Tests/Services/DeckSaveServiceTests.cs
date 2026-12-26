using DemoDeck.Models;
using DemoDeck.Tests.Helpers;
using System.IO;

namespace DemoDeck.Tests.Services
{
    public class DeckSaveServiceTests : IDisposable
    {
        private readonly TestDeck _deck = new TestDeck();

        public void Dispose()
        {
            _deck.Dispose();
        }

        [Fact]
        public void Save_ChangesOnlyWhatItIsAskedTo()
        {
            _deck.Store.Deck.Theme.TextSize = 40;

            Assert.True(_deck.Saver.Save(d => d.HomeScreenId = "product"));

            Deck saved = _deck.Files.Load();
            Assert.Equal("product", saved.HomeScreenId);
            Assert.Equal(40, saved.Theme.TextSize);
            Assert.Equal(new[] { "home", "product" }, saved.Screens.Select(s => s.Id));
            Assert.Equivalent(saved, _deck.Store.Deck, true);
        }

        [Fact]
        public void SaveScreens_ReplacesAndAddsScreensWithTheirMarkdown()
        {
            ScreenDraft changed = new ScreenDraft { Screen = new Screen { Id = "home", Title = "Changed" } };
            ScreenDraft added = new ScreenDraft { Screen = new Screen { Id = "new", Root = new MarkdownSection { File = "markdown/new.md" } } };
            added.Markdown["markdown/new.md"] = "Hello";

            Assert.True(_deck.Saver.SaveScreens(new[] { changed, added }));

            Deck saved = _deck.Files.Load();
            Assert.Equal(new[] { "home", "product", "new" }, saved.Screens.Select(s => s.Id));
            Assert.Equal("Changed", saved.Screens[0].Title);
            Assert.Equal("Hello", _deck.Files.ReadMarkdown("markdown/new.md"));
        }

        [Fact]
        public void Save_KeepsTheDeckAsItWasWhenItCannotBeWritten()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_deck.Folder) ?? string.Empty);
            File.WriteAllText(_deck.Folder, "a file where the folder should be");

            Assert.False(_deck.Saver.Save(d => d.HomeScreenId = "product"));

            Assert.Equal("home", _deck.Store.Deck.HomeScreenId);
            Assert.Single(_deck.Dialogs.Errors);
            File.Delete(_deck.Folder);
        }
    }
}
