#region Purpose
// A JSON-RPC 2.0 error object carried by a failed response.
#endregion

#region Design
// DataJson is the raw JSON of the optional data member. It stays a string so the value
// outlives the document that parsed the frame and so NativeAOT does not reflect over data.
#endregion

namespace TimeWarp.Amuru;

public sealed class JsonRpcError
{
  public JsonRpcError(int code, string message, string? dataJson)
  {
    ArgumentException.ThrowIfNullOrEmpty(message);
    Code = code;
    Message = message;
    DataJson = dataJson;
  }

  public int Code { get; }

  public string Message { get; }

  public string? DataJson { get; }
}
