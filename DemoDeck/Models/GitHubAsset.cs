using System.Text.Json.Serialization;

namespace DemoDeck.Models
{
    public class GitHubAsset
    {
        public string Name { get; set; } = string.Empty;
        public string? Digest { get; set; }
        [JsonPropertyName("browser_download_url")]
        public string DownloadUrl { get; set; } = string.Empty;
    }
}
