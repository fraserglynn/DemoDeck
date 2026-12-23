using System.Text.Json;
using System.Text.Json.Serialization;

namespace DemoDeck.Helpers
{
    public static class JsonHelper
    {
        private static readonly JsonSerializerOptions _options = CreateOptions();

        public static string Serialize<T>(T value)
        {
            return JsonSerializer.Serialize(value, _options);
        }

        public static T Deserialize<T>(string json)
        {
            return JsonSerializer.Deserialize<T>(json, _options) ?? throw new JsonException();
        }

        public static T Clone<T>(T value)
        {
            return Deserialize<T>(Serialize(value));
        }

        private static JsonSerializerOptions CreateOptions()
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                AllowTrailingCommas = true,
                ReadCommentHandling = JsonCommentHandling.Skip,
                AllowOutOfOrderMetadataProperties = true,
                RespectNullableAnnotations = true
            };
            options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
            return options;
        }
    }
}
