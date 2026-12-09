#region Purpose
// AsyncLocal-scoped command mocking for tests, without dependency injection.
#endregion

#region Design
// Enable captures the MockState and tombstones it on dispose. AsyncLocal cannot be cleared from
// another async context, so State/IsEnabled ignore disposed instances even if the pointer remains.
// Pipe compositions have no mock identity and never match last-stage setups.
// Matched calls record configured standard input. Null means none was configured; empty means immediate EOF.
// - Enable: By default the scope is MockBehavior.Strict: any command executed without a matching setup
//   throws instead of running the real process. Pass MockBehavior.Loose to allow unmocked commands to
//   execute for mixed mocked/real tests. Note: Pipe compositions bypass mocking entirely (and throw under
//   strict mode) — use loose mode when testing pipelines. Disposing from a different async context cannot
//   clear the originating AsyncLocal ; the captured mock state is tombstoned on dispose so leftover
//   pointers are ignored.
#endregion

namespace TimeWarp.Amuru.Testing;

public static class CommandMock
{
  private static readonly AsyncLocal<MockState?> CurrentMockStateAsyncLocal = new();

  internal static bool IsEnabled => MockState != null;

  internal static MockState? MockState => CurrentMockStateAsyncLocal.Value is { IsDisposed: false } mockState ? mockState : null;

  public static IDisposable Enable([TypeStemIdentifier("Shipped public API name")] MockBehavior behavior = MockBehavior.Strict)
  {
    if (MockState != null)
    {
      throw new InvalidOperationException("CommandMock is already enabled in this context. Did you forget to dispose a previous mock?");
    }

    MockState newStateMockState = new(behavior);
    CurrentMockStateAsyncLocal.Value = newStateMockState;
    return new MockScope(() =>
    {
      newStateMockState.MarkDisposed();
      if (ReferenceEquals(CurrentMockStateAsyncLocal.Value, newStateMockState))
      {
        CurrentMockStateAsyncLocal.Value = null;
      }
    });
  }

  public static MockSetup Setup(string executable, params string[] arguments)
  {
    MockState? mockState = MockState;
    if (mockState is null)
    {
      throw new InvalidOperationException("CommandMock is not enabled. Call CommandMock.Enable() first.");
    }

    return new MockSetup(mockState, executable, arguments);
  }

  public static void VerifyCalled(string executable, params string[] arguments)
  {
    ArgumentNullException.ThrowIfNull(arguments);

    MockState? mockState = MockState;
    if (mockState is null)
    {
      throw new InvalidOperationException("CommandMock is not enabled. Cannot verify calls.");
    }

    if (!mockState.WasCalled(executable, arguments))
    {
      string argString = arguments.Length > 0 ? string.Join(" ", arguments) : "(no arguments)";
      throw new InvalidOperationException($"Expected command '{executable} {argString}' was not called.");
    }
  }

  public static int CallCount(string executable, params string[] arguments)
  {
    MockState? mockState = MockState;
    if (mockState is null)
    {
      return 0;
    }

    return mockState.GetCallCount(executable, arguments);
  }

  public static string? GetConfiguredStandardInput(string executable, params string[] arguments)
  {
    ArgumentNullException.ThrowIfNull(arguments);

    MockState? mockState = MockState;
    if (mockState is null)
    {
      throw new InvalidOperationException(
        "CommandMock is not enabled. Cannot read configured standard input.");
    }

    if (!mockState.TryGetLastConfiguredStandardInput(executable, arguments, out string? standardInput))
    {
      string argString = arguments.Length > 0 ? string.Join(" ", arguments) : "(no arguments)";
      throw new InvalidOperationException(
        $"Expected command '{executable} {argString}' was not called.");
    }

    return standardInput;
  }

  public static void Reset()
  {
    MockState?.Reset();
  }
}