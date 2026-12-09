#region Purpose
// Source-generated JSON metadata for the typed gh results, so they deserialize under Native AOT.
// Task 152.
#endregion

#region Design
// gh writes camelCase field names. Unknown fields are skipped, so a newer gh that adds fields
// still parses. Empty stdout reads as no value rather than a JsonException.
#endregion

namespace TimeWarp.Amuru;

internal sealed class GhAuthStatusDocument
{
  public Dictionary<string, List<GhAuthAccount>>? Hosts { get; init; }
}

internal sealed class GhAuthAccount
{
  public string? State { get; init; }

  public bool Active { get; init; }

  public string? Host { get; init; }

  public string? Login { get; init; }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(List<GhWorkflowRun>))]
[JsonSerializable(typeof(GhPullRequest))]
[JsonSerializable(typeof(GhAuthStatusDocument))]
internal sealed partial class GhJsonContext : JsonSerializerContext;

internal static class GhJson
{
  internal static T? Deserialize<T>(string json, JsonTypeInfo<T> jsonTypeInfo)
  {
    return string.IsNullOrWhiteSpace(json) ? default : JsonSerializer.Deserialize(json, jsonTypeInfo);
  }
}
