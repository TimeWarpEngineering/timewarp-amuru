# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 3397c1328da2551b31240a90f344f88bc0889ffc..4324facf8805c5c110cb4947d912457e945c74f7
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: source/timewarp-amuru-tools/fzf-command/fzf.cs:110

Violation. FromInput could join its first item onto text set by WithStandardInput when that text had no trailing newline, so fzf showed one choice instead of two. Fixed in f486ba42: AppendInput inserts '\n' first when StandardInput is non-empty and does not end in '\n'. The test in command-builder.cs now starts from "first" and expects "first\nsecond\n".

### M2 — Severity: suggestion — Status: fixed

- Location: source/timewarp-amuru-tools/dot-net-commands/dot-net.md:25

Opportunity (documentation drift). Five documents said some builders lacked execution, timeout or input methods that every builder now has. Fixed in f486ba42: dot-net.md, command-execution.md, the tw-amuru skill, gh.md and readme.md now describe the shared members through CommandBuilder<TBuilder> or CommandBuilderOptions<TBuilder>. dot-net.md also separates the NuGet Push WithTimeout(int) flag from the process timeout.

### M3 — Severity: suggestion — Status: fixed

- Location: kanban/in-progress/191-write-the-execution-methods-timeout-and-standard-input-once-for-all-builders/work.md:42

Opportunity (thin validation record). The record covered two test files for a change to every builder. Fixed: How to validate now lists the affected shell-builder, dot-net, fzf, gh, analyzer and command-builder test files with pass counts, plus a build, seven test files and an audit after the merge. This is the alternative the finding allowed. The full suite has not run on this branch and is left to pull request CI.

### M4 — Severity: suggestion — Status: fixed

- Location: source/timewarp-amuru-tools/gh-commands/gh.command-builder.cs:129

Opportunity. A gh stream stopped early left a span with no elapsed time, and a Build() failure left no Error status. Fixed in f486ba42: Build() and enumerator creation are inside a try that calls GhTelemetry.Fail, and a finally tags gh.elapsed_ms when the stream neither completed nor failed. gh.exit_code stays off, and the Design region states the abandoned case. A gh.telemetry.cs test breaks after the first line and checks for one span with gh.elapsed_ms and no gh.exit_code.

## Reviewer notes

Reviewed the delta from 3397c132 to 4324facf: the fix commit f486ba42, the test cleanup commit 09a885ea, and the merge 152c7bd6 of origin/master at 6eb6e80d. Read the full gh command builder, gh telemetry, fzf builder and shared CommandBuilder sources around the fixes.

Fixes: M1 to M4 are resolved. In the gh stream hook, the completed, failed and abandoned paths each tag the span once, and the inner enumerator is still disposed on an early break.

Test cleanup: the shared InDirectoryAsync helper keeps every assertion and removes a line-cap exception that master had also removed, so no check was weakened.

Merge: compared both PublicAPI.Unshipped.txt files with each parent. No line from either side is missing, there are no duplicates, and every *REMOVED* line has a matching Shipped line. The conflicted replace-in-files test has the same test names and assertions as master. The lower gh test counts after the merge match the tests now in those files.

Goal check: the restated goal matches the task, so there is no misread to record. No new findings. No targeted command was needed, and no build, test or audit was run.
