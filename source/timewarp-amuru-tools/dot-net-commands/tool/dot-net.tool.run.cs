#region Purpose
// Fluent builder for `dotnet tool run`.
#endregion

#region Design
// Separate tool arguments so the SDK does not consume options such as --help.
#endregion

namespace TimeWarp.Amuru;

public class DotNetToolRunBuilder : CommandBuilder<DotNetToolRunBuilder>
{
  private readonly string CommandName;
  private List<string> ToolArguments = new();

  public DotNetToolRunBuilder(string commandName, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    CommandName = commandName ?? throw new ArgumentNullException(nameof(commandName));
    CommandOptions = options;
  }

  public DotNetToolRunBuilder WithArguments(params string[] arguments)
  {
    ToolArguments.AddRange(arguments);
    return this;
  }

  public DotNetToolRunBuilder WithArgument(string argument)
  {
    ToolArguments.Add(argument);
    return this;
  }

  public override CommandResult Build()
  {
    List<string> arguments = new() { "tool", "run", CommandName };
    if (ToolArguments.Count > 0)
    {
      arguments.Add("--");
      arguments.AddRange(ToolArguments);
    }

    return Shell.Run("dotnet", arguments.ToArray(), CommandOptions, StandardInput);
  }
}
