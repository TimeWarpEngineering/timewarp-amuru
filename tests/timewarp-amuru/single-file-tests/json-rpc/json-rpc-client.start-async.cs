#!/usr/bin/env -S dotnet --

#region Purpose
// Checks JSON-RPC command resolution, strict mocks and stderr observer isolation.
#endregion

#region Design
// The alias is unique to this test and is cleared even if launch fails.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace JsonRpcClient_
{
  using System.Runtime.InteropServices;
  using System.Text.Json.Serialization;

  [TestTag("JsonRpc")]
  public class StartAsync_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<StartAsync_Given_>();

    public static async Task StrictMock_Should_RefuseRealLaunch()
    {
      using IDisposable scopeDisposable = TimeWarp.Amuru.Testing.CommandMock.Enable();
      await Should.ThrowAsync<InvalidOperationException>(() => StartAsync());
    }

    public static async Task Override_Should_LaunchConfiguredCommand()
    {
      CliConfiguration.SetCommandPath("rpc-test-alias", PathResolver.ResolveExecutable("python3").ShouldNotBeNull());
      try
      {
        await using JsonRpcClient jsonRpcClient = await Shell.Builder("rpc-test-alias")
          .WithArguments(FixturePath())
          .AsJsonRpcClient()
          .WithJsonSerializerContext(LaunchJsonContext.Default)
          .StartAsync();
        await jsonRpcClient.SendAsync<System.Text.Json.JsonElement>("tools/list");
      }
      finally
      {
        CliConfiguration.ClearCommandPath("rpc-test-alias");
      }
    }

    public static async Task CancelledObserver_Should_StillReceiveNextLine()
    {
      TaskCompletionSource secondTaskCompletionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);
      int lines = 0;
      await using JsonRpcClient jsonRpcClient = await StartAsync(standardError: _ =>
      {
        if (++lines == 1)
        {
          throw new OperationCanceledException();
        }

        secondTaskCompletionSource.SetResult();
      });
      await jsonRpcClient.SendAsync<System.Text.Json.JsonElement>("initialize");
      await jsonRpcClient.SendAsync<System.Text.Json.JsonElement>("initialize");
      await secondTaskCompletionSource.Task.WaitAsync(TimeSpan.FromSeconds(2));
    }

    private static Task<JsonRpcClient> StartAsync(Action<string>? standardError = null)
    {
      JsonRpcClientBuilder jsonRpcClientBuilder = Shell.Builder("python3")
        .WithArguments(FixturePath())
        .AsJsonRpcClient()
        .WithJsonSerializerContext(LaunchJsonContext.Default);
      if (standardError is not null)
      {
        jsonRpcClientBuilder.WithStandardErrorObserver(standardError);
      }

      return jsonRpcClientBuilder.StartAsync();
    }

    private static string FixturePath()
    {
      string root = Git.FindRoot().ShouldNotBeNull();
      return Path.Combine(root, "tests", "timewarp-amuru", "single-file-tests", "json-rpc", "json-rpc-fixture.py");
    }
  }

  [JsonSerializable(typeof(System.Text.Json.JsonElement))]
  internal sealed partial class LaunchJsonContext : JsonSerializerContext
  {
  }
}
