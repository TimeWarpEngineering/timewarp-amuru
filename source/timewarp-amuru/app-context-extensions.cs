#region Purpose
// Extension members on AppContext exposing .NET 11 file-based app entry-point metadata
// (script path and directory) as typed properties instead of string-keyed GetData calls.
#endregion

namespace TimeWarp.Amuru;

#pragma warning disable CA1034 // Nested types should not be visible
public static class AppContextExtensions
{
  extension(AppContext)
  {
    public static string? EntryPointFilePath()
      => AppContext.GetData("EntryPointFilePath") as string;

    public static string? EntryPointFileDirectoryPath()
      => AppContext.GetData("EntryPointFileDirectoryPath") as string;
  }
}
#pragma warning restore CA1034
