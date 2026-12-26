using DemoDeck.Models;
using DemoDeck.Resources;
using DemoDeck.Services;
using DemoDeck.Tests.Helpers;
using DemoDeck.ViewModels;
using DemoDeck.ViewModels.Sections;
using System.IO;
using System.Net.Http;

namespace DemoDeck.Tests.ViewModels
{
    public class MainViewModelTests : IDisposable
    {
        private readonly TestDeck _deck = new TestDeck();
        private readonly string _sourceFolder = Directory.CreateTempSubdirectory("DemoDeck.Tests").FullName;

        public void Dispose()
        {
            _deck.Dispose();
            Directory.Delete(_sourceFolder, true);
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
        public async Task Updating_AsksAboutUnsavedChangesOnce()
        {
            _deck.Updates.Update = new AppUpdate { Version = "1.1.0" };
            MainViewModel main = _deck.CreateMain();
            int requests = 0;
            main.CloseRequested += (_, _) => requests++;
            OpenEditor(main).OpenSettings.Execute(null);
            SettingsViewModel settings = Assert.IsType<SettingsViewModel>(main.Settings);
            settings.Screens[0].Title = "Changed";
            await settings.Updates.CheckAsync();

            _deck.Dialogs.ConfirmAnswer = false;
            await settings.Updates.UpdateAsync();
            Assert.Equal(0, _deck.Updates.InstallCount);
            Assert.Equal(0, requests);

            _deck.Dialogs.ConfirmAnswer = true;
            await settings.Updates.UpdateAsync();
            Assert.Equal(1, _deck.Updates.InstallCount);
            Assert.Equal(1, requests);
            Assert.True(main.CanClose());
            Assert.Equal(2, _deck.Dialogs.ConfirmCount);
        }

        [Fact]
        public async Task StartUpCheck_ShowsTheDownloadInSettings()
        {
            _deck.Updates.Update = new AppUpdate { Version = "1.1.0" };
            _deck.Updates.PendingDownload = new TaskCompletionSource();
            MainViewModel main = _deck.CreateMain();
            int requests = 0;
            main.CloseRequested += (_, _) => requests++;

            Task check = main.CheckForUpdateAsync();
            Assert.Equal(1, _deck.Dialogs.ConfirmCount);
            Assert.NotNull(main.Settings);
            Assert.True(main.Settings.Updates.IsBusy);
            Assert.Equal(string.Format(Strings.UpdateDownloading, 0), main.Settings.Updates.Status);

            _deck.Updates.PendingDownload.SetResult();
            await check;
            Assert.Equal(1, _deck.Updates.InstallCount);
            Assert.Equal(1, requests);
        }

        [Fact]
        public async Task StartUpCheck_CarriesOnIfTheAnswerIsNo()
        {
            _deck.Updates.Update = new AppUpdate { Version = "1.1.0" };
            _deck.Dialogs.ConfirmAnswer = false;
            MainViewModel main = _deck.CreateMain();

            await main.CheckForUpdateAsync();

            Assert.Equal(1, _deck.Dialogs.ConfirmCount);
            AssertIsPresentingWithoutUpdating(main);
        }

        [Fact]
        public async Task StartUpCheck_OnlyAsksIfThereIsAnUpdate()
        {
            MainViewModel main = _deck.CreateMain();
            await main.CheckForUpdateAsync();

            _deck.Updates.Error = new HttpRequestException();
            await main.CheckForUpdateAsync();

            _deck.Updates.Error = null;
            _deck.Updates.Update = new AppUpdate { Version = "1.1.0" };
            _deck.Updates.CanUpdate = false;
            await main.CheckForUpdateAsync();

            Assert.Equal(0, _deck.Dialogs.ConfirmCount);
            Assert.Empty(_deck.Dialogs.Errors);
            AssertIsPresentingWithoutUpdating(main);
        }

        [Fact]
        public async Task StartUpCheck_DoesNotInterruptEditing()
        {
            _deck.Updates.Update = new AppUpdate { Version = "1.1.0" };
            MainViewModel main = _deck.CreateMain();
            ScreenEditorViewModel editor = OpenEditor(main);

            await main.CheckForUpdateAsync();

            Assert.Equal(0, _deck.Dialogs.ConfirmCount);
            Assert.Same(editor, main.Editor);
        }

        [Fact]
        public void Exiting_AsksAboutUnsavedChanges()
        {
            MainViewModel main = _deck.CreateMain();
            int requests = 0;
            main.CloseRequested += (_, _) => requests++;
            ScreenEditorViewModel editor = OpenEditor(main);

            main.Exit.Execute(null);
            Assert.Equal(1, requests);
            Assert.True(main.CanClose());
            Assert.Equal(0, _deck.Dialogs.ConfirmCount);

            editor.Title = "Changed";
            _deck.Dialogs.ConfirmAnswer = false;
            Assert.False(main.CanClose());
            Assert.Equal(1, _deck.Dialogs.ConfirmCount);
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
            main.Editor.Layout.SelectedType = SectionType.Image;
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

        [Fact]
        public void NewScreens_CanBeLinkedToBeforeSaving()
        {
            MainViewModel main = _deck.CreateMain();
            string newId = AddNewScreenWithText(main, "Pricing", "Our prices");

            GetEditor(main).SelectedScreenId = "home";
            Assert.Equal("home", GetEditor(main).ScreenId);
            Assert.Equal(0, _deck.Dialogs.AskToSaveCount);
            Assert.Contains(GetEditor(main).Screens, s => s.Id == newId && s.Title == "Pricing");

            GetSelected(GetEditor(main)).TapTarget.Value = newId;
            GetEditor(main).Save.Execute(null);

            Deck saved = _deck.Files.Load();
            Assert.Equal(newId, Assert.IsType<EmptySection>(saved.Screens[0].Root).TapScreenId);
            Assert.Equal("Pricing", saved.Screens[2].Title);
            Assert.Equal("Our prices", _deck.Files.ReadMarkdown(Assert.IsType<MarkdownSection>(saved.Screens[2].Root).File));
            _deck.Navigation.GoTo(newId);
            Assert.Equal(newId, _deck.Navigation.CurrentScreenId);
        }

        [Fact]
        public void NewScreens_KeepTheirContentWhenReturnedTo()
        {
            MainViewModel main = _deck.CreateMain();
            string newId = AddNewScreenWithText(main, "Pricing", "Our prices");

            GetEditor(main).SelectedScreenId = "home";
            GetEditor(main).SelectedScreenId = newId;

            Assert.Equal("Pricing", GetEditor(main).Title);
            Assert.Equal("Our prices", Assert.IsType<MarkdownContentViewModel>(GetSelected(GetEditor(main)).Content).Text);
            Assert.Equal(2, _deck.Store.Deck.Screens.Count);
        }

        [Fact]
        public void NewScreens_AreDiscardedOnlyAfterConfirming()
        {
            MainViewModel main = _deck.CreateMain();
            AddNewScreenWithText(main, "Pricing", "Our prices");
            GetEditor(main).SelectedScreenId = "home";

            _deck.Dialogs.ConfirmAnswer = false;
            GetEditor(main).Cancel.Execute(null);
            Assert.NotNull(main.Editor);

            _deck.Dialogs.ConfirmAnswer = true;
            main.Editor.Cancel.Execute(null);
            Assert.Null(main.Editor);
            Assert.Equal(2, OpenEditor(main).Screens.Count);
        }

        [Theory]
        [InlineData(true, 3, false)]
        [InlineData(false, 2, false)]
        [InlineData(null, 2, true)]
        public void OpeningSettings_AsksAboutNewScreens(bool? answer, int expectedScreens, bool isStillEditing)
        {
            MainViewModel main = _deck.CreateMain();
            AddNewScreenWithText(main, "Pricing", "Our prices");
            GetEditor(main).SelectedScreenId = "home";
            _deck.Dialogs.SaveAnswer = answer;

            GetEditor(main).OpenSettings.Execute(null);

            Assert.Equal(1, _deck.Dialogs.AskToSaveCount);
            Assert.Equal(expectedScreens, _deck.Store.Deck.Screens.Count);
            Assert.Equal(isStillEditing, main.Editor != null);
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

        [Fact]
        public async Task CancellingAnEdit_RemovesFilesItAdded()
        {
            MainViewModel main = _deck.CreateMain();
            OpenEditor(main);
            string path = await ChooseImage(main, "photo.png");
            Assert.True(File.Exists(path));

            GetEditor(main).Cancel.Execute(null);

            AssertIsDeleted(path);
        }

        [Fact]
        public async Task SavingAnEdit_RemovesOnlyTheReplacedFile()
        {
            MainViewModel main = _deck.CreateMain();
            OpenEditor(main);
            string first = await ChooseImage(main, "first.png");
            GetEditor(main).Save.Execute(null);

            OpenEditor(main);
            string second = await ChooseImage(main, "second.png");
            GetEditor(main).Save.Execute(null);

            AssertIsDeleted(first);
            Assert.True(File.Exists(second));
        }

        [Fact]
        public async Task SwitchingScreens_KeepsFilesUsedByNewScreens()
        {
            MainViewModel main = _deck.CreateMain();
            OpenEditor(main).AddScreen.Execute(null);
            string path = await ChooseImage(main, "photo.png");

            GetEditor(main).SelectedScreenId = "home";
            await Task.Delay(200);
            Assert.True(File.Exists(path));

            GetEditor(main).Save.Execute(null);
            await Task.Delay(200);
            Assert.True(File.Exists(path));
        }

        [Fact]
        public void Settings_RemovesFilesOfADeletedScreen()
        {
            MainViewModel main = _deck.CreateMain();
            AddNewScreenWithText(main, "Pricing", "Our prices");
            GetEditor(main).Save.Execute(null);
            string path = Assert.Single(Directory.GetFiles(Path.Combine(_deck.Folder, "markdown")));
            OpenEditor(main).OpenSettings.Execute(null);
            Assert.NotNull(main.Settings);

            main.Settings.Screens[2].Delete.Execute(null);
            Assert.True(File.Exists(path));
            main.Settings.Save.Execute(null);

            AssertIsDeleted(path);
        }

        private async Task<string> ChooseImage(MainViewModel main, string name)
        {
            string source = Path.Combine(_sourceFolder, name);
            File.WriteAllText(source, name);
            _deck.Dialogs.FileToPick = source;
            GetEditor(main).Layout.SelectedType = SectionType.Image;
            ImageContentViewModel image = Assert.IsType<ImageContentViewModel>(GetSelected(GetEditor(main)).Content);
            await image.ChooseFileAsync();
            return Assert.IsType<string>(_deck.Files.GetFullPath(image.File));
        }

        private void AssertIsPresentingWithoutUpdating(MainViewModel main)
        {
            Assert.True(main.IsPresenting);
            Assert.True(_deck.Kiosk.IsLocked);
            Assert.Equal(0, _deck.Updates.DownloadCount);
        }

        // Unused files are deleted in the background.
        private static void AssertIsDeleted(string path)
        {
            Assert.True(SpinWait.SpinUntil(() => File.Exists(path) == false, 5000), path);
        }

        private string AddNewScreenWithText(MainViewModel main, string title, string text)
        {
            OpenEditor(main).AddScreen.Execute(null);
            ScreenEditorViewModel editor = GetEditor(main);
            editor.Title = title;
            editor.Layout.SelectedType = SectionType.Markdown;
            Assert.IsType<MarkdownContentViewModel>(GetSelected(editor).Content).Text = text;
            return editor.ScreenId;
        }

        private static ScreenEditorViewModel GetEditor(MainViewModel main)
        {
            Assert.NotNull(main.Editor);
            return main.Editor;
        }

        private static ContentSectionViewModel GetSelected(ScreenEditorViewModel editor)
        {
            Assert.NotNull(editor.Layout.SelectedSection);
            return editor.Layout.SelectedSection;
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
