#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-amuru/timewarp-amuru.csproj
#:property LangVersion=preview
#:property EnablePreviewFeatures=true

#region Purpose
// Example demonstrating ScriptContext usage.
#endregion

#region Design
// Example 1 is basic usage: work in the script's directory and list it.
// Example 2 navigates to the parent directory and lists its items.
// Example 3 passes a cleanup callback that runs on disposal.
#endregion

using TimeWarp.Amuru;
using TimeWarp.Terminal;

await TimeWarpTerminal.Default.WriteLineAsync("=== ScriptContext Example ===\n");

await TimeWarpTerminal.Default.WriteLineAsync("Example 1: Working in script directory");
using (var scriptContext = ScriptContext.FromEntryPoint())
{
  await TimeWarpTerminal.Default.WriteLineAsync($"Script: {scriptContext.ScriptFilePath}");
  await TimeWarpTerminal.Default.WriteLineAsync($"Script Dir: {scriptContext.ScriptDirectory}");
  await TimeWarpTerminal.Default.WriteLineAsync($"Working Dir: {Directory.GetCurrentDirectory()}");

  CommandOutput lsCommandOutput = await Shell.Builder("ls").CaptureAsync();
  string[] localFiles = lsCommandOutput.GetStdoutLines();
  await TimeWarpTerminal.Default.WriteLineAsync($"Files in script dir: {localFiles.Length}");
}

await TimeWarpTerminal.Default.WriteLineAsync($"After disposal: {Directory.GetCurrentDirectory()}\n");

await TimeWarpTerminal.Default.WriteLineAsync("Example 2: Working from parent directory");
using (var parentScriptContext = ScriptContext.FromRelativePath("..", changeToTargetDirectory: true))
{
  await TimeWarpTerminal.Default.WriteLineAsync($"Working Dir: {Directory.GetCurrentDirectory()}");

  CommandOutput parentCommandOutput = await Shell.Builder("ls").CaptureAsync();
  string[] parentItems = parentCommandOutput.GetStdoutLines();
  await TimeWarpTerminal.Default.WriteLineAsync("Parent directory items:");
  foreach (string item in parentItems.Take(5))
  {
    await TimeWarpTerminal.Default.WriteLineAsync($"  - {item}");
  }
}

await TimeWarpTerminal.Default.WriteLineAsync($"After disposal: {Directory.GetCurrentDirectory()}\n");

await TimeWarpTerminal.Default.WriteLineAsync("Example 3: With cleanup callback");
bool cleanupExecuted = false;
using (var cleanupScriptContext = ScriptContext.FromEntryPoint(
  changeToScriptDirectory: true,
  onExit: () => 
  {
    cleanupExecuted = true;
    TimeWarpTerminal.Default.WriteLine("  Cleanup callback executed!");
  }))
{
  await TimeWarpTerminal.Default.WriteLineAsync($"Working in: {Directory.GetCurrentDirectory()}");
  await TimeWarpTerminal.Default.WriteLineAsync("  Doing some work...");
}

await TimeWarpTerminal.Default.WriteLineAsync($"Cleanup executed: {cleanupExecuted}");

await TimeWarpTerminal.Default.WriteLineAsync("\n✅ All examples completed!");