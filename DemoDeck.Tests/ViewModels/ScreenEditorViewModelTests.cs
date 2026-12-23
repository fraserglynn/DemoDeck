using DemoDeck.Models;
using DemoDeck.Tests.Helpers;
using DemoDeck.ViewModels;
using DemoDeck.ViewModels.Sections;
using System.IO;

namespace DemoDeck.Tests.ViewModels
{
    public class ScreenEditorViewModelTests : IDisposable
    {
        private readonly TestDeck _deck = new TestDeck();

        public void Dispose()
        {
            _deck.Dispose();
        }

        [Fact]
        public void Split_KeepsTheSectionAndSelectsTheNewOne()
        {
            ScreenEditorViewModel editor = _deck.CreateEditor("product");
            ContentSectionViewModel web = GetSelected(editor);

            web.SplitLeftRight.Execute(null);

            SplitSectionViewModel split = Assert.IsType<SplitSectionViewModel>(editor.Root);
            Assert.Same(web, split.First);
            Assert.Same(split.Second, editor.SelectedSection);
            Assert.False(web.IsSelected);
        }

        [Fact]
        public void Remove_GivesTheSpaceToTheRemainingSection()
        {
            ScreenEditorViewModel editor = _deck.CreateEditor("product");
            ContentSectionViewModel web = GetSelected(editor);
            web.SplitLeftRight.Execute(null);
            ContentSectionViewModel second = GetSelected(editor);
            second.SplitTopBottom.Execute(null);

            second.Remove.Execute(null);
            GetSelected(editor).Remove.Execute(null);

            Assert.Same(web, editor.Root);
            Assert.Null(web.Parent);
        }

        [Fact]
        public void Remove_EmptiesTheOnlySection()
        {
            ScreenEditorViewModel editor = _deck.CreateEditor("product");

            GetSelected(editor).Remove.Execute(null);

            Assert.Equal(SectionType.Empty, editor.SelectedType);
            Assert.IsType<EmptySection>(editor.Root.ToModel());
        }

        [Fact]
        public void Undo_RestoresUnsavedMarkdown()
        {
            ScreenEditorViewModel editor = _deck.CreateEditor("home");
            editor.SelectedType = SectionType.Markdown;
            GetMarkdown(editor).Text = "Hello";
            GetSelected(editor).SplitLeftRight.Execute(null);

            editor.Undo.Execute(null);
            Assert.Equal("Hello", GetMarkdown(editor).Text);

            editor.Undo.Execute(null);
            Assert.Equal("", GetMarkdown(editor).Text);

            editor.Redo.Execute(null);
            Assert.Equal("Hello", GetMarkdown(editor).Text);
        }

        [Fact]
        public void Save_WritesTheScreenAndItsMarkdown()
        {
            ScreenEditorViewModel editor = _deck.CreateEditor("home");
            editor.Title = "Welcome";
            editor.SelectedType = SectionType.Markdown;
            GetMarkdown(editor).Text = "Hello";

            editor.Save.Execute(null);

            Screen saved = _deck.Files.Load().Screens[0];
            MarkdownSection section = Assert.IsType<MarkdownSection>(saved.Root);
            Assert.Equal("Welcome", saved.Title);
            Assert.Equal("Hello", _deck.Files.ReadMarkdown(section.File));
            Assert.True(editor.IsSaved);
        }

        [Fact]
        public void Cancel_AsksFirstAndSavesNothing()
        {
            ScreenEditorViewModel editor = _deck.CreateEditor("home");
            bool isClosed = false;
            editor.Closed += (_, _) => isClosed = true;
            editor.SelectedType = SectionType.Web;

            _deck.Dialogs.ConfirmAnswer = false;
            editor.Cancel.Execute(null);
            Assert.False(isClosed);

            _deck.Dialogs.ConfirmAnswer = true;
            editor.Cancel.Execute(null);
            Assert.True(isClosed);
            Assert.False(Directory.Exists(_deck.Folder));
            Assert.IsType<EmptySection>(_deck.Store.Deck.Screens[0].Root);
        }

        [Fact]
        public void Save_StaysOpenWhenTheDeckCannotBeWritten()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_deck.Folder) ?? string.Empty);
            File.WriteAllText(_deck.Folder, "a file where the folder should be");
            ScreenEditorViewModel editor = _deck.CreateEditor("home");
            editor.SelectedType = SectionType.Web;

            editor.Save.Execute(null);

            Assert.Single(_deck.Dialogs.Errors);
            Assert.False(editor.IsSaved);
            File.Delete(_deck.Folder);
        }

        [Fact]
        public void AddLinkedScreen_IsSavedWithTheSection()
        {
            ScreenEditorViewModel editor = _deck.CreateEditor("home");
            GetSelected(editor).Label = "Pricing";

            editor.AddLinkedScreen.Execute(null);
            Assert.Equal(2, _deck.Store.Deck.Screens.Count);
            editor.Save.Execute(null);

            Screen added = _deck.Files.Load().Screens[2];
            Assert.Equal("Pricing", added.Title);
            TileSection home = Assert.IsAssignableFrom<TileSection>(_deck.Files.Load().Screens[0].Root);
            Assert.Equal(home.TapScreenId, added.Id);
        }

        [Fact]
        public void AddLinkedScreen_CanBeUndoneAndRedone()
        {
            ScreenEditorViewModel editor = _deck.CreateEditor("home");
            GetSelected(editor).TapScreenId = "product";
            editor.AddLinkedScreen.Execute(null);

            editor.Undo.Execute(null);
            Assert.Equal(2, editor.Screens.Count);
            Assert.Equal("product", GetSelected(editor).TapScreenId);

            editor.Redo.Execute(null);
            Assert.Equal(editor.Screens[2].Id, GetSelected(editor).TapScreenId);

            editor.Undo.Execute(null);
            editor.Save.Execute(null);
            Assert.Equal(2, _deck.Files.Load().Screens.Count);
        }

        [Fact]
        public void Title_UpdatesTheScreenList()
        {
            ScreenEditorViewModel editor = _deck.CreateEditor("home");

            editor.Title = "Welcome";

            Assert.Equal("Welcome", editor.Screens[0].Title);
        }

        private static ContentSectionViewModel GetSelected(ScreenEditorViewModel editor)
        {
            Assert.NotNull(editor.SelectedSection);
            return editor.SelectedSection;
        }

        private static MarkdownContentViewModel GetMarkdown(ScreenEditorViewModel editor)
        {
            return Assert.IsType<MarkdownContentViewModel>(GetSelected(editor).Content);
        }
    }
}
