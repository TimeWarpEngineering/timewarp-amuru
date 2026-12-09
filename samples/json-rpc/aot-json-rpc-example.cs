#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-amuru/timewarp-amuru.csproj
#:property LangVersion=preview
#:property EnablePreviewFeatures=true
#:property IsAotCompatible=true

#region Purpose
// JSON-RPC 2.0 over a child process, with a source-generated serializer.
// Pass "run" to start the Python fixture. A build or NativeAOT publish does not start a process.
#endregion

#region Design
// AddParams and AddResult are the fixture add method's parameters and result. FixtureJsonContext is
// their source-generated serializer, so the client stays NativeAOT compatible.
#endregion

using System.Globalization;
using System.Text.Json.Serialization;
using TimeWarp.Amuru;
using TimeWarp.Amuru.Samples.JsonRpc;
using TimeWarp.Terminal;

string? scriptDirectory = AppContext.EntryPointFileDirectoryPath();
string fixture = scriptDirectory is null
  ? "json-rpc-fixture.py"
  : Path.GetFullPath(Path.Combine(
      scriptDirectory,
      "..",
      "..",
      "tests",
      "timewarp-amuru",
      "single-file-tests",
      "json-rpc",
      "json-rpc-fixture.py"
    ));
if (args.Length > 1)
{
  fixture = args[1];
}

JsonRpcClientBuilder jsonRpcClientBuilder = Shell.Builder("python3")
  .WithArguments(fixture)
  .WithTimeout(TimeSpan.FromSeconds(5))
  .AsJsonRpcClient()
  .WithJsonSerializerContext(FixtureJsonContext.Default);

if (args.Length > 0 && args[0] == "run")
{
  if (!File.Exists(fixture))
  {
    await TimeWarpTerminal.Default.WriteLineAsync("fixture not found: " + fixture);
    return 1;
  }

  await using JsonRpcClient jsonRpcClient = await jsonRpcClientBuilder.StartAsync();
  AddResult? addResult = await jsonRpcClient.SendAsync<AddParams, AddResult>("add", new AddParams(2, 3));
  await TimeWarpTerminal.Default.WriteLineAsync((addResult?.Sum ?? 0).ToString(CultureInfo.InvariantCulture));
  return 0;
}

await TimeWarpTerminal.Default.WriteLineAsync("JSON-RPC client builder is ready.");
await TimeWarpTerminal.Default.WriteLineAsync(jsonRpcClientBuilder.GetType().Name);
return 0;

namespace TimeWarp.Amuru.Samples.JsonRpc
{
  internal sealed record AddParams(int Left, int Right);

  internal sealed record AddResult(int Sum);

  [JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true
  )]
  [JsonSerializable(typeof(AddParams))]
  [JsonSerializable(typeof(AddResult))]
  internal sealed partial class FixtureJsonContext : JsonSerializerContext
  {
  }
}
