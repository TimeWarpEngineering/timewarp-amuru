#region Purpose
// Exception for a JSON-RPC response error or a session that cannot carry the request.
#endregion

namespace TimeWarp.Amuru;

public sealed class JsonRpcException : Exception
{
  public JsonRpcException()
    : base("JSON-RPC request failed")
  {
  }

  public JsonRpcException(string message)
    : base(message)
  {
  }

  public JsonRpcException(string message, Exception innerException)
    : base(message, innerException)
  {
  }

  public JsonRpcException([TypeStemIdentifier("Shipped public API name")] JsonRpcError error)
    : base(error is null ? throw new ArgumentNullException(nameof(error)) : error.Message)
  {
    Error = error;
  }

  [TypeStemIdentifier("Shipped public API name")]
  public JsonRpcError? Error { get; }
}
