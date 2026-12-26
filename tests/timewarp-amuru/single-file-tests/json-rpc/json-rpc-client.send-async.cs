#!/usr/bin/env -S dotnet --

#region Purpose
// Drives JsonRpcClient against a Python child that speaks JSON-RPC on stdin and stdout.
#endregion

#region Design
// The fixture is a file in this folder. Git.FindRoot locates it. Tests do not copy it.
// File-based test hosts disable reflection serialization, so the tests pass a source-generated context.
// CommandOptions.Timeout is the per-request limit. TimeoutGracePeriod is only process shutdown.
// ExitStatus can land after SendAsync returns, because the read loop observes stdout EOF
// on its own turn. Tests poll for it.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace JsonRpcClient_
{
  using System.Collections.Concurrent;
  using System.Runtime.InteropServices;
  using System.Text.Json;
  using System.Text.Json.Serialization;

  [TestTag("JsonRpc")]
  public class SendAsync_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<SendAsync_Given_>();

    public static async Task BlockedWrite_Should_StillEndChild()
    {
      await using JsonRpcClient jsonRpcClient = await StartAsync(TimeSpan.FromSeconds(1), TimeSpan.FromMilliseconds(100));
      await jsonRpcClient.SendAsync<OkResult>("hold-input");
      await Should.ThrowAsync<TimeoutException>(() => jsonRpcClient.SendAsync<OkResult>(new string('x', 1024 * 1024)));
      await jsonRpcClient.DisposeAsync();
      jsonRpcClient.ExitStatus.ShouldNotBeNull();
    }

    public static async Task BlockedWrite_Should_StillReadResponses()
    {
      await using JsonRpcClient jsonRpcClient = await StartAsync(TimeSpan.FromSeconds(2), TimeSpan.FromMilliseconds(100));
      Task<OkResult?> response = jsonRpcClient.SendAsync<OkResult>("wait-for-write");
      await jsonRpcClient.NotifyAsync(new string('x', 1024 * 1024));
      (await response).ShouldNotBeNull().Ok.ShouldBeTrue();
    }

    public static async Task InheritedStderr_Should_BoundDispose()
    {
      await using JsonRpcClient jsonRpcClient = await StartAsync();
      await jsonRpcClient.SendAsync<OkResult>("hold-stderr");
      (await WaitForStatusAsync(jsonRpcClient)).ShouldNotBeNull();
      await jsonRpcClient.DisposeAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(4));
    }

    public static async Task CancelledStart_Should_LeaveBuilderAvailableForRetry()
    {
      JsonRpcClientBuilder jsonRpcClientBuilder = Shell.Builder("python3")
        .WithArguments(FixturePath())
        .AsJsonRpcClient()
        .WithJsonSerializerContext(FixtureJsonContext.Default);

      await Should.ThrowAsync<OperationCanceledException>(() => jsonRpcClientBuilder.StartAsync(new CancellationToken(canceled: true)));

      await using JsonRpcClient jsonRpcClient = await jsonRpcClientBuilder.StartAsync();
    }

    public static async Task Add_Should_ReturnTheSum()
    {
      await using JsonRpcClient jsonRpcClient = await StartAsync();

      AddResult? addResult = await jsonRpcClient.SendAsync<AddParams, AddResult>("add", new AddParams(2, 3));

      addResult.ShouldNotBeNull();
      addResult.Sum.ShouldBe(5);
    }

    public static async Task NoParameters_Should_ListTools()
    {
      await using JsonRpcClient jsonRpcClient = await StartAsync();

      ToolsListResult? toolsListResult = await jsonRpcClient.SendAsync<ToolsListResult>("tools/list");

      toolsListResult.ShouldNotBeNull();
      toolsListResult.Tools.Length.ShouldBe(1);
      toolsListResult.Tools[0].Name.ShouldBe("add");
    }

    public static async Task ErrorResponse_Should_ExposeTheJsonRpcError()
    {
      await using JsonRpcClient jsonRpcClient = await StartAsync();

      JsonRpcException jsonRpcException = await Should.ThrowAsync<JsonRpcException>(
        async () => await jsonRpcClient.SendAsync<OkResult>("fail")
      );

      jsonRpcException.Error.ShouldNotBeNull();
      jsonRpcException.Error.Code.ShouldBe(-32000);
      jsonRpcException.Error.Message.ShouldBe("nope");
      jsonRpcException.Error.DataJson.ShouldNotBeNull();
      jsonRpcException.Error.DataJson.ShouldContain("false");
    }

    public static async Task StandardError_Should_StayOffTheResult()
    {
      ConcurrentBag<string> errors = new();
      await using JsonRpcClient jsonRpcClient = await StartAsync(standardError: errors.Add);

      AddResult? addResult = await jsonRpcClient.SendAsync<AddParams, AddResult>("add", new AddParams(1, 1));

      addResult.ShouldNotBeNull();
      addResult.Sum.ShouldBe(2);
      await WaitUntilAsync(() => errors.Contains("stderr:add"));
      errors.ShouldContain("stderr:add");
      errors.ShouldNotContain(line => line.Contains("sum", StringComparison.Ordinal));
    }

    public static async Task InitializeAndToolsList_Should_MatchTheMcpShapes()
    {
      await using JsonRpcClient jsonRpcClient = await StartAsync();

      InitializeResult? initializeResult = await jsonRpcClient.SendAsync<InitializeResult>("initialize");
      await jsonRpcClient.NotifyAsync("notifications/initialized");
      ToolsListResult? toolsListResult = await jsonRpcClient.SendAsync<ToolsListResult>("tools/list");

      initializeResult.ShouldNotBeNull();
      initializeResult.ProtocolVersion.ShouldBe("2024-11-05");
      initializeResult.ServerInfo.Name.ShouldBe("amuru-json-rpc-fixture");
      toolsListResult.ShouldNotBeNull();
      toolsListResult.Tools[0].Name.ShouldBe("add");
    }

    public static async Task ConcurrentAdds_Should_CorrelateById()
    {
      await using JsonRpcClient jsonRpcClient = await StartAsync();

      Task<AddResult?> left = jsonRpcClient.SendAsync<AddParams, AddResult>("add", new AddParams(1, 2));
      Task<AddResult?> right = jsonRpcClient.SendAsync<AddParams, AddResult>("add", new AddParams(10, 5));
      AddResult?[] results = await Task.WhenAll(left, right);

      AddResult leftResultAddResult = results[0].ShouldNotBeNull();
      AddResult rightResultAddResult = results[1].ShouldNotBeNull();
      leftResultAddResult.Sum.ShouldBe(3);
      rightResultAddResult.Sum.ShouldBe(15);
    }

    public static async Task RequestTimeout_Should_ThrowTimeoutException()
    {
      await using JsonRpcClient jsonRpcClient = await StartAsync(
        timeout: TimeSpan.FromMilliseconds(300),
        grace: TimeSpan.FromSeconds(2)
      );

      TimeoutException timeoutException = await Should.ThrowAsync<TimeoutException>(
        async () => await jsonRpcClient.SendAsync<OkResult>("sleep")
      );

      timeoutException.Message.ShouldContain("sleep");
    }

    public static async Task CallerCancellation_Should_ThrowOperationCanceledException()
    {
      await using JsonRpcClient jsonRpcClient = await StartAsync(
        timeout: TimeSpan.FromSeconds(10),
        grace: TimeSpan.FromSeconds(2)
      );
      using CancellationTokenSource cancellationTokenSource = new(TimeSpan.FromMilliseconds(200));

      await Should.ThrowAsync<OperationCanceledException>(
        async () => await jsonRpcClient.SendAsync<OkResult>("sleep", cancellationTokenSource.Token)
      );
    }

    public static async Task Dispose_Should_RecordExitStatus()
    {
      JsonRpcClient jsonRpcClient = await StartAsync(grace: TimeSpan.FromSeconds(2));

      await jsonRpcClient.DisposeAsync();

      ProcessExitStatus? processExitStatus = await WaitForStatusAsync(jsonRpcClient);
      processExitStatus.ShouldNotBeNull();
    }

    public static async Task ChildExit_Should_RecordTheExitCode()
    {
      await using JsonRpcClient jsonRpcClient = await StartAsync(grace: TimeSpan.FromSeconds(2));

      OkResult? okResult = await jsonRpcClient.SendAsync<OkResult>("exit");

      okResult.ShouldNotBeNull();
      okResult.Ok.ShouldBeTrue();
      ProcessExitStatus? processExitStatus = await WaitForStatusAsync(jsonRpcClient);
      processExitStatus.ShouldNotBeNull();
      processExitStatus.ExitCode.ShouldBe(3);
      processExitStatus.Signal.ShouldBeNull();
    }

    public static async Task ChildSignal_Should_FailTheRequest()
    {
      await using JsonRpcClient jsonRpcClient = await StartAsync(grace: TimeSpan.FromSeconds(2));

      JsonRpcException jsonRpcException = await Should.ThrowAsync<JsonRpcException>(
        async () => await jsonRpcClient.SendAsync<OkResult>("crash")
      );

      jsonRpcException.Message.ShouldContain("exited");
      ProcessExitStatus processExitStatus = (await WaitForStatusAsync(jsonRpcClient)).ShouldNotBeNull();
      if (!OperatingSystem.IsWindows())
      {
        processExitStatus.Signal.ShouldBe(PosixSignal.SIGKILL);
      }
    }

    public static async Task MissingExecutable_Should_ThrowJsonRpcException()
    {
      JsonRpcClientBuilder jsonRpcClientBuilder = Shell.Builder("amuru-json-rpc-missing-083")
        .AsJsonRpcClient()
        .WithJsonSerializerContext(FixtureJsonContext.Default);

      JsonRpcException jsonRpcException = await Should.ThrowAsync<JsonRpcException>(async () => await jsonRpcClientBuilder.StartAsync());
      jsonRpcException.InnerException.ShouldBeOfType<System.ComponentModel.Win32Exception>();
    }

    public static async Task StartWithoutSerializer_Should_ThrowInvalidOperationException()
    {
      JsonRpcClientBuilder jsonRpcClientBuilder = Shell.Builder("python3").WithArguments(FixturePath()).AsJsonRpcClient();

      await Should.ThrowAsync<InvalidOperationException>(async () => await jsonRpcClientBuilder.StartAsync());
    }

    public static async Task SerializerOptions_Should_ReturnTheSum()
    {
      JsonSerializerOptions jsonSerializerOptions = new()
      {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        TypeInfoResolver = FixtureJsonContext.Default
      };
      await using JsonRpcClient jsonRpcClient = await Shell.Builder("python3")
        .WithArguments(FixturePath())
        .AsJsonRpcClient()
        .WithJsonSerializerOptions(jsonSerializerOptions)
        .StartAsync();

      AddResult? addResult = await jsonRpcClient.SendAsync<AddParams, AddResult>("add", new AddParams(2, 3));

      addResult.ShouldNotBeNull();
      addResult.Sum.ShouldBe(5);
    }

    public static async Task MissingSerializerMetadata_Should_ThrowJsonRpcException()
    {
      await using JsonRpcClient jsonRpcClient = await StartAsync();

      JsonRpcException jsonRpcException = await Should.ThrowAsync<JsonRpcException>(
        async () => await jsonRpcClient.SendAsync<UnknownParams, AddResult>("add", new UnknownParams("x"))
      );

      jsonRpcException.InnerException.ShouldBeOfType<NotSupportedException>();
    }

    public static async Task MalformedStdout_Should_FaultTheSession()
    {
      await using JsonRpcClient jsonRpcClient = await StartAsync();

      JsonRpcException jsonRpcException = await Should.ThrowAsync<JsonRpcException>(
        async () => await jsonRpcClient.SendAsync<OkResult>("garbage")
      );

      jsonRpcException.Message.ShouldContain("not a response");
      jsonRpcException.Message.ShouldContain("this is not json");
      jsonRpcException.InnerException.ShouldBeOfType<JsonException>();
    }

    public static async Task StartupBanner_Should_SurviveSubsequentRefusals()
    {
      await using JsonRpcClient jsonRpcClient = await Shell.Builder("python3")
        .WithArguments("-c", "print('launcher banner', flush=True); input()")
        .AsJsonRpcClient()
        .WithJsonSerializerContext(FixtureJsonContext.Default)
        .StartAsync();

      JsonRpcException firstJsonRpcException = await Should.ThrowAsync<JsonRpcException>(
        () => jsonRpcClient.SendAsync<OkResult>("ping"));
      firstJsonRpcException.Message.ShouldContain("launcher banner");
      firstJsonRpcException.InnerException.ShouldBeOfType<JsonException>();

      JsonRpcException sendJsonRpcException = await Should.ThrowAsync<JsonRpcException>(
        () => jsonRpcClient.SendAsync<OkResult>("ping"));
      sendJsonRpcException.Message.ShouldContain("launcher banner");
      sendJsonRpcException.InnerException.ShouldBeSameAs(firstJsonRpcException.InnerException);

      JsonRpcException notifyJsonRpcException = await Should.ThrowAsync<JsonRpcException>(
        () => jsonRpcClient.NotifyAsync("initialized"));
      notifyJsonRpcException.Message.ShouldContain("launcher banner");
      notifyJsonRpcException.InnerException.ShouldBeSameAs(firstJsonRpcException.InnerException);
    }

    public static async Task SendAfterDispose_Should_ThrowObjectDisposedException()
    {
      JsonRpcClient jsonRpcClient = await StartAsync();
      await jsonRpcClient.DisposeAsync();

      await Should.ThrowAsync<ObjectDisposedException>(
        async () => await jsonRpcClient.SendAsync<OkResult>("add")
      );
    }

    public static async Task ClosedStdout_Should_EndTheSession()
    {
      await using JsonRpcClient jsonRpcClient = await StartAsync(grace: TimeSpan.FromSeconds(2));

      OkResult? okResult = await jsonRpcClient.SendAsync<OkResult>("close-stdout");

      okResult.ShouldNotBeNull();
      okResult.Ok.ShouldBeTrue();
      ProcessExitStatus processExitStatus = (await WaitForStatusAsync(jsonRpcClient)).ShouldNotBeNull();
      if (!OperatingSystem.IsWindows())
      {
        processExitStatus.Signal.ShouldBe(PosixSignal.SIGKILL);
      }
    }

    public static async Task RealMcpServer_Should_InitializeAndListTools()
    {
      string server = await McpServerPathAsync();
      await using JsonRpcClient jsonRpcClient = await Shell.Builder(server)
        .WithTimeout(TimeSpan.FromSeconds(20))
        .AsJsonRpcClient()
        .WithJsonSerializerContext(FixtureJsonContext.Default)
        .StartAsync();

      InitializeResult? initializeResult = await jsonRpcClient.SendAsync<McpInitializeParams, InitializeResult>(
        "initialize",
        new McpInitializeParams(
          "2025-06-18",
          new McpClientCapabilities(),
          new McpClientInfo("amuru-json-rpc-test", "1")
        )
      );
      await jsonRpcClient.NotifyAsync("notifications/initialized");
      ToolsListResult? toolsListResult = await jsonRpcClient.SendAsync<ToolsListResult>("tools/list");

      initializeResult.ShouldNotBeNull();
      initializeResult.ProtocolVersion.ShouldBe("2025-06-18");
      initializeResult.ServerInfo.Name.ShouldBe("mcp-stdio-server");
      toolsListResult.ShouldNotBeNull();
      toolsListResult.Tools.ShouldContain(toolInfo => toolInfo.Name == "add");
    }

    public static Task ConfiguredStandardInput_Should_RefuseAsJsonRpcClient()
    {
      Should.Throw<InvalidOperationException>(
        () => Shell.Builder("python3").WithStandardInput("").AsJsonRpcClient()
      );
      return Task.CompletedTask;
    }

    private static async Task<JsonRpcClient> StartAsync
    (
      TimeSpan? timeout = null,
      TimeSpan? grace = null,
      Action<string>? standardError = null
    )
    {
      ShellBuilder shellBuilder = Shell.Builder("python3").WithArguments(FixturePath());
      if (timeout is TimeSpan limit)
      {
        shellBuilder.WithTimeout(limit);
      }

      if (grace is TimeSpan period)
      {
        shellBuilder.WithTimeoutGracePeriod(period);
      }

      JsonRpcClientBuilder jsonRpcClientBuilder = shellBuilder.AsJsonRpcClient().WithJsonSerializerContext(FixtureJsonContext.Default);
      if (standardError is not null)
      {
        jsonRpcClientBuilder.WithStandardErrorObserver(standardError);
      }

      return await jsonRpcClientBuilder.StartAsync();
    }

    private static string FixturePath()
    {
      return Path.Combine(JsonRpcDirectory(), "json-rpc-fixture.py");
    }

    private static async Task<ProcessExitStatus?> WaitForStatusAsync(JsonRpcClient jsonRpcClient)
    {
      for (int attempt = 0; attempt < 50; attempt++)
      {
        if (jsonRpcClient.ExitStatus is ProcessExitStatus processExitStatus)
        {
          return processExitStatus;
        }

        await Task.Delay(100);
      }

      return jsonRpcClient.ExitStatus;
    }

    private static async Task<string> McpServerPathAsync()
    {
      string source = Path.Combine(JsonRpcDirectory(), "mcp-stdio-server", "mcp-stdio-server.cs");
      string outDir = Path.Combine(Path.GetTempPath(), "timewarp-amuru-083-mcp-server");
      string built = Path.Combine(outDir, "mcp-stdio-server");
      if (File.Exists(built) && File.GetLastWriteTimeUtc(built) >= File.GetLastWriteTimeUtc(source))
      {
        return built;
      }

      Directory.CreateDirectory(outDir);
      CommandOutput commandOutput = await DotNet.Build(source)
        .WithOutput(outDir)
        .WithConfiguration("Release")
        .WithNoLogo()
        .WithVerbosity(Verbosity.Quiet)
        .WithNoValidation()
        .CaptureAsync();
      if (commandOutput.ExitCode != 0)
      {
        throw new InvalidOperationException(commandOutput.Combined);
      }

      return built;
    }

    private static string JsonRpcDirectory()
    {
      string? root = Git.FindRoot();
      root.ShouldNotBeNull();
      return Path.Combine(root, "tests", "timewarp-amuru", "single-file-tests", "json-rpc");
    }

    private static async Task WaitUntilAsync(Func<bool> condition)
    {
      for (int attempt = 0; attempt < 50 && !condition(); attempt++)
      {
        await Task.Delay(20);
      }
    }

    internal sealed record AddParams(int Left, int Right);

    internal sealed record AddResult(int Sum);

    internal sealed record OkResult(bool Ok);

    internal sealed record InitializeResult(string ProtocolVersion, ServerInfo ServerInfo);

    internal sealed record ServerInfo(string Name, string Version);

    internal sealed record ToolsListResult(ToolInfo[] Tools);

    internal sealed record ToolInfo(string Name);

    internal sealed record UnknownParams(string Value);

    internal sealed record McpInitializeParams
    (
      string ProtocolVersion,
      [property: JsonPropertyName("capabilities")] McpClientCapabilities McpClientCapabilities,
      [property: JsonPropertyName("clientInfo")] McpClientInfo McpClientInfo
    );

    internal sealed record McpClientCapabilities();

    internal sealed record McpClientInfo(string Name, string Version);
  }

  [JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true
  )]
  [JsonSerializable(typeof(SendAsync_Given_.AddParams))]
  [JsonSerializable(typeof(SendAsync_Given_.AddResult))]
  [JsonSerializable(typeof(SendAsync_Given_.OkResult))]
  [JsonSerializable(typeof(SendAsync_Given_.InitializeResult))]
  [JsonSerializable(typeof(SendAsync_Given_.ServerInfo))]
  [JsonSerializable(typeof(SendAsync_Given_.ToolsListResult))]
  [JsonSerializable(typeof(SendAsync_Given_.ToolInfo))]
  [JsonSerializable(typeof(SendAsync_Given_.McpInitializeParams))]
  [JsonSerializable(typeof(SendAsync_Given_.McpClientCapabilities))]
  [JsonSerializable(typeof(SendAsync_Given_.McpClientInfo))]
  internal sealed partial class FixtureJsonContext : JsonSerializerContext
  {
  }
}
