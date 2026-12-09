#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-amuru/timewarp-amuru.csproj
#:property LangVersion=preview
#:property EnablePreviewFeatures=true

#region Purpose
// Example demonstrating AppContext extensions for .NET 11 file-based apps.
#endregion

#region Design
// These extension methods give access to .NET 11 file-based app context data without magic strings.
// They are equivalent to AppContext.GetData("EntryPointFilePath") and
// AppContext.GetData("EntryPointFileDirectoryPath").
// The scriptDirectory block lists the other scripts in the same directory.
// The last call awaits without ConfigureAwait to show that CA2007 is suppressed for samples.
#endregion

using TimeWarp.Amuru;
using TimeWarp.Terminal;

await TimeWarpTerminal.Default.WriteLineAsync("=== AppContext Extensions Example ===\n");

await TimeWarpTerminal.Default.WriteLineAsync("File-based app context information:");
await TimeWarpTerminal.Default.WriteLineAsync($"Entry Point File Path: {AppContext.EntryPointFilePath()}");
await TimeWarpTerminal.Default.WriteLineAsync($"Entry Point Directory: {AppContext.EntryPointFileDirectoryPath()}");

await TimeWarpTerminal.Default.WriteLineAsync("\nUsing the information:");

string? scriptPath = AppContext.EntryPointFilePath();
if (scriptPath != null)
{
  await TimeWarpTerminal.Default.WriteLineAsync($"Script name: {Path.GetFileName(scriptPath)}");
  await TimeWarpTerminal.Default.WriteLineAsync($"Script extension: {Path.GetExtension(scriptPath)}");
}

string? scriptDir = AppContext.EntryPointFileDirectoryPath();
if (scriptDir != null)
{
  await TimeWarpTerminal.Default.WriteLineAsync($"Parent directory: {Path.GetFileName(scriptDir)}");

  CommandOutput findCommandOutput = await Shell.Builder("find")
    .WithArguments(scriptDir, "-maxdepth", "1", "-name", "*.cs", "-type", "f")
    .CaptureAsync();
  string[] otherScripts = findCommandOutput.GetStdoutLines();
  
  await TimeWarpTerminal.Default.WriteLineAsync($"\nOther scripts in {Path.GetFileName(scriptDir)}:");
  foreach (string script in otherScripts)
  {
    await TimeWarpTerminal.Default.WriteLineAsync($"  - {Path.GetFileName(script)}");
  }
}

await TimeWarpTerminal.Default.WriteLineAsync("\n✅ AppContext extensions demonstration complete!");
await TimeWarpTerminal.Default.WriteLineAsync("Testing CA1303 suppression with a literal string!");

CommandOutput echoCommandOutput = await Shell.Builder("echo").WithArguments("CA2007 test").CaptureAsync();
await TimeWarpTerminal.Default.WriteLineAsync($"CA2007 test result: {echoCommandOutput.Stdout.Trim()}");