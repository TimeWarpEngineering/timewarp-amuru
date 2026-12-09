#!/usr/bin/env -S dotnet --

#region Purpose
// Tests for ScriptContext.FromRelativePath() - validates script context creation with relative path navigation
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// SUT: ScriptContext (the class providing script context management)
// Action: FromRelativePath (the factory method being tested)
// Tests verify relative path navigation and directory restoration
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace ScriptContext_
{
  [TestTag("ScriptSupport")]
  public class FromRelativePath_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<FromRelativePath_Given_>();

    public static async Task ParentPath_Should_NavigateToParentDirectory()
    {
      string originalDir = Directory.GetCurrentDirectory();

      using (var scriptContext = ScriptContext.FromRelativePath(".."))
      {
        string currentDir = Directory.GetCurrentDirectory();

        currentDir.ShouldNotBe(originalDir, "Directory should change when using FromRelativePath");

        string expectedParent = Path.GetDirectoryName(scriptContext.ScriptDirectory) ?? "";

        currentDir.ShouldBe(expectedParent, "Should be in parent directory");
      }

      string restoredDir = Directory.GetCurrentDirectory();
      restoredDir.ShouldBe(originalDir, "Directory should be restored after FromRelativePath disposal");

      await Task.CompletedTask;
    }

    public static async Task MissingTarget_Should_NotLeakLiveContext()
    {
      string originalDir = Directory.GetCurrentDirectory();
      bool orphanOnExit = false;

      try
      {
        using (var outerScriptContext = ScriptContext.FromEntryPoint(changeToScriptDirectory: false))
        {
          string missing = "missing-script-context-" + Guid.NewGuid().ToString("N");
          Should.Throw<DirectoryNotFoundException>(() =>
            ScriptContext.FromRelativePath(
              missing,
              onExit: () => orphanOnExit = true));

          Directory.GetCurrentDirectory().ShouldBe(originalDir);
          outerScriptContext.ScriptDirectory.ShouldNotBeNull();
        }
      }
      finally
      {
        Directory.SetCurrentDirectory(originalDir);
      }

      orphanOnExit.ShouldBeFalse();
      await Task.CompletedTask;
    }
  }
}
