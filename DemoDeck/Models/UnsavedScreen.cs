namespace DemoDeck.Models
{
    public class UnsavedScreen
    {
        public Screen Screen { get; set; } = new Screen();
        public Dictionary<string, string> Markdown { get; set; } = new Dictionary<string, string>();
    }
}
