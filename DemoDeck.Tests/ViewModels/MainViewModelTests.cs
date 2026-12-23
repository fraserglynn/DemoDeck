using DemoDeck.Models;
using DemoDeck.Services;
using DemoDeck.Tests.Helpers;
using DemoDeck.ViewModels;

namespace DemoDeck.Tests.ViewModels
{
    public class MainViewModelTests : IDisposable
    {
        private readonly TestDeck _deck = new TestDeck();

        public void Dispose()
        {
            _deck.Dispose();
        }

        [Fact]
        public void Start_ShowsHomeAndLocks()
        {
            MainViewModel main = _deck.CreateMain();

            Assert.Equal("home", Assert.Single(main.OpenScreens).Id);
            Assert.False(main.IsHomeButtonVisible);
            Assert.True(_deck.Kiosk.IsLocked);
            Assert.NotNull(_deck.Theme.AppliedTheme);
        }

        [Fact]
        public void Navigating_KeepsScreensOpen()
        {
            MainViewModel main = _deck.CreateMain();
            _deck.Navigation.GoTo("product");
            ScreenViewModel product = main.OpenScreens[1];
            Assert.True(main.IsHomeButtonVisible);

            main.GoHome.Execute(null);
            Assert.False(product.IsActive);

            _deck.Navigation.GoTo("product");
            Assert.Same(product, main.OpenScreens[1]);
            Assert.True(product.IsActive);
        }

        [Fact]
        public void Navigating_IgnoresMissingScreens()
        {
            MainViewModel main = _deck.CreateMain();

            _deck.Navigation.GoTo("missing");

            Assert.Equal("home", _deck.Navigation.CurrentScreenId);
            Assert.True(main.OpenScreens[0].IsActive);
        }

        [Fact]
        public void Editing_UnlocksUntilItEnds()
        {
            MainViewModel main = _deck.CreateMain();

            _deck.Kiosk.Press(KioskShortcut.Edit);
            Assert.NotNull(main.Editor);
            Assert.False(_deck.Kiosk.IsLocked);

            _deck.Kiosk.Press(KioskShortcut.Edit);
            Assert.Null(main.Editor);
            Assert.True(_deck.Kiosk.IsLocked);
        }

        [Fact]
        public void SavingAnEdit_RebuildsOnlyThatScreen()
        {
            MainViewModel main = _deck.CreateMain();
            _deck.Navigation.GoTo("product");
            ScreenViewModel product = main.OpenScreens[1];
            main.GoHome.Execute(null);

            _deck.Kiosk.Press(KioskShortcut.Edit);
            Assert.NotNull(main.Editor);
            main.Editor.SelectedType = SectionType.Image;
            main.Editor.Save.Execute(null);

            Assert.Contains(product, main.OpenScreens);
            ScreenViewModel home = main.OpenScreens.Single(s => s.IsActive);
            Assert.IsType<ImageSection>(home.Root.ToModel());
        }

        [Fact]
        public void CancellingAnEdit_KeepsTheOpenScreen()
        {
            MainViewModel main = _deck.CreateMain();
            ScreenViewModel home = main.OpenScreens[0];

            _deck.Kiosk.Press(KioskShortcut.Edit);
            _deck.Kiosk.Press(KioskShortcut.Edit);

            Assert.Same(home, main.OpenScreens[0]);
        }

        [Theory]
        [InlineData(true, "product", "Changed")]
        [InlineData(false, "product", "Home")]
        [InlineData(null, "home", "Home")]
        public void SwitchingScreens_SavesDiscardsOrStays(bool? answer, string expectedScreen, string expectedTitle)
        {
            MainViewModel main = _deck.CreateMain();
            _deck.Dialogs.SaveAnswer = answer;
            ScreenEditorViewModel editor = OpenEditor(main);
            editor.Title = "Changed";

            editor.SelectedScreenId = "product";

            Assert.Equal(expectedScreen, main.Editor?.ScreenId);
            Assert.Equal(expectedScreen, _deck.Navigation.CurrentScreenId);
            Assert.Equal(expectedTitle, _deck.Store.Deck.Screens[0].Title);
            Assert.False(_deck.Kiosk.IsLocked);
        }

        [Fact]
        public void SwitchingScreens_DoesNotAskWithoutChanges()
        {
            MainViewModel main = _deck.CreateMain();

            OpenEditor(main).SelectedScreenId = "product";

            Assert.Equal("product", main.Editor?.ScreenId);
            Assert.Equal(0, _deck.Dialogs.AskToSaveCount);
        }

        [Fact]
        public void AddingAScreen_KeepsItOnlyWhenSaved()
        {
            MainViewModel main = _deck.CreateMain();
            OpenEditor(main).AddScreen.Execute(null);
            Assert.NotNull(main.Editor);
            main.Editor.Cancel.Execute(null);

            Assert.Equal(2, _deck.Store.Deck.Screens.Count);
            Assert.Equal("home", _deck.Navigation.CurrentScreenId);

            OpenEditor(main).AddScreen.Execute(null);
            Assert.NotNull(main.Editor);
            main.Editor.Title = "Pricing";
            main.Editor.Save.Execute(null);

            Assert.Equal("Pricing", _deck.Files.Load().Screens[2].Title);
            Assert.Equal(_deck.Store.Deck.Screens[2].Id, _deck.Navigation.CurrentScreenId);
            Assert.True(_deck.Kiosk.IsLocked);
        }

        [Theory]
        [InlineData(true, "Changed", false)]
        [InlineData(false, "Home", false)]
        [InlineData(null, "Home", true)]
        public void OpeningSettings_SavesDiscardsOrStays(bool? answer, string expectedTitle, bool isStillEditing)
        {
            MainViewModel main = _deck.CreateMain();
            _deck.Dialogs.SaveAnswer = answer;
            ScreenEditorViewModel editor = OpenEditor(main);
            editor.Title = "Changed";

            editor.OpenSettings.Execute(null);

            Assert.Equal(expectedTitle, _deck.Store.Deck.Screens[0].Title);
            Assert.Equal(isStillEditing, main.Editor != null);
            Assert.Equal(isStillEditing, main.Settings == null);
            Assert.False(_deck.Kiosk.IsLocked);
        }

        [Fact]
        public void CancellingSettings_ReturnsToTheEditor()
        {
            MainViewModel main = _deck.CreateMain();
            _deck.Navigation.GoTo("product");
            OpenEditor(main).OpenSettings.Execute(null);
            Assert.NotNull(main.Settings);

            main.Settings.Cancel.Execute(null);

            Assert.Null(main.Settings);
            Assert.Equal("product", main.Editor?.ScreenId);
            Assert.False(_deck.Kiosk.IsLocked);
        }

        private ScreenEditorViewModel OpenEditor(MainViewModel main)
        {
            _deck.Kiosk.Press(KioskShortcut.Edit);
            Assert.NotNull(main.Editor);
            return main.Editor;
        }

        [Fact]
        public void Settings_CanOpenANewScreenForEditing()
        {
            MainViewModel main = _deck.CreateMain();
            OpenEditor(main).OpenSettings.Execute(null);
            Assert.NotNull(main.Settings);
            main.Settings.AddScreen.Execute(null);

            main.Settings.Screens[2].Edit.Execute(null);

            Assert.Null(main.Settings);
            Assert.NotNull(main.Editor);
            Assert.Equal(_deck.Store.Deck.Screens[2].Id, main.Editor.ScreenId);
            Assert.False(_deck.Kiosk.IsLocked);
        }

        [Fact]
        public void Settings_LeavesADeletedScreen()
        {
            MainViewModel main = _deck.CreateMain();
            _deck.Navigation.GoTo("product");
            OpenEditor(main).OpenSettings.Execute(null);
            Assert.NotNull(main.Settings);

            main.Settings.Screens[1].Delete.Execute(null);
            main.Settings.Save.Execute(null);

            Assert.Equal("home", Assert.Single(main.OpenScreens).Id);
            Assert.Equal("home", _deck.Navigation.CurrentScreenId);
        }
    }
}
