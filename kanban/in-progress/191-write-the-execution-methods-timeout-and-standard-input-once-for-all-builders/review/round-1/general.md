# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 3ae43874b02619abf088b0a8cd236894b24dccb9..3397c1328da2551b31240a90f344f88bc0889ffc
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: source/timewarp-amuru-tools/fzf-command/fzf.cs:109

Violation. FromInput can merge its first item into the text set by WithStandardInput. Trigger (produced by an ordinary call chain on the new API): Fzf.Builder().WithStandardInput("first").FromInput("second") sends "firstsecond\n", so fzf shows one choice instead of two. Impact: this breaks the file's own Design rule that FromInput writes each item as its own stdin line. The new test Fzf_Should_AppendItemsToConfiguredInput passes "first\n", so it does not see the problem. Fix: in AppendInput, when StandardInput is non-empty and does not end in '\n', add '\n' before appending the items. Recurrence: a test that uses configured text with no trailing newline and expects "first\nsecond\n".

### M2 — Severity: suggestion — Status: open

- Location: source/timewarp-amuru-tools/dot-net-commands/dot-net.md:25

Opportunity (documentation drift). The change gives every builder every execution mode, timeout, grace period and text input, but the documents still describe the old gaps. Trigger: a reader looks up which builder has a method. Impact: they are told to work around methods that now exist. Fix these places: (1) dot-net.md:25 says RunAndCaptureAsync is only on some builders and that Test, Run, Publish, Restore and AddPackage have RunAsync and CaptureAsync only. (2) dot-net.md:228, under Shared builder members, omits WithTimeout, WithTimeoutGracePeriod, WithStandardInput and the streaming methods. It should also note that NuGet Push has WithTimeout(int) for the CLI flag and WithTimeout(TimeSpan) for the process. (3) documentation/developer/reference/command-execution.md:17 says leaf tool builders do not have WithTimeout. (4) skills/tw-amuru/SKILL.md:288 limits WithTimeout to ShellBuilder, CommandOptions and DotNetBuilder. (5) source/timewarp-amuru-tools/gh-commands/gh.md:32-35 and readme.md:347 list only four span-wrapped execution methods and omit TtyPassthroughAsync, SelectAsync and streaming; gh.md also omits WithTimeoutGracePeriod and WithStandardInput. Recurrence: state the shared members once by naming CommandBuilder, and delete the per-builder lists.

### M3 — Severity: suggestion — Status: open

- Location: kanban/in-progress/191-write-the-execution-methods-timeout-and-standard-input-once-for-all-builders/work.md

Opportunity (thin validation record). Results records a build, an audit and two test files (command-builder.cs 4/4, gh.telemetry.cs 15/15). The change rewrites the base of ShellBuilder and all dotnet, gh and fzf builders. Trigger: the record names no run of the existing shell-builder.*, dot-net.*, fzf-builder.*, gh.arguments, gh.typed-results or analyzers/typed-builder-table tests. Impact: a regression in those builders would not show in the record, and `gh run list` showed no CI runs for this branch at review time. Fix: run ./bin/dev test after the M1 and M4 fixes and record the command and pass count under How to validate. If the full suite cannot run, record the affected test files and their counts. Recurrence: CI runs the full suite on the pull request.

### M4 — Severity: suggestion — Status: open

- Location: source/timewarp-amuru-tools/gh-commands/gh.command-builder.cs:130

Opportunity. The new gh stream override records the span only when the stream ends or MoveNextAsync throws. Trigger (produced): a caller breaks out of `await foreach` on StreamStdoutAsync after finding a line. The iterator is disposed at the yield, so neither Complete nor Fail runs, and the span is exported with no gh.elapsed_ms, no gh.exit_code and an unset status. Build() is also outside the try here, while ExecuteAsync has it inside, so an exception from Build leaves the span with no Error status. Impact: an abandoned run cannot be told apart in traces, and the two hooks differ on failure. Fix: track whether the span was completed or failed, and in a finally tag the elapsed time for an abandoned stream. Leave gh.exit_code off, because LastOutput is not set for an abandoned stream. Handle Build() failures through GhTelemetry.Fail as ExecuteAsync does. State the abandoned case in the Design region. Recurrence: a gh.telemetry.cs test that breaks after the first line and checks for one span with gh.elapsed_ms and no gh.exit_code.

## Reviewer notes

Reviewed the full product diff from the merge base with origin/master to 3397c132, plus the code it reaches: CommandResult execution, streaming and LastOutput, mock handling, GhTelemetry, SelectWithFzf, the typed builder table test, the public API files, and the docs and skill that describe the builders. I also read RR-core-12, RR-dotnet-11 and the T19 note from task 173.

Correctness: each execution method builds once and passes the cancellation token through. Every dotnet, gh and fzf Build passes StandardInput to Shell.Run. All group verbs wrap the child in CopyStandardInput, and options are copied through the constructor. ShellBuilder keeps the rule that the last input wins between text and file. The gh change from a result-based exit code to LastOutput is sound, because every mode sets LastOutput when it completes. Fzf joins input wrongly when configured text has no trailing newline (M1), and the gh stream hook leaves abandoned streams under-recorded (M4).

Compatibility: the fluent methods now return TBuilder from a generic base, so I checked that released callers still bind to them and not only to CaptureAsync. Jaribu's source on master shows BuildFileBasedLaunchAsync calling WithWorkingDirectory and WithNoValidation before CaptureAsync. The implementer ran that released method against the new build without a MissingMethodException. I relied on that record and did not repeat the probe.

Structure: this follows the shared base class the task recommends. ICommandBuilder now has one implementer, but timewarp-architecture still references it, so I raised no deletion finding. The repository review suggested a reflection test over all builders. The implementer ran that check once in a temporary probe and gave trimming as the reason it is not checked in, so nothing in the repo stops a future builder from skipping the base. I note that here and do not raise it as a finding.

Task fit: the restated goal matches the task, so no misread was recorded. The forwarder count was taken before and after: 126 in Tools, now zero. The documents were not updated (M2), and the validation record is narrow for the size of the change (M3).
