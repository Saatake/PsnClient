using System.Text.Json;
using System.Text.Json.Serialization;

namespace PsnClient.Internal;

internal static class PsnJsonOptions
{
    public static JsonSerializerOptions Default { get; } = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };
}
