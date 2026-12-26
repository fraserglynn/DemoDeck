namespace DemoDeck.Models
{
    public class AppUpdate
    {
        public string Version { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string DownloadUrl { get; set; } = string.Empty;
        public string Checksum { get; set; } = string.Empty;
    }
}
