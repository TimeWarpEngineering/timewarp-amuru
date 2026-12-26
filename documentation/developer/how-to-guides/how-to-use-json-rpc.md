# How to call a JSON-RPC child

## Overview

`Shell.Builder(...).AsJsonRpcClient()` starts a child process and speaks JSON-RPC 2.0 on its standard input and standard output. One request gets one correlated response. Standard error stays off that stream.

## Prerequisites

- .NET 11 SDK
- TimeWarp.Amuru package
- A child that reads one JSON object per line and writes one JSON object per line

## Basic usage

Pass a source-generated `JsonSerializerContext`. That path works when the host disables reflection serialization, including NativeAOT and the file-based programs in this repository.

```csharp
#!/usr/bin/dotnet --
#:package TimeWarp.Amuru@*-*

using System.Text.Json.Serialization;
using TimeWarp.Amuru;

await using JsonRpcClient client = await Shell.Builder("python3")
  .WithArguments("server.py")
  .WithTimeout(TimeSpan.FromSeconds(5))
  .AsJsonRpcClient()
  .WithJsonSerializerContext(ProtocolJsonContext.Default)
  .StartAsync();

AddResult? added = await client.SendAsync<AddParams, AddResult>("add", new AddParams(2, 3));
ToolsListResult? tools = await client.SendAsync<ToolsListResult>("tools/list");

sealed record AddParams(int Left, int Right);
sealed record AddResult(int Sum);
sealed record ToolsListResult(ToolInfo[] Tools);
sealed record ToolInfo(string Name);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(AddParams))]
[JsonSerializable(typeof(AddResult))]
[JsonSerializable(typeof(ToolsListResult))]
[JsonSerializable(typeof(ToolInfo))]
partial class ProtocolJsonContext : JsonSerializerContext
{
}
```

`StartAsync` throws `InvalidOperationException` inside a strict `CommandMock` scope. Use `CommandMock.Enable(MockBehavior.Loose)` to run the real child.

`WithTimeout` limits each request. Closing the child's standard output starts the same shutdown sequence as disposing the client. On Unix, the client immediately sends `SIGTERM`. The client waits up to `WithTimeoutGracePeriod` (five seconds by default) for the child to exit, then kills the process tree if the child is still running. Disposal allows a short margin beyond the grace period for the session to settle.

`samples/json-rpc/aot-json-rpc-example.cs` is a file-based program in this shape. Build it, or publish it with `PublishAot=true`. Pass `run` to start the repository fixture. A second argument is the fixture path when the process has no entry-point directory, which is the published binary.

## Reflection serializer

A host can pass `JsonSerializerOptions` instead of a context. The client resolves metadata with `JsonSerializerOptions.GetTypeInfo` and serializes through that `JsonTypeInfo`. When both are set, the context performs serialization. NativeAOT and the file-based programs in this repository disable reflection, so options need a `TypeInfoResolver` (often the same source-generated context). A missing parameter or result type throws `JsonRpcException`.

```csharp
using System.Text.Json;

JsonSerializerOptions options = new()
{
  PropertyNamingPolicy = JsonNamingPolicy.CamelCase
};

await using JsonRpcClient client = await Shell.Builder("python3")
  .WithArguments("server.py")
  .AsJsonRpcClient()
  .WithJsonSerializerOptions(options)
  .StartAsync();
```

## Errors, timeout, and cancellation

| What happened | What the caller sees |
| --- | --- |
| A malformed line faults the session | Pending requests and later sends and notifications throw `JsonRpcException` with a shortened copy of the line in the message and the cause in `InnerException` |
| The response has an error object | `JsonRpcException` with `Error` set to the code, message, and raw data JSON |
| The session refused the request, the serializer has no metadata for the type, or the result could not be read | `JsonRpcException` with `Error` null |
| `WithTimeout` elapsed | `TimeoutException` |
| The caller's `CancellationToken` fired | `OperationCanceledException` |

A notification from the child is ignored. The next response for the outstanding request is still delivered. The client answers a server request with error `-32601` (`Method not found`) and echoes the original id, preserving its JSON type. It never dispatches the method.

## Outbound notifications

`NotifyAsync` writes one frame with no id and does not wait for a response. MCP clients send `notifications/initialized` after `initialize` and before `tools/list`.

This example reuses `ToolsListResult` from Basic usage. For source generation, add `[JsonSerializable(typeof(InitializeParams))]` and `[JsonSerializable(typeof(InitializeResult))]` to `ProtocolJsonContext`.

```csharp
async Task<ToolsListResult?> InitializeAndListAsync(JsonRpcClient client)
{
  _ = await client.SendAsync<InitializeParams, InitializeResult>(
    "initialize",
    new InitializeParams("2025-06-18", new ClientCapabilities(), new ClientInfo("amuru", "1"))
  );
  await client.NotifyAsync("notifications/initialized");
  return await client.SendAsync<ToolsListResult>("tools/list");
}

sealed record InitializeParams(string ProtocolVersion, ClientCapabilities Capabilities, ClientInfo ClientInfo);
sealed record ClientCapabilities();
sealed record ClientInfo(string Name, string Version);
sealed record InitializeResult(string ProtocolVersion);
```

## Standard error

```csharp
await using JsonRpcClient client = await Shell.Builder("python3")
  .WithArguments("server.py")
  .AsJsonRpcClient()
  .WithJsonSerializerContext(ProtocolJsonContext.Default)
  .WithStandardErrorObserver(line => Console.Error.WriteLine(line))
  .StartAsync();
```

The callback runs on the reader's task and must return. An exception from the callback is ignored.

## Limits

The client does not generate a proxy, dispatch methods the child calls, or deliver events. `WithStandardInput` cannot be combined with `AsJsonRpcClient`.
