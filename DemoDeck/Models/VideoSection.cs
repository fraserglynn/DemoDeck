namespace DemoDeck.Models
{
    public class VideoSection : FileSection
    {
        public bool AutoPlay { get; set; } = true;
        public bool Loop { get; set; } = true;
        public bool Muted { get; set; } = true;
    }
}
