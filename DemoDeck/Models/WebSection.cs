namespace DemoDeck.Models
{
    public class WebSection : Section
    {
        public string Url { get; set; } = string.Empty;
        public List<string> AllowedSites { get; set; } = new List<string>();
    }
}
