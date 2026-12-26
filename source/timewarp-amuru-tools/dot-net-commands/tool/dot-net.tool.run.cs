#region Purpose
// Fluent builder for `dotnet tool run`.
#endregion

#region Design
// Separate tool arguments so the SDK does not consume options such as --help.
#endregion

namespace TimeWarp.Amuru;

public class DotNetToolRunBuilder : CommandBuilder<DotNetToolRunBuilder>
{
  private readonly DotNetArguments DotNetArguments = new();
  private readonly string CommandName;

  public DotNetToolRunBuilder(string commandName, [TypeStemIdentifier("Shipped public API name")] CommandOptions options)
  {
    CommandName = commandName ?? throw new ArgumentNullException(nameof(commandName));
    CommandOptions = options;
  }

  public DotNetToolRunBuilder WithArguments(params string[] arguments) => DotNetArguments.Append(this, arguments);

  public DotNetToolRunBuilder WithArgument(string argument) => DotNetArguments.Append(this, argument);

  public override CommandResult Build()
  {
    return Shell.Run("dotnet", DotNetArguments.Build(["tool", "run", CommandName], separate: true), CommandOptions, StandardInput);
  }
}
