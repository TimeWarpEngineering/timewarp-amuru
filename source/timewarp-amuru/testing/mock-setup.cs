#region Purpose
// Records one mocked command's output, exception, and delay.
#endregion

#region Design
// Returns, ReturnsError, Throws, Delays, ProgramNotFound, and TimesOut each register the setup. A delay-only chain is a real setup
// whose output is empty success. TimesOut forces the timeout result shape (exit 124, TimedOut).
// A delay greater than or equal to the command Timeout is also a timeout. The same MockSetupData instance is stored,
// so a later call overwrites fields and registers again.
// - Delays: Register so Setup(...).Delays(...) alone is a valid setup (delay + empty success output).
#endregion

namespace TimeWarp.Amuru.Testing;

public sealed class MockSetup
{
  private readonly MockState mockState;
  private readonly string executable;
  private readonly string[] arguments;
  private readonly MockSetupData mockSetupData = new();

  internal MockSetup(MockState mockState, string executable, string[] arguments)
  {
    this.mockState = mockState;
    this.executable = executable;
    this.arguments = arguments;
  }

  public MockSetup Returns(string stdout, string? stderr = null, int exitCode = 0)
  {
    mockSetupData.Stdout = stdout;
    mockSetupData.Stderr = stderr ?? string.Empty;
    mockSetupData.ExitCode = exitCode;
    mockState.AddSetup(executable, arguments, mockSetupData);
    return this;
  }

  public MockSetup ReturnsError(string stderr, int exitCode = 1)
  {
    mockSetupData.Stdout = string.Empty;
    mockSetupData.Stderr = stderr;
    mockSetupData.ExitCode = exitCode;
    mockState.AddSetup(executable, arguments, mockSetupData);
    return this;
  }

  public MockSetup Throws<TException>() where TException : Exception, new()
  {
    mockSetupData.Exception = new TException();
    mockState.AddSetup(executable, arguments, mockSetupData);
    return this;
  }

  public MockSetup Throws(Exception exception)
  {
    mockSetupData.Exception = exception ?? throw new ArgumentNullException(nameof(exception));
    mockState.AddSetup(executable, arguments, mockSetupData);
    return this;
  }

  public MockSetup Delays(TimeSpan delay)
  {
    mockSetupData.Delay = delay;
    mockState.AddSetup(executable, arguments, mockSetupData);
    return this;
  }

  public MockSetup ProgramNotFound()
  {
    mockSetupData.ProgramNotFound = true;
    mockState.AddSetup(executable, arguments, mockSetupData);
    return this;
  }

  public MockSetup TimesOut()
  {
    mockSetupData.TimesOut = true;
    mockState.AddSetup(executable, arguments, mockSetupData);
    return this;
  }
}