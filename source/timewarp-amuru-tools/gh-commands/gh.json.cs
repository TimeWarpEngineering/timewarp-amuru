#region Purpose
// Source-generated JSON metadata for the typed gh results, so they deserialize under Native AOT.
// Task 152.
#endregion

#region Design
// gh writes camelCase field names. Unknown fields are skipped, so a newer gh that adds fields
// still parses. Empty stdout reads as no value rather than a JsonException.
#endregion

namespace TimeWarp.Amuru;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(List<GhWorkflowRun>))]
internal sealed partial class GhJsonContext : JsonSerializerContext;

internal static class GhJson
{
  internal static T? Deserialize<T>(string json, JsonTypeInfo<T> jsonTypeInfo)
  {
    return string.IsNullOrWhiteSpace(json) ? default : JsonSerializer.Deserialize(json, jsonTypeInfo);
  }
}
