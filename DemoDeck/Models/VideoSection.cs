namespace DemoDeck.Models
{
    public class VideoSection : TileSection
    {
        public string File { get; set; } = string.Empty;
        public bool AutoPlay { get; set; } = true;
        public bool Loop { get; set; } = true;
        public bool Muted { get; set; } = true;
    }
}
