using DemoDeck.Models;
using DemoDeck.Tests.Helpers;
using DemoDeck.ViewModels;
using DemoDeck.ViewModels.Sections;

namespace DemoDeck.Tests.ViewModels.Sections
{
    public class ContentSectionViewModelTests : IDisposable
    {
        private readonly TestDeck _deck = new TestDeck();

        public void Dispose()
        {
            _deck.Dispose();
        }

        public static TheoryData<TileSection> Tiles => new TheoryData<TileSection>
        {
            new EmptySection { TapScreenId = "product" },
            new MarkdownSection { File = "markdown/a.md", TapScreenId = "product" },
            new ImageSection { TapScreenId = "product" },
            new VideoSection { TapScreenId = "product" }
        };

        [Theory]
        [MemberData(nameof(Tiles))]
        public void Tap_GoesToTheScreen(TileSection section)
        {
            Create(section).Tap.Execute(null);

            Assert.Equal("product", _deck.Navigation.CurrentScreenId);
        }

        [Fact]
        public void Tap_DoesNothingWithoutAScreen()
        {
            _deck.Navigation.GoHome();
            ContentSectionViewModel section = Create(new ImageSection());

            section.Tap.Execute(null);

            Assert.False(section.IsTile);
            Assert.Equal("home", _deck.Navigation.CurrentScreenId);
        }

        [Fact]
        public void Tap_DoesNothingWhileEditing()
        {
            _deck.Navigation.GoHome();
            ScreenEditorViewModel editor = _deck.CreateEditor("home");
            Assert.NotNull(editor.Layout.SelectedSection);
            editor.Layout.SelectedSection.TapTarget.Value = "product";

            editor.Layout.SelectedSection.Tap.Execute(null);

            Assert.Equal("home", _deck.Navigation.CurrentScreenId);
        }

        [Fact]
        public void ChangingType_KeepsTheTileOptions()
        {
            ScreenEditorViewModel editor = _deck.CreateEditor("home");
            Assert.NotNull(editor.Layout.SelectedSection);
            editor.Layout.SelectedSection.Label = "Pricing";
            editor.Layout.SelectedSection.TapTarget.Value = "product";

            editor.Layout.SelectedType = SectionType.Video;

            VideoSection video = Assert.IsType<VideoSection>(editor.Layout.Root.ToModel());
            Assert.Equal("Pricing", video.Label);
            Assert.Equal("product", video.TapScreenId);
        }

        [Fact]
        public void ChoosingDoNothing_ClearsTheScreenAndCanBeUndone()
        {
            ScreenEditorViewModel editor = _deck.CreateEditor("home");
            Assert.NotNull(editor.Layout.SelectedSection);
            Assert.True(editor.Layout.SelectedSection.TapTarget.IsOff);
            editor.Layout.SelectedSection.TapTarget.IsOn = true;
            Assert.False(editor.IsChanged);
            editor.Layout.SelectedSection.TapTarget.Value = "product";

            editor.Layout.SelectedSection.TapTarget.IsOff = true;
            Assert.False(editor.Layout.SelectedSection.TapTarget.IsOn);
            Assert.Equal("", editor.Layout.SelectedSection.TapTarget.Value);

            editor.Undo.Execute(null);
            Assert.True(editor.Layout.SelectedSection.TapTarget.IsOn);
            Assert.Equal("product", editor.Layout.SelectedSection.TapTarget.Value);
        }

        [Fact]
        public void ClearingARadioButton_KeepsTheScreen()
        {
            ContentSectionViewModel section = Create(new ImageSection { TapScreenId = "product" });

            section.TapTarget.IsOn = false;

            Assert.True(section.TapTarget.IsOn);
            Assert.Equal("product", section.TapTarget.Value);
        }

        [Fact]
        public void WebPages_CannotBeTiles()
        {
            ScreenEditorViewModel editor = _deck.CreateEditor("home");
            Assert.NotNull(editor.Layout.SelectedSection);
            editor.Layout.SelectedSection.TapTarget.Value = "product";

            editor.Layout.SelectedType = SectionType.Web;

            Assert.False(editor.Layout.SelectedSection.IsTile);
        }

        [Fact]
        public void Tiles_UseTheAccentUnlessTheyHaveAColour()
        {
            Assert.True(Create(new ImageSection { TapScreenId = "product" }).UsesAccent);
            Assert.False(Create(new ImageSection()).UsesAccent);

            ContentSectionViewModel coloured = Create(new ImageSection { TapScreenId = "product", Colour = "#123456" });
            Assert.False(coloured.UsesAccent);
            Assert.True(coloured.IsColoured);
        }

        [Fact]
        public void Markdown_CanBeATileButNotColoured()
        {
            ContentSectionViewModel section = Create(new MarkdownSection { TapScreenId = "product", Colour = "#123456" });

            Assert.True(section.IsTile);
            Assert.False(section.CanHaveColour);
            Assert.False(section.IsColoured);
        }

        private ContentSectionViewModel Create(Section section)
        {
            return Assert.IsType<ContentSectionViewModel>(_deck.SectionFactory.Create(section, null));
        }
    }
}
