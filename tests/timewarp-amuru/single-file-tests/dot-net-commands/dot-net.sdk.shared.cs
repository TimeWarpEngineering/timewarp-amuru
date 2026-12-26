#region Purpose
// Creates isolated directories for tests that run the pinned dotnet SDK.
#endregion

#region Design
// Each runfile includes this helper. The aggregate runner compiles it once.
// Copy global.json so an empty working directory still selects the repository SDK.
#endregion

namespace DotNet_;

internal static class SdkTestDirectory
{
  internal static string CreatePinnedEmptyDirectory()
  {
    string directory = Directory.CreateTempSubdirectory("amuru-dotnet-").FullName;
    File.Copy(Path.Combine(FindRepoRoot(), "global.json"), Path.Combine(directory, "global.json"));
    return directory;
  }

  internal static string WriteClearedNuGetConfig(string directory, string sourceDirectory)
  {
    string configPath = Path.Combine(directory, "nuget.config");
    File.WriteAllText(
      configPath,
      "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n"
      + "<configuration>\n"
      + "  <packageSources>\n"
      + "    <clear />\n"
      + "    <add key=\"local\" value=\"" + System.Security.SecurityElement.Escape(sourceDirectory) + "\" />\n"
      + "  </packageSources>\n"
      + "</configuration>\n");
    return configPath;
  }

  private static string FindRepoRoot()
  {
    DirectoryInfo? directoryInfo = new(Directory.GetCurrentDirectory());
    while (directoryInfo is not null)
    {
      if (File.Exists(Path.Combine(directoryInfo.FullName, "global.json"))
        && File.Exists(Path.Combine(directoryInfo.FullName, "timewarp-amuru.slnx")))
      {
        return directoryInfo.FullName;
      }

      directoryInfo = directoryInfo.Parent;
    }

    throw new InvalidOperationException(
      "The repo root (global.json and timewarp-amuru.slnx) was not found above the working directory.");
  }
}
