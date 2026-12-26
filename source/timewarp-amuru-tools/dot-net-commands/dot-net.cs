#region Purpose
// Marker partial for the DotNet fluent API. Subcommand builders live in the other partial files.
#endregion

#region Design
// Every public member needs a caller in the org. Use DotNet.Builder() for everything else.
// Each builder exposes WithNoValidation and WithZeroExitCodeValidation on its own type.
// This partial holds no command options.
#endregion

namespace TimeWarp.Amuru;

public static partial class DotNet
{
}