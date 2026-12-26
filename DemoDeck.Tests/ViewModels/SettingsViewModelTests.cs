using DemoDeck.Models;
using DemoDeck.Tests.Helpers;
using DemoDeck.ViewModels;

namespace DemoDeck.Tests.ViewModels
{
    public class SettingsViewModelTests : IDisposable
    {
        private readonly TestDeck _deck = new TestDeck();

        public void Dispose()
        {
            _deck.Dispose();
        }

        [Fact]
        public void Save_KeepsScreensAndAppearance()
        {
            SettingsViewModel settings = CreateSettings();
            settings.AddScreen.Execute(null);
            settings.Screens[1].MakeHome.Execute(null);
            settings.Screens[0].Delete.Execute(null);
            settings.Theme.Accent.Value = "#622650";
            settings.Theme.HomeButtonPosition = HomeButtonPosition.TopRight;
            settings.Theme.SectionGap = 0;
            settings.Theme.SectionCornerRadius = 30;

            settings.Save.Execute(null);

            Deck saved = _deck.Files.Load();
            Assert.Equal(2, saved.Screens.Count);
            Assert.Equal("product", saved.HomeScreenId);
            Assert.IsType<WebSection>(saved.Screens[0].Root);
            Assert.Equal("#622650", saved.Theme.Accent);
            Assert.Equal(HomeButtonPosition.TopRight, saved.Theme.HomeButtonPosition);
            Assert.Equal(0, saved.Theme.SectionGap);
            Assert.Equal(30, saved.Theme.SectionCornerRadius);
        }

        [Fact]
        public void Save_RejectsInvalidColours()
        {
            SettingsViewModel settings = CreateSettings();
            settings.Theme.Accent.Value = "purple-ish";

            settings.Save.Execute(null);

            Assert.Single(_deck.Dialogs.Errors);
            Assert.Equal(new DeckTheme().Accent, _deck.Store.Deck.Theme.Accent);
        }

        [Fact]
        public void Delete_LeavesTheHomeScreen()
        {
            SettingsViewModel settings = CreateSettings();

            settings.Screens[0].Delete.Execute(null);

            Assert.Equal(2, settings.Screens.Count);
        }

        [Fact]
        public void Cancel_OnlyAsksWhenSomethingChanged()
        {
            SettingsViewModel settings = CreateSettings();
            settings.Cancel.Execute(null);
            Assert.Equal(0, _deck.Dialogs.ConfirmCount);

            settings.Screens[0].Title = "Changed";
            settings.Cancel.Execute(null);
            Assert.Equal(1, _deck.Dialogs.ConfirmCount);
        }

        private SettingsViewModel CreateSettings()
        {
            return new SettingsViewModel(_deck.Store, _deck.Saver, _deck.Dialogs, new UpdateViewModel(_deck.Updates));
        }
    }
}
