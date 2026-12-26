using System.Text.Json.Serialization;

namespace DemoDeck.Models
{
    public class GitHubRelease
    {
        [JsonPropertyName("tag_name")]
        public string TagName { get; set; } = string.Empty;
        public string? Body { get; set; }
        public List<GitHubAsset> Assets { get; set; } = new List<GitHubAsset>();
    }
}
