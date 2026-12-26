#region Purpose
// Read and write newline-delimited JSON-RPC frames.
#endregion

#region Design
// Result text and server ids outlive the document.
// Server ids retain their JSON token so a number never becomes a string in the reply.
// The frame writer controls indentation even when the caller prefers indented JSON.
#endregion

namespace TimeWarp.Amuru.JsonRpc;

internal abstract class JsonRpcInbound
{
  private JsonRpcInbound() { }

  public abstract class JsonRpcResponse : JsonRpcInbound
  {
    private JsonRpcResponse(string id)
    {
      Id = id;
    }

    public string Id { get; }

    public sealed class Result(string id, string resultJson) : JsonRpcResponse(id)
    {
      public string ResultJson { get; } = resultJson;
    }

    public sealed class Error(string id, JsonRpcError jsonRpcError) : JsonRpcResponse(id)
    {
      public JsonRpcError JsonRpcError { get; } = jsonRpcError;
    }
  }

  public sealed class ServerRequest(string rawId) : JsonRpcInbound
  {
    public string RawId { get; } = rawId;
  }

  public sealed class Notification : JsonRpcInbound;
  public sealed class Ignored : JsonRpcInbound;
  public sealed class Malformed : JsonRpcInbound;
}

internal static class JsonRpcFrames
{
  public static string Write(string method, object? value = null, JsonTypeInfo? jsonTypeInfo = null, string? id = null)
  {
    ArgumentException.ThrowIfNullOrEmpty(method);
    using MemoryStream memoryStream = new();
    using (Utf8JsonWriter utf8JsonWriter = new(memoryStream))
    {
      utf8JsonWriter.WriteStartObject();
      utf8JsonWriter.WriteString("jsonrpc", "2.0");
      if (id is not null)
      {
        utf8JsonWriter.WriteString("id", id);
      }

      utf8JsonWriter.WriteString("method", method);
      if (value is not null)
      {
        ArgumentNullException.ThrowIfNull(jsonTypeInfo);
        utf8JsonWriter.WritePropertyName("params");
        JsonSerializer.Serialize(utf8JsonWriter, value, jsonTypeInfo);
      }

      utf8JsonWriter.WriteEndObject();
    }

    return Encoding.UTF8.GetString(memoryStream.ToArray()) + "\n";
  }

  public static string MethodNotFound(string rawId) =>
    $$$"""{"jsonrpc":"2.0","id":{{{rawId}}},"error":{"code":-32601,"message":"Method not found"}}""" + "\n";

  public static JsonRpcInbound ReadInbound(string frame)
  {
    try
    {
      using var jsonDocument = JsonDocument.Parse(frame);
      return Classify(jsonDocument.RootElement);
    }
    catch (JsonException)
    {
      return new JsonRpcInbound.Malformed();
    }
  }

  private static JsonRpcInbound Classify(JsonElement root)
  {
    if (root.ValueKind != JsonValueKind.Object)
    {
      return new JsonRpcInbound.Malformed();
    }

    bool hasId = root.TryGetProperty("id", out JsonElement idElement);
    if (root.TryGetProperty("method", out JsonElement method))
    {
      if (method.ValueKind != JsonValueKind.String)
      {
        return new JsonRpcInbound.Malformed();
      }

      if (!hasId)
      {
        return new JsonRpcInbound.Notification();
      }

      return idElement.ValueKind is JsonValueKind.String or JsonValueKind.Number or JsonValueKind.Null
        ? new JsonRpcInbound.ServerRequest(idElement.GetRawText())
        : new JsonRpcInbound.Malformed();
    }

    bool hasResult = root.TryGetProperty("result", out JsonElement result);
    bool hasError = root.TryGetProperty("error", out JsonElement error) && error.ValueKind != JsonValueKind.Null;
    if (hasResult == hasError || (hasError && error.ValueKind != JsonValueKind.Object))
    {
      return new JsonRpcInbound.Malformed();
    }

    string? id = idElement.ValueKind switch
    {
      JsonValueKind.String => idElement.GetString(),
      JsonValueKind.Number => idElement.GetRawText(),
      _ => null
    };
    if (string.IsNullOrEmpty(id))
    {
      return new JsonRpcInbound.Ignored();
    }

    return hasResult
      ? new JsonRpcInbound.JsonRpcResponse.Result(id, result.GetRawText())
      : new JsonRpcInbound.JsonRpcResponse.Error(id, ReadError(error));
  }

  private static JsonRpcError ReadError(JsonElement error)
  {
    int code = error.TryGetProperty("code", out JsonElement codeElement) && codeElement.ValueKind == JsonValueKind.Number && codeElement.TryGetInt32(out int parsed)
      ? parsed
      : 0;
    string message = error.TryGetProperty("message", out JsonElement messageElement)
      && messageElement.ValueKind == JsonValueKind.String
      ? messageElement.GetString() ?? "JSON-RPC error"
      : "JSON-RPC error";
    string? dataJson = error.TryGetProperty("data", out JsonElement dataElement)
      && dataElement.ValueKind is not JsonValueKind.Undefined and not JsonValueKind.Null
      ? dataElement.GetRawText()
      : null;
    return new JsonRpcError(code, message, dataJson);
  }
}
