using DemoDeck.Helpers;
using DemoDeck.Models;
using DemoDeck.Resources;
using DemoDeck.Stores;
using System.IO;

namespace DemoDeck.Services
{
    public class DeckSaveService : IDeckSaveService
    {
        private readonly DeckStore _deckStore;
        private readonly IDeckFileService _deckFileService;
        private readonly IDialogService _dialogService;

        public DeckSaveService(DeckStore deckStore, IDeckFileService deckFileService, IDialogService dialogService)
        {
            _deckStore = deckStore;
            _deckFileService = deckFileService;
            _dialogService = dialogService;
        }

        public bool Save(Action<Deck> applyChanges)
        {
            return Save(applyChanges, new List<ScreenDraft>());
        }

        public bool SaveScreens(IReadOnlyCollection<ScreenDraft> screens)
        {
            return Save(deck => ApplyScreens(deck, screens), screens);
        }

        public Task RemoveUnusedFilesAsync()
        {
            return _deckFileService.RemoveUnusedFilesAsync(_deckStore.Deck);
        }

        // Changing a copy of the whole deck keeps everything in it that isn't being changed.
        private bool Save(Action<Deck> applyChanges, IReadOnlyCollection<ScreenDraft> screens)
        {
            Deck deck = JsonHelper.Clone(_deckStore.Deck);
            applyChanges(deck);

            try
            {
                foreach (KeyValuePair<string, string> markdown in screens.SelectMany(s => s.Markdown))
                {
                    _deckFileService.WriteMarkdown(markdown.Key, markdown.Value);
                }
                _deckFileService.Save(deck);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                _dialogService.ShowError(string.Format(Strings.SaveFailed, exception.Message));
                return false;
            }

            _deckStore.Deck = deck;
            return true;
        }

        private static void ApplyScreens(Deck deck, IReadOnlyCollection<ScreenDraft> screens)
        {
            foreach (Screen screen in screens.Select(s => s.Screen))
            {
                int index = deck.Screens.FindIndex(s => s.Id == screen.Id);
                if (index >= 0)
                {
                    deck.Screens[index] = screen;
                }
                else
                {
                    deck.Screens.Add(screen);
                }
            }
        }
    }
}
