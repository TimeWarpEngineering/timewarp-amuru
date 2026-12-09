#!/usr/bin/env -S dotnet --

#region Purpose
// Bash.Grep, GrepDirect, Sed, SedDirect, Tail, and TailDirect forward to the native text commands.
#endregion

#region Design
// The static Bash using is already global in the test project, so these call the aliases directly.
// Each case uses an isolated amuru-text-<guid> directory so Sed's temp sibling stays inside it.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TextBash_
{
using System.Text;

[TestTag("Native")]
public class Aliases_Given_
{
  [ModuleInitializer]
  internal static void Register() => RegisterTests<Aliases_Given_>();

  public static async Task Grep_Should_UseSelectStringExitCodes()
  {
    string directory = NewDirectory();
    try
    {
      string path = await WriteAsync(directory, "notes.txt", "alpha\n");
      CommandOutput hitCommandOutput = Grep("alpha", path);
      CommandOutput missCommandOutput = Grep("missing", path);

      hitCommandOutput.ExitCode.ShouldBe(0);
      hitCommandOutput.Stdout.ShouldBe($"{path}:1:alpha");
      missCommandOutput.ExitCode.ShouldBe(1);
    }
    finally
    {
      Directory.Delete(directory, recursive: true);
    }
  }

  public static async Task Sed_Should_ReplaceAndExitZero()
  {
    string directory = NewDirectory();
    try
    {
      string path = await WriteAsync(directory, "notes.txt", "alpha\n");
      CommandOutput commandOutput = Sed("alpha", "beta", path);

      commandOutput.ExitCode.ShouldBe(0);
      commandOutput.Stdout.ShouldBe($"{path}: 1 replacement(s)");
      (await File.ReadAllTextAsync(path)).ShouldBe("beta\n");
    }
    finally
    {
      Directory.Delete(directory, recursive: true);
    }
  }

  public static async Task GrepDirect_Should_StreamTextMatches()
  {
    string directory = NewDirectory();
    try
    {
      string path = await WriteAsync(directory, "notes.txt", "alpha\nbeta\n");
      List<TimeWarp.Amuru.Native.Text.TextMatch> matches = [];
      await foreach (TimeWarp.Amuru.Native.Text.TextMatch textMatch in GrepDirect("beta", path))
      {
        matches.Add(textMatch);
      }

      matches.Count.ShouldBe(1);
      matches[0].LineNumber.ShouldBe(2);
    }
    finally
    {
      Directory.Delete(directory, recursive: true);
    }
  }

  public static async Task SedDirect_Should_StreamReplaceResults()
  {
    string directory = NewDirectory();
    try
    {
      string path = await WriteAsync(directory, "notes.txt", "alpha\n");
      List<TimeWarp.Amuru.Native.Text.ReplaceResult> results = [];
      await foreach (TimeWarp.Amuru.Native.Text.ReplaceResult replaceResult in SedDirect("alpha", "beta", path))
      {
        results.Add(replaceResult);
      }

      results.Count.ShouldBe(1);
      results[0].Changed.ShouldBeTrue();
      (await File.ReadAllTextAsync(path)).ShouldBe("beta\n");
    }
    finally
    {
      Directory.Delete(directory, recursive: true);
    }
  }

  public static async Task Tail_Should_ReturnTheSlice()
  {
    string directory = NewDirectory();
    try
    {
      string path = await WriteAsync(directory, "notes.txt", "a\nb\nc\n");
      TimeWarp.Amuru.Native.Text.TailOutput tailOutput = Tail("-n", "1", path);

      tailOutput.ExitCode.ShouldBe(0);
      tailOutput.StdoutText.ShouldBe("c\n");
    }
    finally
    {
      Directory.Delete(directory, recursive: true);
    }
  }

  public static async Task TailOptions_Should_UseTheAlias()
  {
    string directory = NewDirectory();
    try
    {
      string path = await WriteAsync(directory, "notes.txt", "a\nb\nc\n");
      TimeWarp.Amuru.Native.Text.TailOptions tailOptions = new()
      {
        Measure = TimeWarp.Amuru.Native.Text.TailMeasure.LastBytes(2)
      };
      TimeWarp.Amuru.Native.Text.TailOutput tailOutput = Tail(tailOptions, path);

      tailOutput.StdoutText.ShouldBe("c\n");
    }
    finally
    {
      Directory.Delete(directory, recursive: true);
    }
  }

  public static async Task TailDirect_Should_WriteTheSlice()
  {
    string directory = NewDirectory();
    try
    {
      string path = await WriteAsync(directory, "notes.txt", "a\nb\nc\n");
      using MemoryStream stdoutMemoryStream = new();
      using MemoryStream stderrMemoryStream = new();
      TimeWarp.Amuru.Native.Text.TailOptions tailOptions = new()
      {
        Measure = TimeWarp.Amuru.Native.Text.TailMeasure.LastLines(1)
      };
      TimeWarp.Amuru.Native.Text.TailRunResult tailRunResult = TailDirect(
        tailOptions,
        [path],
        Stream.Null,
        stdoutMemoryStream,
        stderrMemoryStream);

      tailRunResult.ExitCode.ShouldBe(0);
      Encoding.UTF8.GetString(stdoutMemoryStream.ToArray()).ShouldBe("c\n");
      stderrMemoryStream.Length.ShouldBe(0);
    }
    finally
    {
      Directory.Delete(directory, recursive: true);
    }
  }

  private static string NewDirectory()
  {
    string path = Path.Combine(Path.GetTempPath(), "amuru-text-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(path);
    return path;
  }

  private static async Task<string> WriteAsync(string directory, string name, string content)
  {
    string path = Path.Combine(directory, name);
    await File.WriteAllTextAsync(path, content);
    return path;
  }
}
}
