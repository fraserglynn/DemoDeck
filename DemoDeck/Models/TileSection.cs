namespace DemoDeck.Models
{
    public abstract class TileSection : Section
    {
        public string Label { get; set; } = string.Empty;
        public string Colour { get; set; } = string.Empty;
        public string TapScreenId { get; set; } = string.Empty;
    }
}
