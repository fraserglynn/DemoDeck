namespace DemoDeck.Models
{
    public class EditState
    {
        public string Title { get; set; } = string.Empty;
        public Section Root { get; set; } = new EmptySection();
        public Dictionary<string, string> Markdown { get; set; } = new Dictionary<string, string>();
    }
}
