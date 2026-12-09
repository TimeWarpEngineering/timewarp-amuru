#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for Commands.NewItem - mkdir with parents, touch, existing-item behavior
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace Commands_
{
  [TestTag("Native")]
  public class NewItem_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<NewItem_Given_>();

    public static async Task DirectoryWithParents_Should_CreateTree()
    {
      string root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
      string nested = Path.Combine(root, "a", "b");

      try
      {
        CommandOutput commandOutput = Commands.NewItem(nested, ItemType.Directory);

        commandOutput.Success.ShouldBeTrue();
        Directory.Exists(nested).ShouldBeTrue();
      }
      finally
      {
        if (Directory.Exists(root))
        {
          Directory.Delete(root, recursive: true);
        }
      }

      await Task.CompletedTask;
    }

    public static async Task File_Should_CreateEmptyFile()
    {
      string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".txt");

      try
      {
        CommandOutput commandOutput = Commands.NewItem(path, ItemType.File);

        commandOutput.Success.ShouldBeTrue();
        File.Exists(path).ShouldBeTrue();
        new FileInfo(path).Length.ShouldBe(0);
      }
      finally
      {
        if (File.Exists(path))
        {
          File.Delete(path);
        }
      }

      await Task.CompletedTask;
    }

    public static async Task ExistingDirectory_Should_Succeed()
    {
      string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
      Directory.CreateDirectory(path);

      try
      {
        CommandOutput commandOutput = Commands.Mkdir(path);

        commandOutput.Success.ShouldBeTrue();
        Directory.Exists(path).ShouldBeTrue();
      }
      finally
      {
        Directory.Delete(path);
      }

      await Task.CompletedTask;
    }

    public static async Task ExistingFile_Touch_Should_Succeed()
    {
      string path = Path.GetTempFileName();
      await File.WriteAllTextAsync(path, "keep");
      DateTime original = File.GetLastWriteTime(path);
      await Task.Delay(20);

      try
      {
        CommandOutput commandOutput = Commands.Touch(path);

        commandOutput.Success.ShouldBeTrue();
        (await File.ReadAllTextAsync(path)).ShouldBe("keep");
        File.GetLastWriteTime(path).ShouldBeGreaterThanOrEqualTo(original);
      }
      finally
      {
        File.Delete(path);
      }
    }

    public static async Task DirectoryWhereFileExists_Should_Fail()
    {
      string path = Path.GetTempFileName();

      try
      {
        CommandOutput commandOutput = Commands.Mkdir(path);

        commandOutput.Success.ShouldBeFalse();
        commandOutput.Stderr.ShouldContain("file exists");
      }
      finally
      {
        File.Delete(path);
      }

      await Task.CompletedTask;
    }

    public static async Task FileWhereDirectoryExists_Should_Fail()
    {
      string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
      Directory.CreateDirectory(path);

      try
      {
        CommandOutput commandOutput = Commands.Touch(path);

        commandOutput.Success.ShouldBeFalse();
        commandOutput.Stderr.ShouldContain("is a directory");
      }
      finally
      {
        Directory.Delete(path);
      }

      await Task.CompletedTask;
    }
  }
}
