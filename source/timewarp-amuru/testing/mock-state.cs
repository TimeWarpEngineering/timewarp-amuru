#region Purpose
// Per-scope storage for command mock setups and recorded calls, keyed by executable + argument list.
#endregion

#region Design
// Tombstoned on MockScope dispose (IsDisposed) so leftover AsyncLocal pointers cannot reuse setups.
// Keys use NUL separators so argument lists cannot collide.
// Each recorded call stores the configured standard input. Null means none was configured;
// empty means immediate EOF.
// - CreateKey: NUL separator: cannot appear in real command-line arguments, so keys are collision-free (a
//   '|' separator would make ["a|b"] collide with ["a","b"]).
#endregion

namespace TimeWarp.Amuru.Testing;

internal sealed class MockState
{
  private readonly Dictionary<string, MockSetupData> setups = new();
  private readonly List<MockCall> calls = new();
  private readonly Lock syncLock = new();
  private bool disposed;

  internal MockState(MockBehavior mockBehavior)
  {
    MockBehavior = mockBehavior;
  }

  internal MockBehavior MockBehavior { get; }

  internal bool IsDisposed
  {
    get
    {
      using (syncLock.EnterScope())
      {
        return disposed;
      }
    }
  }

  internal void MarkDisposed()
  {
    using (syncLock.EnterScope())
    {
      disposed = true;
      setups.Clear();
      calls.Clear();
    }
  }

  internal void AddSetup(string executable, string[] arguments, MockSetupData mockSetupData)
  {
    using (syncLock.EnterScope())
    {
      string key = CreateKey(executable, arguments);
      setups[key] = mockSetupData;
    }
  }

  internal bool TryGetSetup(string executable, string[] arguments, out MockSetupData? mockSetupData)
  {
    using (syncLock.EnterScope())
    {
      string key = CreateKey(executable, arguments);
      return setups.TryGetValue(key, out mockSetupData);
    }
  }

  internal void RecordCall(string executable, string[] arguments, string? standardInput)
  {
    using (syncLock.EnterScope())
    {
      calls.Add(new MockCall(executable, arguments, standardInput, DateTime.UtcNow));
    }
  }

  internal bool WasCalled(string executable, string[] arguments)
  {
    using (syncLock.EnterScope())
    {
      string key = CreateKey(executable, arguments);
      return calls.Any(mockCall => CreateKey(mockCall.Executable, mockCall.Arguments) == key);
    }
  }

  internal int GetCallCount(string executable, string[] arguments)
  {
    using (syncLock.EnterScope())
    {
      string key = CreateKey(executable, arguments);
      return calls.Count(mockCall => CreateKey(mockCall.Executable, mockCall.Arguments) == key);
    }
  }

  internal bool TryGetLastConfiguredStandardInput(string executable, string[] arguments, out string? standardInput)
  {
    using (syncLock.EnterScope())
    {
      string key = CreateKey(executable, arguments);
      MockCall? matchMockCall = null;
      foreach (MockCall mockCall in calls)
      {
        if (CreateKey(mockCall.Executable, mockCall.Arguments) == key)
        {
          matchMockCall = mockCall;
        }
      }

      if (matchMockCall is null)
      {
        standardInput = null;
        return false;
      }

      standardInput = matchMockCall.StandardInput;
      return true;
    }
  }

  internal void Reset()
  {
    using (syncLock.EnterScope())
    {
      setups.Clear();
      calls.Clear();
    }
  }

  private static string CreateKey(string executable, string[] arguments)
  {
    return $"{executable}\0{string.Join('\0', arguments)}";
  }

  private sealed record MockCall(string Executable, string[] Arguments, string? StandardInput, DateTime Timestamp);
}

internal sealed class MockSetupData
{
  public string? Stdout { get; set; }
  public string? Stderr { get; set; }
  public int ExitCode { get; set; }
  public Exception? Exception { get; set; }
  public TimeSpan? Delay { get; set; }
  public bool ProgramNotFound { get; set; }
  public bool TimesOut { get; set; }
}