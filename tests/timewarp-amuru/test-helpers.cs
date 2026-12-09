#region Purpose
// Creates executable temporary files for tests that need a real binary path.
#endregion

#region Design
// On non-Windows the file is marked executable with chmod +x through Shell.Builder.
// Windows temp files are left as created because that host does not use the Unix execute bit.
#endregion

namespace TimeWarp.Amuru.Testing;

public static class TestHelpers
{
  public static async Task<string> CreateExecutableTempFile()
  {
    string tempFile = Path.GetTempFileName();

    if (!OperatingSystem.IsWindows())
    {
      await Shell.Builder("chmod").WithArguments("+x", tempFile).RunAsync();
    }

    return tempFile;
  }

  public static async Task<List<string>> CreateExecutableTempFiles(int count)
  {
    List<string> files = [];

    for (int i = 0; i < count; i++)
    {
      files.Add(await CreateExecutableTempFile());
    }

    return files;
  }

  public static void CleanupTempFiles(params string[] files)
  {
    ArgumentNullException.ThrowIfNull(files);
    foreach (string file in files)
    {
      if (File.Exists(file))
      {
        File.Delete(file);
      }
    }
  }

  public static async Task WithTempFiles(int count, Func<List<string>, Task> testAction)
  {
    ArgumentNullException.ThrowIfNull(testAction);
    List<string> tempFiles = await CreateExecutableTempFiles(count);

    try
    {
      await testAction(tempFiles);
    }
    finally
    {
      CleanupTempFiles([.. tempFiles]);
    }
  }
}
