# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 3ae43874b02619abf088b0a8cd236894b24dccb9..3397c1328da2551b31240a90f344f88bc0889ffc
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 3 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: source/timewarp-amuru-tools/fzf-command/fzf.cs:109

Violation. FromInput can merge its first item into the text set by WithStandardInput. Trigger (produced by an ordinary call chain on the new API): Fzf.Builder().WithStandardInput("first").FromInput("second") sends "firstsecond\n", so fzf shows one choice instead of two. Impact: this breaks the file's own Design rule that FromInput writes each item as its own stdin line. The new test Fzf_Should_AppendItemsToConfiguredInput passes "first\n", so it does not see the problem. Fix: in AppendInput, when StandardInput is non-empty and does not end in '\n', add '\n' before appending the items. Recurrence: a test that uses configured text with no trailing newline and expects "first\nsecond\n".

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: source/timewarp-amuru-tools/dot-net-commands/dot-net.md:25

Opportunity (documentation drift). The change gives every builder every execution mode, timeout, grace period and text input, but the documents still describe the old gaps. Trigger: a reader looks up which builder has a method. Impact: they are told to work around methods that now exist. Fix these places: (1) dot-net.md:25 says RunAndCaptureAsync is only on some builders and that Test, Run, Publish, Restore and AddPackage have RunAsync and CaptureAsync only. (2) dot-net.md:228, under Shared builder members, omits WithTimeout, WithTimeoutGracePeriod, WithStandardInput and the streaming methods. It should also note that NuGet Push has WithTimeout(int) for the CLI flag and WithTimeout(TimeSpan) for the process. (3) documentation/developer/reference/command-execution.md:17 says leaf tool builders do not have WithTimeout. (4) skills/tw-amuru/SKILL.md:288 limits WithTimeout to ShellBuilder, CommandOptions and DotNetBuilder. (5) source/timewarp-amuru-tools/gh-commands/gh.md:32-35 and readme.md:347 list only four span-wrapped execution methods and omit TtyPassthroughAsync, SelectAsync and streaming; gh.md also omits WithTimeoutGracePeriod and WithStandardInput. Recurrence: state the shared members once by naming CommandBuilder, and delete the per-builder lists.

### M3 — Severity: suggestion — Status: open

- Axis: general
- Location: kanban/in-progress/191-write-the-execution-methods-timeout-and-standard-input-once-for-all-builders/work.md

Opportunity (thin validation record). Results records a build, an audit and two test files (command-builder.cs 4/4, gh.telemetry.cs 15/15). The change rewrites the base of ShellBuilder and all dotnet, gh and fzf builders. Trigger: the record names no run of the existing shell-builder.*, dot-net.*, fzf-builder.*, gh.arguments, gh.typed-results or analyzers/typed-builder-table tests. Impact: a regression in those builders would not show in the record, and `gh run list` showed no CI runs for this branch at review time. Fix: run ./bin/dev test after the M1 and M4 fixes and record the command and pass count under How to validate. If the full suite cannot run, record the affected test files and their counts. Recurrence: CI runs the full suite on the pull request.

### M4 — Severity: suggestion — Status: open

- Axis: general
- Location: source/timewarp-amuru-tools/gh-commands/gh.command-builder.cs:130

Opportunity. The new gh stream override records the span only when the stream ends or MoveNextAsync throws. Trigger (produced): a caller breaks out of `await foreach` on StreamStdoutAsync after finding a line. The iterator is disposed at the yield, so neither Complete nor Fail runs, and the span is exported with no gh.elapsed_ms, no gh.exit_code and an unset status. Build() is also outside the try here, while ExecuteAsync has it inside, so an exception from Build leaves the span with no Error status. Impact: an abandoned run cannot be told apart in traces, and the two hooks differ on failure. Fix: track whether the span was completed or failed, and in a finally tag the elapsed time for an abandoned stream. Leave gh.exit_code off, because LastOutput is not set for an abandoned stream. Handle Build() failures through GhTelemetry.Fail as ExecuteAsync does. State the abandoned case in the Design region. Recurrence: a gh.telemetry.cs test that breaks after the first line and checks for one span with gh.elapsed_ms and no gh.exit_code.

## Reviewer summary

Round 1 review of task 191 at 3397c132. The shared base class works, but four findings are open, so this needs a fix pass.

What holds up: the six execution modes, the four streaming modes, timeout, grace period, validation and text input are now written once in core. Every dotnet, gh and fzf builder uses them. I read every changed builder: each one passes its text input on, and nested dotnet verbs take a copy of the group's options and input. I found no misread between the restated goal and the task.

What needs fixing:
- M1 (bug): fzf joins the first FromInput item onto configured text that does not end in a newline, so two choices become one.
- M2: five documents still say some builders lack methods that all of them now have.
- M3: the record covers only two test files for a change to every builder.
- M4: a gh stream that the caller stops early leaves a span with no elapsed time.

I ran no build, tests or audit; the findings come from reading the code. The recorded results show the build passing, 19 tests passing in two files, and the audit passing. `gh run list` showed no CI runs for this branch yet.

I added one review line to the Session section of work.md and left it unstaged. The review disposition still has to go into Results after the fix pass.

## Reviewer detail

fix pass needed for open findings M1, M2, M3, M4
