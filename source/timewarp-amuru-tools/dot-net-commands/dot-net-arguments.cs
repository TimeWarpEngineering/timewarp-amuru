#region Purpose
// Assemble dotnet options in call order while keeping positional and forwarded arguments separate.
#endregion

#region Design
// Set replaces the first slot for a key. Add always allocates another slot.
// A colon joins a switch to its value. Properties include the name in the key for independent replacement.
// Return the calling builder to keep the fluent API on each concrete type.
#endregion

namespace TimeWarp.Amuru;

internal sealed class DotNetArguments
{
  private sealed record Option(string Key, string Flag, string? Value);

  private readonly List<Option> Options = [];
  private readonly List<string> Forwarded = [];

  internal T Choice<T>(T builder, string key, string flag, string? value) =>
    Set(builder, new Option(key, flag, value));

  internal T SetMode<T, TMode>(T builder, string flag, TMode mode) where TMode : struct, Enum
  {
    if (!Enum.IsDefined(mode))
    {
      throw new ArgumentOutOfRangeException(nameof(mode));
    }

    return Set(builder, flag, mode.ToString().ToLowerInvariant());
  }

  internal bool Has(string key) => Options.Exists(option => option.Key == key);

  internal string? Get(string key) => Options.Find(option => option.Key == key)?.Value;

  internal string? Property(string name) =>
    Options.Find(option => option.Key.Equals($"--property:{name}=", StringComparison.OrdinalIgnoreCase)
      || option.Key.Equals($"-p:{name}=", StringComparison.OrdinalIgnoreCase))?.Value;

  internal T Flag<T>(T builder, string flag, string? key = null) =>
    Set(builder, new Option(key ?? flag, flag, null));

  internal T Set<T>(T builder, string flag, string? value)
  {
    if (string.IsNullOrWhiteSpace(value))
    {
      Options.RemoveAll(option => option.Key == flag);
      return builder;
    }

    return Set(builder, new Option(flag, flag, value));
  }

  private T Set<T>(T builder, Option option)
  {
    int index = Options.FindIndex(existingOption => existingOption.Key == option.Key);
    if (index < 0)
    {
      Options.Add(option);
    }
    else
    {
      Options[index] = option;
    }

    return builder;
  }

  internal T Add<T>(T builder, string flag, params string[] values)
  {
    ArgumentNullException.ThrowIfNull(values);
    foreach (string value in values)
    {
      Options.Add(new Option(flag, flag, value));
    }

    return builder;
  }

  internal T Append<T>(T builder, params string[] arguments)
  {
    ArgumentNullException.ThrowIfNull(arguments);
    Forwarded.AddRange(arguments);
    return builder;
  }

  internal T SetProperty<T>(T builder, string name, string value, string prefix = "--property:")
  {
    ArgumentNullException.ThrowIfNull(name);
    ArgumentNullException.ThrowIfNull(value);
    string flag = $"{prefix}{name}=";
    return Set(builder, new Option(flag, flag, value.Replace(";", "%3B", StringComparison.Ordinal)));
  }

  internal T SetProperties<T>(T builder, Dictionary<string, string> properties)
  {
    ArgumentNullException.ThrowIfNull(properties);
    foreach ((string name, string value) in properties)
    {
      SetProperty(builder, name, value);
    }

    return builder;
  }

  internal T SetEnvironment<T>(T builder, string key, string value)
  {
    ArgumentNullException.ThrowIfNull(key);
    return Set(builder, new Option($"-e:{key}", "-e", $"{key}={value}"));
  }

  internal string[] Build(IEnumerable<string> positionals, bool separate = false)
  {
    List<string> arguments = [.. positionals];
    foreach (Option option in Options)
    {
      if (option.Flag[^1] is ':' or '=')
      {
        arguments.Add(option.Flag + option.Value);
      }
      else
      {
        arguments.Add(option.Flag);
        if (option.Value is not null)
        {
          arguments.Add(option.Value);
        }
      }
    }

    if (separate && Forwarded.Count > 0)
    {
      arguments.Add("--");
    }

    arguments.AddRange(Forwarded);
    return arguments.ToArray();
  }
}
