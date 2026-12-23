using DemoDeck.Stores;

namespace DemoDeck.Services
{
    public class NavigationService : INavigationService
    {
        private readonly DeckStore _deckStore;

        public event EventHandler? CurrentScreenChanged;

        public string CurrentScreenId { get; private set; } = string.Empty;

        public NavigationService(DeckStore deckStore)
        {
            _deckStore = deckStore;
        }

        public void GoTo(string screenId)
        {
            if (_deckStore.Deck.Screens.Any(s => s.Id == screenId))
            {
                CurrentScreenId = screenId;
                CurrentScreenChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public void GoHome()
        {
            GoTo(_deckStore.Deck.HomeScreenId);
        }
    }
}
