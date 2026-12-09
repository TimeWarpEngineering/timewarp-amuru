#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for Commands.GetChildItem - validates directory listing via Commands API
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// SUT: Commands (the static class providing command-style file operations)
// Action: GetChildItem (the method to list directory contents)
// Tests verify directory listing with success and error cases
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace Commands_
{
  [TestTag("Native")]
  public class GetChildItem_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<GetChildItem_Given_>();

    public static async Task ValidDirectory_Should_ReturnItems()
    {
      string testDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
      Directory.CreateDirectory(testDir);

      try
      {
        await File.WriteAllTextAsync(Path.Combine(testDir, "file1.txt"), "content1");
        await File.WriteAllTextAsync(Path.Combine(testDir, "file2.txt"), "content2");
        Directory.CreateDirectory(Path.Combine(testDir, "subdir"));

        CommandOutput commandOutput = Commands.GetChildItem(testDir);

        commandOutput.Success.ShouldBeTrue();
        commandOutput.Stdout.ShouldContain("file1.txt");
        commandOutput.Stdout.ShouldContain("file2.txt");
        commandOutput.Stdout.ShouldContain("subdir");
        commandOutput.ExitCode.ShouldBe(0);
      }
      finally
      {
        Directory.Delete(testDir, true);
      }
    }

    public static async Task MissingDirectory_Should_Fail()
    {
      string nonExistentDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

      CommandOutput commandOutput = Commands.GetChildItem(nonExistentDir);

      commandOutput.Success.ShouldBeFalse();
      commandOutput.Stderr.ShouldContain("No such file");
      commandOutput.ExitCode.ShouldBe(1);

      await Task.CompletedTask;
    }

    public static async Task GlobPattern_Should_FilterByName()
    {
      string testDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
      Directory.CreateDirectory(testDir);

      try
      {
        await File.WriteAllTextAsync(Path.Combine(testDir, "keep.txt"), "k");
        await File.WriteAllTextAsync(Path.Combine(testDir, "skip.log"), "s");

        CommandOutput commandOutput = Commands.GetChildItem(Path.Combine(testDir, "*.txt"));

        commandOutput.Success.ShouldBeTrue();
        commandOutput.Stdout.ShouldContain("keep.txt");
        commandOutput.Stdout.ShouldNotContain("skip.log");
      }
      finally
      {
        Directory.Delete(testDir, true);
      }
    }

    public static async Task RecursiveExcludeAndHidden_Should_Filter()
    {
      string testDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
      Directory.CreateDirectory(Path.Combine(testDir, "sub"));

      try
      {
        await File.WriteAllTextAsync(Path.Combine(testDir, "root.txt"), "r");
        await File.WriteAllTextAsync(Path.Combine(testDir, "sub", "nested.txt"), "n");
        await File.WriteAllTextAsync(Path.Combine(testDir, "sub", "skip.log"), "s");
        await File.WriteAllTextAsync(Path.Combine(testDir, ".secret"), "h");

        CommandOutput recursiveCommandOutput = Commands.GetChildItem(testDir, recursive: true, pattern: "*.txt");
        recursiveCommandOutput.Success.ShouldBeTrue();
        recursiveCommandOutput.Stdout.ShouldContain("root.txt");
        recursiveCommandOutput.Stdout.ShouldContain("nested.txt");
        recursiveCommandOutput.Stdout.ShouldNotContain("skip.log");

        CommandOutput excludedCommandOutput = Commands.GetChildItem(testDir, recursive: true, exclude: "*.log");
        excludedCommandOutput.Success.ShouldBeTrue();
        excludedCommandOutput.Stdout.ShouldNotContain("skip.log");
        excludedCommandOutput.Stdout.ShouldContain("root.txt");

        CommandOutput visibleCommandOutput = Commands.GetChildItem(testDir, includeHidden: false);
        visibleCommandOutput.Success.ShouldBeTrue();
        visibleCommandOutput.Stdout.ShouldNotContain(".secret");
        visibleCommandOutput.Stdout.ShouldContain("root.txt");
      }
      finally
      {
        Directory.Delete(testDir, true);
      }
    }
  }
}
