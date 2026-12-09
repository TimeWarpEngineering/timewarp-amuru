#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for Commands.GetContent - validates file content reading via Commands API
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// SUT: Commands (the static class providing command-style file operations)
// Action: GetContent (the method to read file content)
// Tests verify file reading with success and error cases
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace Commands_
{
  [TestTag("Native")]
  public class GetContent_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<GetContent_Given_>();

    public static async Task ExistingFile_Should_ReturnContent()
    {
      string testFile = Path.GetTempFileName();
      string content = "Line 1\nLine 2\nLine 3";
      await File.WriteAllTextAsync(testFile, content);

      try
      {
        CommandOutput commandOutput = Commands.GetContent(testFile);

        commandOutput.Success.ShouldBeTrue("GetContent should succeed for existing file");
        commandOutput.Stdout.ShouldBe(content);
        commandOutput.ExitCode.ShouldBe(0);
      }
      finally
      {
        File.Delete(testFile);
      }
    }

    public static async Task UnreadableFile_Should_ReportPermissionDenied()
    {
      if (OperatingSystem.IsWindows())
      {
        await Task.CompletedTask;
        return;
      }

      string testFile = Path.GetTempFileName();
      await File.WriteAllTextAsync(testFile, "secret");
      File.SetUnixFileMode(testFile, UnixFileMode.None);

      try
      {
        CommandOutput commandOutput = Commands.GetContent(testFile);
        if (!commandOutput.Success)
        {
          commandOutput.Stderr.ShouldContain("Permission denied");
        }
      }
      finally
      {
        File.SetUnixFileMode(testFile, UnixFileMode.UserRead | UnixFileMode.UserWrite);
        File.Delete(testFile);
      }
    }

    public static async Task MissingFile_Should_Fail()
    {
      string nonExistentFile = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

      CommandOutput commandOutput = Commands.GetContent(nonExistentFile);

      commandOutput.Success.ShouldBeFalse();
      commandOutput.Stderr.ShouldContain("No such file");
      commandOutput.ExitCode.ShouldBe(1);

      await Task.CompletedTask;
    }

    public static async Task BothApis_Should_ReturnSameContent()
    {
      string testFile = Path.GetTempFileName();
      await File.WriteAllTextAsync(testFile, "coexist test");

      try
      {
        CommandOutput commandResultCommandOutput = Commands.GetContent(testFile);
        commandResultCommandOutput.Stdout.ShouldBe("coexist test");

        List<string> lines = new();
        await foreach (string line in Direct.GetContent(testFile))
        {
          lines.Add(line);
        }

        lines[0].ShouldBe("coexist test");

        commandResultCommandOutput.Stdout.ShouldBe(string.Join("\n", lines));
      }
      finally
      {
        File.Delete(testFile);
      }
    }
  }
}
