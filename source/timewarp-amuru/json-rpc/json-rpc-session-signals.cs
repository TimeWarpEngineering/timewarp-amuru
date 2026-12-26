#region Purpose
// Signals the JSON-RPC child session machine accepts or refuses.
#endregion

#region Design
// Declared with .Signals so exhaustiveness includes a signal no state happens to mention.
// Send carries the caller’s entry. The caller reads MachineStep from SendAsync.
// Started is posted by the Starting activity's completion. The host does not send it.
// Notify is an outbound frame with no id. It does not enter the in-flight map.
#endregion

namespace TimeWarp.Amuru.JsonRpc;

internal sealed record Start : ISignal;

internal sealed record Started : ISignal;

internal sealed record Send(string Id, string Frame, JsonRpcInFlight JsonRpcInFlight) : ISignal;

internal sealed record Notify(string Frame) : ISignal;

internal sealed record Response(JsonRpcInbound.JsonRpcResponse JsonRpcResponse) : ISignal;

internal sealed record RequestTimeout(string Id) : ISignal;

internal sealed record ChildExited : ISignal;

internal sealed record Dispose : ISignal;
