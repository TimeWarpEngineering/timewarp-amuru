#!/usr/bin/env -S dotnet --

#region Purpose
// Span name, parent, and tags for Gh builder executions, and the rule that no token, field value,
// query string, or stdout reaches a tag (task 152). gh runs under CommandMock; no GitHub call.
#endregion

#region Design
// Naming convention: SUT_Action_Given_Should_Result
// One process-wide ActivityListener samples Gh.ActivitySourceName and keeps every stopped span.
// Each test starts its own parent Activity and reads back only its direct children, so tests
// running in parallel do not see each other's spans.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace Gh_
{
  using System.Collections.Concurrent;

  [TestTag("GhCommands")]
  public class Telemetry_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<Telemetry_Given_>();

    private const string Token = "gho_DO_NOT_EXPORT_0123456789";

    public static async Task StreamStdoutAsync_Should_TraceOneExecutionWithInput()
    {
      using Activity parentActivity = StartParent();
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("gh", "run", "list").Returns("first\nsecond");
      List<string> lines = [];
      await foreach (string line in Gh.Run().List().WithStandardInput("payload").StreamStdoutAsync())
      {
        lines.Add(line);
      }

      lines.ShouldBe(["first", "second"]);
      CommandMock.GetConfiguredStandardInput("gh", "run", "list").ShouldBe("payload");
      SpansOf(parentActivity).ShouldHaveSingleItem().GetTagItem("gh.exit_code").ShouldBe(0);
    }

    public static async Task StreamStdoutAsync_Should_RecordElapsedTimeWithoutExitCodeOnEarlyBreak()
    {
      using Activity parentActivity = StartParent();
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("gh", "run", "list").Returns("first\nsecond");

      await foreach (string line in Gh.Run().List().StreamStdoutAsync())
      {
        line.ShouldBe("first");
        break;
      }

      Activity spanActivity = SpansOf(parentActivity).ShouldHaveSingleItem();
      spanActivity.GetTagItem("gh.elapsed_ms").ShouldBeOfType<double>().ShouldBeGreaterThanOrEqualTo(0);
      spanActivity.GetTagItem("gh.exit_code").ShouldBeNull();
    }

    public static async Task CaptureAsync_Should_OpenAChildSpanNamedAfterTheCommand()
    {
      using Activity parentActivity = StartParent();
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("gh", "run", "list", "--repo", "o/r", "--limit", "5").Returns("[]");

      CommandOutput commandOutput = await Gh.Run().List().WithRepo("o/r").WithLimit(5).CaptureAsync();

      commandOutput.Success.ShouldBeTrue();
      Activity spanActivity = SpansOf(parentActivity).ShouldHaveSingleItem();
      spanActivity.DisplayName.ShouldBe("gh run list");
      spanActivity.Source.Name.ShouldBe(Gh.ActivitySourceName);
      spanActivity.Kind.ShouldBe(ActivityKind.Client);
      spanActivity.ParentSpanId.ShouldBe(parentActivity.SpanId);
      spanActivity.GetTagItem("gh.command").ShouldBe("run list");
      spanActivity.GetTagItem("gh.repo").ShouldBe("o/r");
      spanActivity.GetTagItem("gh.exit_code").ShouldBe(0);
      spanActivity.GetTagItem("gh.elapsed_ms").ShouldBeOfType<double>().ShouldBeGreaterThanOrEqualTo(0);
      spanActivity.GetTagItem("gh.api.endpoint").ShouldBeNull();
      spanActivity.Status.ShouldBe(ActivityStatusCode.Unset);
    }

    public static async Task Command_Should_TraceOnlyFixedWords()
    {
      using Activity parentActivity = StartParent();
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("gh", "run", "view", "42", "--repo", Token).Returns("");

      await Gh.Command("run", "view").WithArgument("42").WithArguments("--repo", Token).CaptureAsync();

      Activity spanActivity = SpansOf(parentActivity).ShouldHaveSingleItem();
      spanActivity.DisplayName.ShouldBe("gh run view");
      spanActivity.GetTagItem("gh.command").ShouldBe("run view");
      spanActivity.GetTagItem("gh.repo").ShouldBeNull();
      AssertNoTagContains(spanActivity, Token);
    }

    public static async Task Command_Should_RejectMissingWordsFlagsAndValues()
    {
      Should.Throw<ArgumentException>(() => Gh.Command());
      Should.Throw<ArgumentException>(() => Gh.Command("run view"));
      Should.Throw<ArgumentException>(() => Gh.Command("run", "--repo"));
      Should.Throw<ArgumentException>(() => Gh.Command("run", "view", "42"));
      Should.Throw<ArgumentException>(() => Gh.Command("run", Token));
      await Task.CompletedTask;
    }

    public static async Task RepoWithFullUrl_Should_TagOnlyOwnerAndName()
    {
      using Activity parentActivity = StartParent();
      using IDisposable mockDisposable = CommandMock.Enable();
      string repository = $"https://user:{Token}@github.com/path/o/r/?key={Token}#{Token}";
      CommandMock.Setup("gh", "run", "list", "--repo", repository).Returns("[]");

      await Gh.Run().List().WithRepo(repository).CaptureAsync();

      Activity spanActivity = SpansOf(parentActivity).ShouldHaveSingleItem();
      spanActivity.GetTagItem("gh.repo").ShouldBe("o/r");
      AssertNoTagContains(spanActivity, Token);
    }

    public static async Task NoRepo_Should_OmitTheRepoTag()
    {
      using Activity parentActivity = StartParent();
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("gh", "issue", "list").Returns("");

      await Gh.Issue().List().CaptureAsync();

      Activity spanActivity = SpansOf(parentActivity).ShouldHaveSingleItem();
      spanActivity.GetTagItem("gh.command").ShouldBe("issue list");
      spanActivity.GetTagItem("gh.repo").ShouldBeNull();
    }

    public static async Task RunAsyncAndRunAndCaptureAsync_Should_EachOpenASpan()
    {
      using Activity parentActivity = StartParent();
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("gh", "pr", "checks", "42").Returns("", exitCode: 8);
      CommandMock.Setup("gh", "release", "list").Returns("");

      int exitCode = await Gh.Command("pr", "checks").WithArgument("42").RunAsync();
      CommandOutput commandOutput = await Gh.Command("release", "list").RunAndCaptureAsync();

      exitCode.ShouldBe(8);
      commandOutput.Success.ShouldBeTrue();
      string[] names = [.. SpansOf(parentActivity).Select(spanActivity => spanActivity.DisplayName)];
      names.ShouldBe(["gh pr checks", "gh release list"], ignoreOrder: true);
      SpansOf(parentActivity).Single(spanActivity => spanActivity.DisplayName == "gh pr checks").GetTagItem("gh.exit_code").ShouldBe(8);
    }

    public static async Task NonZeroExit_Should_SetErrorStatusWithTheExitCode()
    {
      using Activity parentActivity = StartParent();
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("gh", "pr", "view").ReturnsError("no pull requests found for branch", exitCode: 1);

      CommandOutput commandOutput = await Gh.Pr().View().CaptureAsync();

      commandOutput.ExitCode.ShouldBe(1);
      Activity spanActivity = SpansOf(parentActivity).ShouldHaveSingleItem();
      spanActivity.Status.ShouldBe(ActivityStatusCode.Error);
      spanActivity.StatusDescription.ShouldBe("exit code 1");
      spanActivity.GetTagItem("gh.exit_code").ShouldBe(1);
    }

    public static async Task Exception_Should_SetErrorStatusWithTheTypeNameOnly()
    {
      using Activity parentActivity = StartParent();
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("gh", "auth", "status").Throws(new InvalidOperationException($"leaked {Token}"));

      await Should.ThrowAsync<InvalidOperationException>(() => Gh.Auth().Status().CaptureAsync());

      Activity spanActivity = SpansOf(parentActivity).ShouldHaveSingleItem();
      spanActivity.Status.ShouldBe(ActivityStatusCode.Error);
      spanActivity.StatusDescription.ShouldBe(nameof(InvalidOperationException));
      AssertNoTagContains(spanActivity, Token);
    }

    public static async Task AuthToken_Should_NeverTagTheToken()
    {
      using Activity parentActivity = StartParent();
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("gh", "auth", "token", "--hostname", "github.com").Returns(Token + "\n");

      CommandOutput commandOutput = await Gh.Auth().Token().WithArguments("--hostname", "github.com").CaptureAsync();

      commandOutput.Stdout.Trim().ShouldBe(Token);
      Activity spanActivity = SpansOf(parentActivity).ShouldHaveSingleItem();
      string[] keys = [.. spanActivity.TagObjects.Select(tagKeyValuePair => tagKeyValuePair.Key)];
      keys.ShouldBe(["gh.command", "gh.exit_code", "gh.elapsed_ms"], ignoreOrder: true);
      AssertNoTagContains(spanActivity, Token);
      spanActivity.Events.ShouldBeEmpty();
    }

    public static async Task Api_Should_TagThePathWithoutQueryOrFieldValues()
    {
      using Activity parentActivity = StartParent();
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup(
        "gh",
        "api", "repos/o/r/dispatches?access_token=" + Token,
        "-f", "event_type=rebuild",
        "-f", "client_payload[secret]=" + Token,
        "--input", "body.json").Returns("");

      await Gh.Api("repos/o/r/dispatches?access_token=" + Token)
        .WithRawField("event_type", "rebuild")
        .WithRawField("client_payload[secret]", Token)
        .WithInput("body.json")
        .CaptureAsync();

      Activity spanActivity = SpansOf(parentActivity).ShouldHaveSingleItem();
      spanActivity.DisplayName.ShouldBe("gh api");
      spanActivity.GetTagItem("gh.command").ShouldBe("api");
      spanActivity.GetTagItem("gh.api.endpoint").ShouldBe("repos/o/r/dispatches");
      AssertNoTagContains(spanActivity, Token);
      AssertNoTagContains(spanActivity, "access_token");
      AssertNoTagContains(spanActivity, "rebuild");
      AssertNoTagContains(spanActivity, "body.json");
    }

    public static async Task ApiWithFullUrl_Should_TagOnlyThePath()
    {
      using Activity parentActivity = StartParent();
      using IDisposable mockDisposable = CommandMock.Enable();
      string endpoint = $"https://user:{Token}@api.github.com/repos/o/r/actions/runs?per_page=5#top";
      CommandMock.Setup("gh", "api", endpoint).Returns("{}");

      await Gh.Api(endpoint).CaptureAsync();

      Activity spanActivity = SpansOf(parentActivity).ShouldHaveSingleItem();
      spanActivity.GetTagItem("gh.api.endpoint").ShouldBe("/repos/o/r/actions/runs");
      AssertNoTagContains(spanActivity, Token);
      AssertNoTagContains(spanActivity, "api.github.com");
    }

    public static async Task CreateBodies_Should_NeverReachATag()
    {
      using Activity parentActivity = StartParent();
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("gh", "issue", "create", "--title", "t", "--body", Token, "--repo", "o/r").Returns("");

      await Gh.Issue().Create().WithTitle("t").WithBody(Token).WithRepo("o/r").CaptureAsync();

      Activity spanActivity = SpansOf(parentActivity).ShouldHaveSingleItem();
      spanActivity.GetTagItem("gh.repo").ShouldBe("o/r");
      AssertNoTagContains(spanActivity, Token);
    }

    public static async Task Build_Should_NotOpenASpan()
    {
      using Activity parentActivity = StartParent();
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("gh", "run", "list").Returns("");

      await Gh.Run().List().Build().CaptureAsync();

      SpansOf(parentActivity).ShouldBeEmpty();
    }

    public static async Task CallerActivity_Should_BeRestoredAfterTheRun()
    {
      using Activity parentActivity = StartParent();
      using IDisposable mockDisposable = CommandMock.Enable();
      CommandMock.Setup("gh", "run", "list").Returns("");

      await Gh.Run().List().CaptureAsync();

      Activity.Current.ShouldBeSameAs(parentActivity);
    }

    private static readonly ConcurrentQueue<Activity> StoppedConcurrentQueue = new();

    private static readonly ActivityListener ActivityListener = CreateListener();

    private static ActivityListener CreateListener()
    {
      ActivityListener activityListener = new()
      {
        ShouldListenTo = activitySource => activitySource.Name == Gh.ActivitySourceName,
        Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
        ActivityStopped = StoppedConcurrentQueue.Enqueue,
      };
      ActivitySource.AddActivityListener(activityListener);
      return activityListener;
    }

    private static Activity StartParent()
    {
      _ = ActivityListener;
      Activity parentActivity = new("gh-telemetry-test");
      parentActivity.SetIdFormat(ActivityIdFormat.W3C);
      parentActivity.Start();
      return parentActivity;
    }

    private static List<Activity> SpansOf(Activity parentActivity) =>
      [.. StoppedConcurrentQueue.Where(spanActivity => spanActivity.TraceId == parentActivity.TraceId && spanActivity.ParentSpanId == parentActivity.SpanId)];

    private static void AssertNoTagContains(Activity spanActivity, string text)
    {
      foreach (KeyValuePair<string, object?> tagKeyValuePair in spanActivity.TagObjects)
      {
        (tagKeyValuePair.Value?.ToString() ?? string.Empty).ShouldNotContain(text);
      }

      (spanActivity.StatusDescription ?? string.Empty).ShouldNotContain(text);
      spanActivity.DisplayName.ShouldNotContain(text);
    }
  }
}
