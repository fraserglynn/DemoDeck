namespace DemoDeck.Models
{
    public class Screen
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public Section Root { get; set; } = new EmptySection();
    }
}
