namespace DemoDeck.Models
{
    public class Deck
    {
        public string HomeScreenId { get; set; } = string.Empty;
        public DeckTheme Theme { get; set; } = new DeckTheme();
        public List<Screen> Screens { get; set; } = new List<Screen>();
    }
}
