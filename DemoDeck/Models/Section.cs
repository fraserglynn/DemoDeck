using System.Text.Json.Serialization;

namespace DemoDeck.Models
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(SplitSection), "split")]
    [JsonDerivedType(typeof(EmptySection), "empty")]
    [JsonDerivedType(typeof(MarkdownSection), "markdown")]
    [JsonDerivedType(typeof(WebSection), "web")]
    [JsonDerivedType(typeof(ImageSection), "image")]
    [JsonDerivedType(typeof(VideoSection), "video")]
    public abstract class Section
    {
    }
}
