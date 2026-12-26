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

            SplitSectionViewModel split = Assert.IsType<SplitSectionViewModel>(editor.Layout.Root);
            Assert.Same(web, split.First);
            Assert.Same(split.Second, editor.Layout.SelectedSection);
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

            Assert.Same(web, editor.Layout.Root);
            Assert.Null(web.Parent);
        }

        [Fact]
        public void Remove_EmptiesTheOnlySection()
        {
            ScreenEditorViewModel editor = _deck.CreateEditor("product");

            GetSelected(editor).Remove.Execute(null);

            Assert.Equal(SectionType.Empty, editor.Layout.SelectedType);
            Assert.IsType<EmptySection>(editor.Layout.Root.ToModel());
        }

        [Fact]
        public void ResetLayout_SharesSpaceEvenlyAndCanBeUndone()
        {
            ScreenEditorViewModel editor = _deck.CreateEditor("product");
            ContentSectionViewModel web = GetSelected(editor);
            web.SplitLeftRight.Execute(null);
            GetSelected(editor).SplitTopBottom.Execute(null);
            SplitSectionViewModel outer = Assert.IsType<SplitSectionViewModel>(editor.Layout.Root);
            SplitSectionViewModel inner = Assert.IsType<SplitSectionViewModel>(outer.Second);
            outer.Resize(0.2);
            inner.Resize(0.7);

            editor.Layout.ResetSizes.Execute(null);
            Assert.Equal(0.5, outer.Ratio);
            Assert.Equal(0.5, inner.Ratio);
            Assert.Same(web, outer.First);

            editor.Undo.Execute(null);
            SplitSectionViewModel restored = Assert.IsType<SplitSectionViewModel>(editor.Layout.Root);
            Assert.Equal(0.2, restored.Ratio);
            Assert.Equal(0.7, Assert.IsType<SplitSectionViewModel>(restored.Second).Ratio);
        }

        [Fact]
        public void ResetLayout_MakesEveryTileInARowTheSameSize()
        {
            ScreenEditorViewModel editor = _deck.CreateEditor("home");
            GetSelected(editor).SplitLeftRight.Execute(null);
            GetSelected(editor).SplitLeftRight.Execute(null);
            GetSelected(editor).SplitLeftRight.Execute(null);

            editor.Layout.ResetSizes.Execute(null);

            SplitSectionViewModel first = Assert.IsType<SplitSectionViewModel>(editor.Layout.Root);
            SplitSectionViewModel second = Assert.IsType<SplitSectionViewModel>(first.Second);
            SplitSectionViewModel third = Assert.IsType<SplitSectionViewModel>(second.Second);
            Assert.Equal(0.25, first.Ratio);
            Assert.Equal(0.3333, second.Ratio);
            Assert.Equal(0.5, third.Ratio);
        }

        [Fact]
        public void Undo_RestoresUnsavedMarkdown()
        {
            ScreenEditorViewModel editor = _deck.CreateEditor("home");
            editor.Layout.SelectedType = SectionType.Markdown;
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
            editor.Layout.SelectedType = SectionType.Markdown;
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
            editor.Layout.SelectedType = SectionType.Web;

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
            editor.Layout.SelectedType = SectionType.Web;

            editor.Save.Execute(null);

            Assert.Single(_deck.Dialogs.Errors);
            Assert.False(editor.IsSaved);
            File.Delete(_deck.Folder);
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
            Assert.NotNull(editor.Layout.SelectedSection);
            return editor.Layout.SelectedSection;
        }

        private static MarkdownContentViewModel GetMarkdown(ScreenEditorViewModel editor)
        {
            return Assert.IsType<MarkdownContentViewModel>(GetSelected(editor).Content);
        }
    }
}
