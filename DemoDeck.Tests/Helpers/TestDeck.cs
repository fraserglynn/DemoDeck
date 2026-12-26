using DemoDeck.Models;
using DemoDeck.Services;
using DemoDeck.Stores;
using DemoDeck.Tests.Services;
using DemoDeck.ViewModels;
using System.IO;

namespace DemoDeck.Tests.Helpers
{
    public class TestDeck : IDisposable
    {
        public string Folder { get; } = Path.Combine(Path.GetTempPath(), "DemoDeck.Tests", Guid.NewGuid().ToString("N"));
        public DeckStore Store { get; } = new DeckStore();
        public DeckFileService Files { get; }
        public DeckSaveService Saver { get; }
        public TestCaptureDeviceService Devices { get; } = new TestCaptureDeviceService();
        public TestDialogService Dialogs { get; } = new TestDialogService();
        public TestKioskService Kiosk { get; } = new TestKioskService();
        public TestThemeService Theme { get; } = new TestThemeService();
        public TestUpdateService Updates { get; } = new TestUpdateService();
        public NavigationService Navigation { get; }
        public SectionViewModelFactory SectionFactory { get; }

        public TestDeck()
        {
            Files = new DeckFileService(Folder);
            Saver = new DeckSaveService(Store, Files, Dialogs);
            Navigation = new NavigationService(Store);
            SectionFactory = new SectionViewModelFactory(Devices, Files, Dialogs, new MarkdownRenderer(Files), Navigation, new WebEnvironmentService());

            Store.Deck.Screens.Add(new Screen { Id = "home", Title = "Home" });
            Store.Deck.Screens.Add(new Screen { Id = "product", Title = "Product", Root = new WebSection { Url = "example.com", ProfileId = Guid.NewGuid() } });
            Store.Deck.HomeScreenId = "home";
        }

        public ScreenEditorViewModel CreateEditor(string screenId)
        {
            Screen screen = Store.Deck.Screens.First(s => s.Id == screenId);
            return new ScreenEditorViewModel(screen, new List<ScreenDraft>(), Store, Saver, Dialogs, SectionFactory);
        }

        public MainViewModel CreateMain()
        {
            MainViewModel main = new MainViewModel(Store, Saver, Dialogs, Kiosk, Navigation, SectionFactory, Theme, Updates);
            main.Start();
            return main;
        }

        public void Dispose()
        {
            if (Directory.Exists(Folder))
            {
                Directory.Delete(Folder, true);
            }
        }
    }
}
