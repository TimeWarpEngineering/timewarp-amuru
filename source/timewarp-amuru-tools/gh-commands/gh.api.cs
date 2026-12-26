#region Purpose
// Fluent builder for `gh api <endpoint>`. Task 152.
#endregion

#region Design
// The endpoint is the only api value that reaches the span, as gh.api.endpoint, path only
// (GhTelemetry.EndpointPath). Fields, headers, and the input body are passed to gh and never tagged.
// gh api has no --repo; {owner}/{repo} placeholders resolve from the working directory's repository.
#endregion

namespace TimeWarp.Amuru;

public static partial class Gh
{
  public static GhApiBuilder Api(string endpoint) => new(endpoint);
}

public sealed class GhApiBuilder : GhCommandBuilder<GhApiBuilder>
{
  private readonly string Endpoint;
  private readonly List<string> Fields = [];
  private readonly List<string> Headers = [];
  private string? Method;
  private string? Input;
  private string? JqExpression;
  private bool Paginate;

  internal GhApiBuilder(string endpoint) : base("api")
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);
    Endpoint = endpoint;
  }

  private protected override string? ApiEndpoint => Endpoint;

  public GhApiBuilder WithMethod(string method)
  {
    Method = method;
    return this;
  }

  public GhApiBuilder WithRawField(string key, string value)
  {
    Fields.Add("-f");
    Fields.Add($"{key}={value}");
    return this;
  }

  public GhApiBuilder WithField(string key, string value)
  {
    Fields.Add("-F");
    Fields.Add($"{key}={value}");
    return this;
  }

  public GhApiBuilder WithHeader(string header)
  {
    Headers.Add(header);
    return this;
  }

  public GhApiBuilder WithInput(string path)
  {
    Input = path;
    return this;
  }

  public GhApiBuilder WithJq(string expression)
  {
    JqExpression = expression;
    return this;
  }

  public GhApiBuilder WithPaginate()
  {
    Paginate = true;
    return this;
  }

  private protected override void AppendArguments(List<string> arguments)
  {
    arguments.Add(Endpoint);
    AddOption(arguments, "--method", Method);
    arguments.AddRange(Fields);
    AddOptions(arguments, "-H", Headers);
    AddOption(arguments, "--input", Input);
    AddFlag(arguments, "--paginate", Paginate);
    AddOption(arguments, "--jq", JqExpression);
  }
}
