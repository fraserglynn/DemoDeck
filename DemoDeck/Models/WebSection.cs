namespace DemoDeck.Models
{
    public class WebSection : Section
    {
        public string Url { get; set; } = string.Empty;
        public List<string> AllowedSites { get; set; } = new List<string>();
        public string Camera { get; set; } = string.Empty;
        public string Microphone { get; set; } = string.Empty;
        public bool ShareSiteData { get; set; }
        public Guid ProfileId { get; set; }
    }
}
