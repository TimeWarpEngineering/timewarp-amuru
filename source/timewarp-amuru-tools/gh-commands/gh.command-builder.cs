#region Purpose
// Shared plumbing for every Gh builder: options, the WithArgument escape hatch, and execution
// wrapped in a gh span. Task 152.
#endregion

#region Design
// Typed capture replaces the JSON list on a shallow copy. All other shared lists are read only during capture.
// Four layers keep the common flags where gh accepts them:
//   GhCommandBuilder      options, WithArgument, execution with a span
//   GhRepoCommandBuilder  adds --repo (every repo-scoped verb)
//   GhJsonCommandBuilder  adds --json and --jq (verbs with JSON output)
//   GhListCommandBuilder  adds --limit (list verbs)
// The constructors are private protected, so only the builders in this assembly derive.
// Argument order: command words, the verb's own arguments, the shared flags, then WithArgument
// tokens. gh parses flags anywhere, so the order only matters for reading.
// Build() returns the CommandResult without a span: a caller that executes it directly gets
// TRACEPARENT from task 149 but no gh span. The execution methods here open the span first, so it
// is Activity.Current when CommandResult resolves TRACEPARENT at start.
// An abandoned stream records elapsed time only. LastOutput has no exit code until the stream ends.
#endregion

namespace TimeWarp.Amuru;

public sealed class GhCommandBuilder : GhCommandBuilder<GhCommandBuilder>
{
  internal GhCommandBuilder(string command) : base(command)
  {
  }

  private protected override void AppendArguments(List<string> arguments)
  {
  }
}

public abstract class GhCommandBuilder<TBuilder> : CommandBuilder<TBuilder>
  where TBuilder : GhCommandBuilder<TBuilder>
{
  private readonly List<string> ExtraArguments = [];

  private protected GhCommandBuilder(string command)
  {
    Command = command;
  }

  public string Command { get; }

  private protected virtual string? Repository => null;

  private protected virtual string? ApiEndpoint => null;

  private TBuilder Self => (TBuilder)this;

  public TBuilder WithArgument(string argument)
  {
    ArgumentNullException.ThrowIfNull(argument);
    ExtraArguments.Add(argument);
    return Self;
  }

  public TBuilder WithArguments(params string[] arguments)
  {
    ArgumentNullException.ThrowIfNull(arguments);
    foreach (string argument in arguments)
    {
      WithArgument(argument);
    }

    return Self;
  }

  public IReadOnlyList<string> ToArguments()
  {
    List<string> arguments = [.. Command.Split(' ', StringSplitOptions.RemoveEmptyEntries)];
    AppendArguments(arguments);
    arguments.AddRange(ExtraArguments);
    return arguments;
  }

  public override CommandResult Build()
  {
    return Shell.Run(Gh.Executable, [.. ToArguments()], CommandOptions, StandardInput);
  }

  private protected abstract void AppendArguments(List<string> arguments);

  private protected static string? ValidateSelector(
    string? value,
    [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? parameterName = null)
  {
    if (value is not null)
    {
      ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
    }

    return value;
  }

  private protected static void AddOption(List<string> arguments, string flag, string? value)
  {
    if (value is not null)
    {
      arguments.Add(flag);
      arguments.Add(value);
    }
  }

  private protected static void AddOptions(List<string> arguments, string flag, IEnumerable<string> values)
  {
    foreach (string value in values)
    {
      AddOption(arguments, flag, value);
    }
  }

  private protected static void AddFlag(List<string> arguments, string flag, bool enabled)
  {
    if (enabled)
    {
      arguments.Add(flag);
    }
  }

  protected override async Task<TResult> ExecuteAsync<TResult>(
    Func<CommandResult, CancellationToken, Task<TResult>> execute,
    CancellationToken cancellationToken)
  {
    ArgumentNullException.ThrowIfNull(execute);
    long started = Stopwatch.GetTimestamp();
    using Activity? activity = GhTelemetry.Start(Command, Repository, ApiEndpoint);
    try
    {
      CommandResult commandResult = Build();
      TResult result = await execute(commandResult, cancellationToken).ConfigureAwait(false);
      GhTelemetry.Complete(activity, commandResult.LastOutput?.ExitCode ?? CommandResult.NeverRanExitCode, Stopwatch.GetElapsedTime(started));
      return result;
    }
    catch (Exception exception)
    {
      GhTelemetry.Fail(activity, exception, Stopwatch.GetElapsedTime(started));
      throw;
    }
  }

  protected override async IAsyncEnumerable<T> ExecuteStreamAsync<T>(
    Func<CommandResult, CancellationToken, IAsyncEnumerable<T>> stream,
    [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken)
  {
    ArgumentNullException.ThrowIfNull(stream);
    long started = Stopwatch.GetTimestamp();
    using Activity? activity = GhTelemetry.Start(Command, Repository, ApiEndpoint);
    CommandResult commandResult;
    IAsyncEnumerator<T> asyncEnumerator;
    try
    {
      commandResult = Build();
      asyncEnumerator = stream(commandResult, cancellationToken).GetAsyncEnumerator(cancellationToken);
    }
    catch (Exception exception)
    {
      GhTelemetry.Fail(activity, exception, Stopwatch.GetElapsedTime(started));
      throw;
    }

    await using System.Runtime.CompilerServices.ConfiguredAsyncDisposable enumeratorScopeConfiguredAsyncDisposable = asyncEnumerator.ConfigureAwait(false);
    bool finished = false;
    try
    {
      while (true)
      {
        try
        {
          if (!await asyncEnumerator.MoveNextAsync().ConfigureAwait(false))
          {
            finished = true;
            GhTelemetry.Complete(activity, commandResult.LastOutput?.ExitCode ?? CommandResult.NeverRanExitCode, Stopwatch.GetElapsedTime(started));
            yield break;
          }
        }
        catch (Exception exception)
        {
          finished = true;
          GhTelemetry.Fail(activity, exception, Stopwatch.GetElapsedTime(started));
          throw;
        }

        yield return asyncEnumerator.Current;
      }
    }
    finally
    {
      if (!finished)
      {
        activity?.SetTag(GhTelemetry.ElapsedTag, Stopwatch.GetElapsedTime(started).TotalMilliseconds);
      }
    }
  }
}

public abstract class GhRepoCommandBuilder<TBuilder> : GhCommandBuilder<TBuilder>
  where TBuilder : GhRepoCommandBuilder<TBuilder>
{
  private string? Repo;

  private protected GhRepoCommandBuilder(string command) : base(command)
  {
  }

  private protected override string? Repository => Repo;

  public TBuilder WithRepo(string repository)
  {
    Repo = ValidateSelector(repository);
    return (TBuilder)this;
  }

  private protected sealed override void AppendArguments(List<string> arguments)
  {
    AppendVerbArguments(arguments);
    AddOption(arguments, "--repo", Repo);
    AppendSharedArguments(arguments);
  }

  private protected abstract void AppendVerbArguments(List<string> arguments);

  private protected virtual void AppendSharedArguments(List<string> arguments)
  {
  }
}

public abstract class GhJsonCommandBuilder<TBuilder> : GhRepoCommandBuilder<TBuilder>
  where TBuilder : GhJsonCommandBuilder<TBuilder>
{
  private List<string> JsonFields = [];
  private string? JqExpression;

  private protected GhJsonCommandBuilder(string command) : base(command)
  {
  }

  public TBuilder WithJson(params string[] fields)
  {
    ArgumentNullException.ThrowIfNull(fields);
    if (fields.Length == 0 || Array.Exists(fields, string.IsNullOrWhiteSpace))
    {
      throw new ArgumentException("Supply at least one field and no blank fields.", nameof(fields));
    }

    foreach (string field in fields)
    {
      if (!JsonFields.Contains(field, StringComparer.Ordinal))
      {
        JsonFields.Add(field);
      }
    }

    return (TBuilder)this;
  }

  public TBuilder WithJson(string[] fields, string jq)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(jq);
    WithJson(fields);
    JqExpression = jq;
    return (TBuilder)this;
  }

  private protected Task<CommandOutput> CaptureWithJsonAsync(IReadOnlyList<string> fields, CancellationToken cancellationToken)
  {
    var typedGhJsonCommandBuilder = (GhJsonCommandBuilder<TBuilder>)MemberwiseClone();
    typedGhJsonCommandBuilder.JsonFields = [.. fields];
    typedGhJsonCommandBuilder.JqExpression = null;
    return typedGhJsonCommandBuilder.CaptureAsync(cancellationToken);
  }

  private protected override void AppendSharedArguments(List<string> arguments)
  {
    base.AppendSharedArguments(arguments);
    if (JsonFields.Count > 0)
    {
      arguments.Add("--json");
      arguments.Add(string.Join(',', JsonFields));
    }

    AddOption(arguments, "--jq", JqExpression);
  }
}

public abstract class GhListCommandBuilder<TBuilder> : GhJsonCommandBuilder<TBuilder>
  where TBuilder : GhListCommandBuilder<TBuilder>
{
  private int? Limit;

  private protected GhListCommandBuilder(string command) : base(command)
  {
  }

  public TBuilder WithLimit(int limit)
  {
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(limit);
    Limit = limit;
    return (TBuilder)this;
  }

  private protected override void AppendSharedArguments(List<string> arguments)
  {
    base.AppendSharedArguments(arguments);
    if (Limit is int limit)
    {
      arguments.Add("--limit");
      arguments.Add(limit.ToString(CultureInfo.InvariantCulture));
    }
  }
}
