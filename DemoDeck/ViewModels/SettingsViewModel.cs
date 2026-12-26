using DemoDeck.Helpers;
using DemoDeck.Models;
using DemoDeck.Resources;
using DemoDeck.Services;
using DemoDeck.Stores;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace DemoDeck.ViewModels
{
    public class SettingsViewModel : EditModeViewModel
    {
        private readonly DeckStore _deckStore;
        private readonly IDeckSaveService _deckSaveService;
        private readonly IDialogService _dialogService;
        private readonly string _original;

        public string? ScreenToEdit { get; private set; }
        public ThemeViewModel Theme { get; }
        public ObservableCollection<ScreenItemViewModel> Screens { get; } = new ObservableCollection<ScreenItemViewModel>();
        public UpdateViewModel Updates { get; }

        protected override bool HasUnsavedChanges => CreateState() != _original;

        public ICommand AddScreen => new RelayCommand(CreateScreen);

        public SettingsViewModel(DeckStore deckStore, IDeckSaveService deckSaveService, IDialogService dialogService, IUpdateService updateService) : base(dialogService)
        {
            _deckStore = deckStore;
            _deckSaveService = deckSaveService;
            _dialogService = dialogService;
            Updates = new UpdateViewModel(updateService);

            Deck deck = deckStore.Deck;
            Theme = new ThemeViewModel(deck.Theme);
            foreach (Screen screen in deck.Screens)
            {
                Screens.Add(new ScreenItemViewModel(screen, screen.Id == deck.HomeScreenId, this));
            }

            _original = CreateState();
        }

        public void EditScreen(ScreenItemViewModel item)
        {
            ScreenToEdit = item.Id;
            if (SaveAndClose() == false)
            {
                ScreenToEdit = null;
            }
        }

        public void MakeHome(ScreenItemViewModel item)
        {
            foreach (ScreenItemViewModel screen in Screens)
            {
                screen.IsHome = screen == item;
            }
        }

        public void DeleteScreen(ScreenItemViewModel item)
        {
            if (item.IsHome == false && _dialogService.Confirm(string.Format(Strings.DeleteScreen, item.Title)))
            {
                Screens.Remove(item);
            }
        }

        protected override bool SaveChanges()
        {
            if (Theme.IsValid == false)
            {
                _dialogService.ShowError(Strings.InvalidColour);
                return false;
            }
            return _deckSaveService.Save(ApplyChanges);
        }

        private void CreateScreen()
        {
            Screens.Add(new ScreenItemViewModel(ScreenHelper.Create(Strings.NewScreenTitle), false, this));
        }

        private void ApplyChanges(Deck deck)
        {
            deck.HomeScreenId = Screens.First(s => s.IsHome).Id;
            deck.Theme = Theme.ToModel();
            deck.Screens = Screens.Select(s => s.ToModel()).ToList();
        }

        private string CreateState()
        {
            Deck deck = JsonHelper.Clone(_deckStore.Deck);
            ApplyChanges(deck);
            return JsonHelper.Serialize(deck);
        }
    }
}
