# Boundary review: core

- Reviewer: claude-opus-5-6 / ccbfc76c-4a30-41e4-88ae-b37ec6b2c770
- Snapshot: `5fd887f`, read in the source checkout
- Scope: the 22 files of the `core` row in `scope.md`
- Method: code reading. No build and no test was run. CliWrap 3.12.0 behaviour comes from the
  decompiled package (`ilspycmd -t CliWrap.Command`, and
  `-t CliWrap.EventStream.EventStreamCommandExtensions`, on
  `~/.nuget/packages/cliwrap/3.12.0/lib/net11.0/CliWrap.dll`). It was read, not executed.

Paths are under `source/timewarp-amuru/` unless written in full. Test paths are under
`tests/timewarp-amuru/single-file-tests/`. "Org" means the 33 `master` checkouts beside this
repository, searched with `rg` on 2026-12-23.

## Summary

| ID | Kind | Title |
|----|------|-------|
| RR-core-01 | Violation | A mocked non-zero exit ignores `WithZeroExitCodeValidation` |
| RR-core-02 | Violation | A token that is already cancelled still starts the process |
| RR-core-03 | Violation | `AsJsonRpcClient` skips path overrides, strict mocks, and the `.cs` host rewrite |
| RR-core-04 | Violation | `SelectAsync` turns a failed start into an empty selection with no record |
| RR-core-05 | Violation | A pipeline's strictness depends on whether the timeout signal fired |
| RR-core-06 | Violation | `TtyPassthroughAsync` can report a timeout for a child that exited in time |
| RR-core-07 | Violation | A mock setup with no arguments matches a call with one empty argument |
| RR-core-08 | Violation, constructed | A failed directory restore skips the script's `onExit` |
| RR-core-09 | Violation, constructed | `TRACEPARENT` and `TRACESTATE` are resolved separately and can come from two traces |
| RR-core-10 | Violation, constructed | A relative path override breaks when the current directory changes |
| RR-core-11 | Opportunity | Make the completion machine the production code, not a test copy |
| RR-core-12 | Opportunity | Write the execution methods once over `ICommandBuilder` |
| RR-core-13 | Opportunity | `RunAndCaptureAsync` should collect lines the way `CaptureAsync` does |
| RR-core-14 | Opportunity | Carry the timeout and its grace period as one value |
| RR-core-15 | Opportunity | Delete code and public members that nothing uses |

## Findings

### RR-core-01

**Violation.** A mocked non-zero exit ignores `WithZeroExitCodeValidation`.

- **Location:** `core/command-result.cs:501-515` (`CompleteMock`)
- **Trigger (produced):** `CommandMock.Setup("git", "push").ReturnsError("denied", 1)`, then the
  code under test runs `git push` with `WithZeroExitCodeValidation()`. `CompleteMock` checks
  strictness only for a timeout (`:509-512`). For any other exit code it returns the output (`:514`).
  A real run throws `CommandExecutionException`, from CliWrap or from `ThrowIfStrictNonZero` (`:409`).
- **Impact:** a test of strict code goes down the success path while production throws. Intent
  source: task 089's checklist item "Align mocked vs real validation", whose stated reason is
  "tests pass, production crashes". It was closed because the default became `None`, which left
  the strict case open. `core/command-mock.timeout.cs` is the only test file that uses both
  `CommandMock` and strict validation, and it covers timeouts only.
- **Second symptom, same cause:** the mock branch writes its own version of each mode's result.
  `StreamToFileAsync` writes `Stdout + Stderr` as is (`:1062-1065`), so `Returns("a", "b")` gives a
  file with `ab`. The real path writes one line per output line (`:1078-1091`), so it gives `a` and
  `b` on separate lines.
- **Fix:** call the same non-zero check from `CompleteMock` for every mode except TTY, using the
  existing `throwOnStrictTimeout` argument (rename it to cover both). Write the mocked file from
  `SplitMockLines`.
- **Recurrence:** one parity test that runs each execution mode twice, mocked and real, over
  exit 0, exit 1 default, and exit 1 strict, and compares the outcome.

### RR-core-02

**Violation.** A token that is already cancelled still starts the process.

- **Location:** `core/command-result.cs:338-363` (`ExecuteCliAsync`), `:555-558`
  (`ListenWithTimeoutAsync`), `:689` (`TtyPassthroughAsync`)
- **Trigger (produced):** Ctrl+C lands between two steps of a script that passes one token along,
  as the dev CLI endpoints do (`tools/dev-cli/endpoints/build-command.cs:42`,
  `test-command.cs:47`). The next call gets a cancelled token.
- **Evidence:** CliWrap calls `process.Start()` and only afterwards registers the token's kill
  callback; no check comes before the start. `TtyPassthroughAsync` also starts the process (`:689`)
  before it builds the token session (`:692`). The other two launch paths check first: a matched
  mock at `:459`, and the JSON-RPC child at `json-rpc/json-rpc-child-process.cs:69`.
- **Impact:** a command that the caller cancelled can run for a short time before the kill, so a
  `git push` or a delete can take effect or stop half way. The mock path hides this from tests.
  `core/shell-builder.cancellation.cs` (`AlreadyCancelledToken_Should_ReturnEmptyOrThrow`) accepts
  either outcome, so it does not pin the contract. How far a child gets before the kill is a
  hypothesis: a child that creates a file, run 100 times with a cancelled token, would settle it.
- **Fix:** call `cancellationToken.ThrowIfCancellationRequested()` once after the null-command check,
  before mock matching, on every mode. That also stops a mock from recording a call that never ran
  (`RecordCall` at `:212` happens before the check at `:459`).
- **Recurrence:** change that test to require `OperationCanceledException` and no side effect, for
  each mode.

### RR-core-03

**Violation.** `AsJsonRpcClient` skips path overrides, strict mocks, and the `.cs` host rewrite.

- **Location:** `core/shell-builder.cs:197` (`AsJsonRpcClient`). It hands the raw executable to
  `json-rpc/json-rpc-child-process.cs:393` (`StartChild`)
- **Trigger (produced):** `AsJsonRpcClient` on the same builder whose other methods honour these
  rules. Org callers today: `timewarp-ganda/source/timewarp-ganda-usage/codex-app-server-rate-limits.cs:51`
  and `grok-acp-billing.cs:52`.
  1. `CliConfiguration.SetCommandPath("codex", path)` has no effect on that call.
  2. Inside `CommandMock.Enable()` (strict), the call starts the real process.
  3. A `.cs` target is not routed through `dotnet` on Windows and gets no `--` on any platform.
- **Evidence:** the only `GetCommandPath` caller is `core/command-extensions.cs:72`, and `json-rpc/`
  has no reference to `CliConfiguration` or `CommandMock`.
- **Impact:** breaks two stated rules. `cli-configuration.cs` Design: overrides "apply everywhere".
  `core/command-result.cs` Design: strict mode "throws on unmocked commands so tests can never
  silently run real processes". Task 089 called that second case a release blocker. Whether a ganda
  test reaches these two calls under a mock was not checked.
- **Fix:** move executable resolution (override, `.cs` handling) out of `CommandExtensions.Run` into
  one function that returns the resolved executable and arguments, and call it from both launch
  paths. Under a strict mock, make `AsJsonRpcClient` or its start throw, as `Pipe` does.
- **Recurrence:** a test for each of the three cases. Design should name one owner for "what
  executable does this name mean".
- **Boundary note:** the launch code belongs to `jsonrpc`. This finding owns the shared rule.

### RR-core-04

**Violation.** `SelectAsync` turns a failed start into an empty selection with no record.

- **Location:** `core/command-result.cs:764-767`
- **Trigger (produced):** `fzf` is not installed. CliWrap throws `Win32Exception`, the bare `catch`
  returns `""`, and `LastOutput` keeps its previous value (null, or an earlier run's result). A
  missing `WithStandardInputFile` path and a tee file that cannot be opened end the same way.
- **Impact:** the caller cannot tell "the user picked nothing" from "the tool never ran".
  - `command-result.cs` Design says a command that never ran must be distinguishable from one that
    succeeded. The null-command branch six lines into the method does record `NeverRanExitCode`.
  - The Design list of cases that leave `LastOutput` alone does not include this one: no exception
    escapes and no result is recorded.
  - `command-result.standard-streams.cs` Design says a missing stdin file throws
    `FileNotFoundException` when the command runs. Here it does not.
- **History:** task 111-001 kept the empty-string return for unexpected failures on purpose. Task 044
  review round 1 noted that `LastOutput` goes stale here. The return value is a decision; the
  missing record is the gap.
- **Fix:** the smaller one is `Remember(CommandOutput.Empty(NeverRanExitCode))` in the catch. The
  better one is to delete the catch, since every other mode lets the start failure propagate
  (`core/shell-builder.capture-async-errors.cs`, `NonExistentCommand_Should_Throw`). Deleting it
  reverses 111-001 and needs that decision made again.
- **Recurrence:** a test that runs `SelectAsync` on a missing executable and checks the record. No
  test covers this today.

### RR-core-05

**Violation.** A pipeline's strictness depends on whether the timeout signal fired.

- **Location:** `core/command-result.cs:409-414` (`ThrowIfStrictNonZero`), fed by `:837-839`
  (`PipeCore`)
- **Trigger (produced):** `a.WithZeroExitCodeValidation().WithTimeout(t)` then `.Pipe("b")`, where `b`
  exits 7.
  - `b` exits before `t`: CliWrap applies `b`'s own validation, which is `None`. The call returns
    exit 7.
  - `b` exits 7 during the grace period: `ExecuteCliAsync` calls `ThrowIfStrictNonZero` (`:400`),
    which reads the merged pipeline value (`ZeroExitCode`, from `a`). The call throws
    `CommandExecutionException`.
- **Impact:** one pipeline and one exit code give two outcomes, chosen by timing. Design says
  validation applies per stage. The existing strict grace test
  (`Pipe_LastStageExitsDuringGrace_Strict_Should_ThrowCommandExecutionException`) sets strict on the
  last stage, so both values agree and it does not see this.
- **Fix:** in `ThrowIfStrictNonZero`, read `command.Validation`. That is the last stage's validation,
  the one CliWrap uses. Keep the merged value for the timeout throw only.
- **Recurrence:** a test with strict upstream and default downstream, for both timings.

### RR-core-06

**Violation.** `TtyPassthroughAsync` can report a timeout for a child that exited in time.

- **Location:** `core/command-result.cs:700-720`
- **Trigger (produced):** the child exits just before the deadline, and the deadline passes before the
  continuation reads `timeoutSession.TimedOut` at `:715`. A loaded machine or a suspended laptop
  widens the gap. The window is otherwise very small.
- **Evidence:** when `WaitForExitAsync` returns normally the child has exited, yet the method then
  asks the clock again and returns `TimedOut` with exit 124. The CliWrap path guards this case with
  `ChildExitedBeforeDeadline` (`:376`). The TTY path never calls `NoteChildExit`.
- **Impact:** the real exit code is replaced by 124. Design says a child that exits during the grace
  period keeps its exit code.
- **Fix:** decide in the `catch` at `:709` with a local flag, and drop the second clock read.
- **Recurrence:** RR-core-11 removes the class. Both runners would step the same machine.

### RR-core-07

**Violation.** A mock setup with no arguments matches a call with one empty argument.

- **Location:** `testing/mock-state.cs:129-132` (`CreateKey`)
- **Trigger (produced):** `[]` and `[""]` both give the key `exe` + NUL, because joining one empty
  string adds nothing. A builder bug that appends an empty argument
  (`WithArguments(maybeEmpty)`) matches `Setup("exe")`.
- **Impact:** strict mode accepts a command line that differs from the setup, and `VerifyCalled` and
  `CallCount` agree with it. Design says "argument lists cannot collide".
- **Fix:** prefix each argument with NUL instead of joining, or compare the arrays with
  `SequenceEqual` and delete the string key. Four methods rebuild that key for every recorded call.
- **Recurrence:** a test beside `ArgumentWithPipeChar_Should_NotCollideWithSplitArguments`.

### RR-core-08

**Violation, constructed.** A failed directory restore skips the script's `onExit`.

- **Location:** `script-context.cs:173-180` (`FinishUnwind`)
- **Trigger (constructed):** the original directory is deleted while the script runs, so
  `SetCurrentDirectory` throws. The `onExit` call is in the same `try`, so it is skipped, silently. No
  org script outside this repository's sample and tests passes `onExit`.
- **Impact:** the caller's cleanup does not run. Design says each context "runs its own onExit".
- **Fix:** give the restore and the `onExit` call separate `try` blocks.
- **Recurrence:** a test that deletes the original directory before dispose.

### RR-core-09

**Violation, constructed.** `TRACEPARENT` and `TRACESTATE` are resolved separately and can come from
two traces.

- **Location:** `core/trace-context-propagation.cs:42-65` (`VariablesToAdd`)
- **Trigger (constructed):** no org code was found that sets a non-empty trace state in production.
  - The caller sets `TRACEPARENT` only. The child gets it with the current activity's `TRACESTATE`.
  - The caller sets `TRACEPARENT` to null to opt out. The child still gets `TRACESTATE`.
  - The current activity has no state but the process inherited a `TRACESTATE`. The child gets the
    new parent with the old state. `core/shell-builder.trace-context.cs`
    (`EmptyTraceState_Should_LeaveTraceStateUntouched`) pins this one.
- **Impact:** state from one trace travels with the parent of another. The pair is one value, and
  `TraceContext` already models it as one.
- **Fix:** decide once, on `TRACEPARENT`. If the caller set it, add neither. Otherwise set both, and
  remove `TRACESTATE` when the activity has none.
- **Recurrence:** a table test over caller value, activity state, and inherited state.

### RR-core-10

**Violation, constructed.** A relative path override breaks when the current directory changes.

- **Location:** `cli-configuration.cs:26`, `:50`
- **Trigger (constructed):** `SetCommandPath("fzf", "bin/fzf")`, then `ScriptContext.FromEntryPoint()`
  changes the directory. The file was checked against the old directory and the process start
  resolves it against the new one. No org repository outside this one calls `SetCommandPath`.
- **Impact:** a validated override fails later as "file not found". `ShellBuilder` already makes its
  file paths absolute for this reason (`core/shell-builder.cs` Design).
- **Fix:** store `Path.GetFullPath(path)`.
- **Recurrence:** a test that sets a relative path, changes directory, and runs.

### RR-core-11

**Opportunity.** Make the completion machine the production code, not a test copy.

- **Location:** `core/command-result.timeout.cs:292-417` (`TimeoutSession`),
  `core/command-result.cs:372-406` (four ordered `catch ... when` filters) and `:700-720` (the TTY
  copy); `tests/timewarp-amuru/command-completion/` (the machine)
- **Evidence:** how a run ends is decided from six properties (`CallerCancelled`, `Abandoned`,
  `GracefulSignaled`, `GraceElapsed`, `TimedOut`, `ChildExitedBeforeDeadline`) read in an order that
  matters, in two runners. The same protocol exists as an exhaustive Ramani machine, but only in the
  test tree. Its tests step the machine and never the runners, so they cannot detect a runner that
  disagrees. RR-core-05 and RR-core-06 are both such disagreements.
- **History:** task 138 kept the runners unchanged in that task. No source says they must stay
  separate. Core has referenced Ramani since task 139.
- **Fix:** move the machine into `core/`, add the abandoned-stream signal and the drain deadline it
  lacks today, and have both runners feed it signals. Delete the flags, the catch filters, and the
  test-only generator wiring (`tests/timewarp-amuru/Directory.Build.props:40-52`).
- **Cost to weigh:** the machine runs for every command. Its start cost against a process launch is a
  hypothesis; one benchmark of `CaptureAsync` on `true`, before and after, would settle it.
- **Recurrence:** `.Exhaustive()` makes an undecided state and signal pair a compile error.

### RR-core-12

**Opportunity.** Write the execution methods once over `ICommandBuilder`.

- **Location:** `interfaces/icommand-builder.cs:12-21`; the repetition is in
  `source/timewarp-amuru-tools/`
- **Evidence:** the Tools package has 337 one-line methods of the form
  `return await Build().XAsync(cancellationToken)` in 31 files: `RunAsync` 66, `CaptureAsync` 66,
  `PassthroughAsync` 66, `TtyPassthroughAsync` 66, `SelectAsync` 66, `RunAndCaptureAsync` 7. Each is
  also a public API line. The copies have drifted: most builders lack `RunAndCaptureAsync` and none
  forwards a streaming method. Only 16 Tools builders declare the interface, which also lacks
  `WithZeroExitCodeValidation` and `WithTimeout`.
- **Fix:** put the execution methods in core as extension members on `ICommandBuilder<TBuilder>`, make
  every builder implement it, and delete the forwarders. `ShellBuilder`'s own forwarders go too.
- **Impact:** about 1,700 lines and 330 public API lines go, and every builder gets every mode.
- **Recurrence:** a new mode is written once. A reflection test can require that every public type
  with a `Build()` that returns `CommandResult` implements the interface.
- **Boundary note:** the interface is core's. The deletions fall in `dotnet` and `ghfzf`.

### RR-core-13

**Opportunity.** `RunAndCaptureAsync` should collect lines the way `CaptureAsync` does.

- **Location:** `core/command-result.cs:898-916`, against `:932-952`
- **Evidence:** `RunAndCaptureAsync` keeps two strings and rebuilds the lines after the exit.
  - `Combined` and `OutputLines` hold all of stdout, then all of stderr, although the terminal just
    showed the real order. Design records this as known.
  - Every `OutputLine.Timestamp` is the time after the exit. `core/output-line.cs` Design says it is
    when the line was produced.
  - Trailing blank lines are dropped, so `Stdout` differs from `CaptureAsync` for the same command.
- **Consumers:** `RunAndCaptureAsync` has callers in ganda, architecture, flow, and jaribu. For a failed
  build or deploy, the order of errors within the output is what a reader needs.
- **Fix:** share one line collector between both methods and add the terminal write to it. Delete the
  two string builders and `FinishCli`'s string overload where it is no longer used.
- **Recurrence:** one test that runs the same script through both methods and compares `OutputLines`.

### RR-core-14

**Opportunity.** Carry the timeout and its grace period as one value.

- **Location:** `core/command-result.cs:243-281` (`MergeTimeout`, `GraceForSharedTimeout`), `:832-836`
- **Evidence:** the two travel as separate fields through `CommandOptions`, two constructors, and
  `PipeCore`. The merge therefore needs a five-parameter function with four branches to find which
  stage's grace goes with the chosen timeout. "Grace with no timeout" can be written and means
  nothing.
- **Fix:** a small internal record (`Limit`, `Grace`), nullable as a whole. The merge becomes: take the
  shorter limit, and on a tie the shorter grace. Both helper functions go.
- **Recurrence:** the type. If RR-core-11 is done, do this as part of it.

### RR-core-15

**Opportunity.** Delete code and public members that nothing uses.

- **Dead branches:** `cli-configuration.cs:31-46`. `File.Exists` at `:26` is already false for a
  directory and for a path that cannot be read, so the `ArgumentException` cannot be reached and the
  `UnauthorizedAccessException` only by a race.
- **No caller in the org:** `CommandOutput.ToSummary`, `ToDetailedString`, and `WriteToConsole`
  (`core/command-output.cs:152-196`), not even in tests. `CliConfiguration.HasCustomPath` and
  `AllCommandPaths` (`cli-configuration.cs:80-99`) are called only by their own tests.
- **Internal leftovers:** `CommandMock.IsEnabled` (`testing/command-mock.cs:24`) has no caller.
  `TimeoutSession.TimedOut` (`core/command-result.timeout.cs:321`) is a second name for `GraceElapsed`.
  `CliWrap.Buffered` and `System.Xml.Linq` (`global-usings.cs:6`, `:23`) are unused.
- **Duplicated facts:** `script-context.cs:48`, `:50`, `:59`, `:61` repeat the string keys that
  `app-context-extensions.cs` exists to hide.
- **Empty regions:** `core/command-result.cs:152-156` and `core/command-extensions.cs:31-32`.
- **Repeated prose:** the 143-line Design region of `core/command-result.cs` states the `LastOutput`
  rule three times (`:60-68`, `:91-94`) and the passthrough choice three times (`:11-16`, `:82-86`,
  `:107-117`).
- **Fix:** delete them. The public ones are a beta break, which is allowed.
- **Recurrence:** none cheap. Code style already runs in the build (`Directory.Build.props:33`) and did
  not report these. Unused public members need a review like this one.

## Rules checked

- **I8 (never-ran, timeout, and mock contracts):** holds for null commands in every mode. It breaks in
  RR-core-01, -02, -03, -04, -05, and -06.
- **Abandoned streams:** checked because the no-timeout path has no kill of its own. CliWrap 3.12.0's
  `ListenAsync` cancels and awaits the command when the enumerator is disposed, so the child is killed.
  No finding.
- **Concurrency on one `CommandResult`:** the instance holds no per-run state except `LastOutput`, which
  Design describes. No finding.
- **Lead on `cli-configuration.cs`** from `architecture.md`: confirmed as RR-core-03.

## Evidence gaps

- **Should a TTY child die with its parent?** CliWrap and the JSON-RPC child both set
  `KillOnParentExit`. `TtyPassthroughAsync` does not, and no source says whether that is meant.
  Checked: Design in `command-result.cs` and `command-result.timeout.cs`, `ganda why` on the file. The
  rule would live in the `TtyPassthroughAsync` bullets of Design.
- **Does the TTY path work with `.cmd` tools on Windows?** CliWrap resolves `npm` to `npm.cmd` and runs
  it through `cmd`. The TTY path passes the bare name to `Process` (`command-result.cs:675`). CI is
  Linux only, so nothing settles this. A Windows run of `Shell.Builder("npm").TtyPassthroughAsync()`
  would.
- **What should `VerifyCalled` say in loose mode?** An unmatched call runs for real and is not
  recorded, so the message "was not called" is wrong for it. Design covers matched calls only.

## Coverage

| Files | Status |
|-------|--------|
| All 22 source files of the boundary | examined, read in full |
| `tests/timewarp-amuru/command-completion/` (5 files) | examined, read in full |
| `core/` tests: `stream-async`, `cancellation`, `select-async`, `command-options.environment-variables` | examined, read in full |
| `core/` tests: `command-mock`, `command-mock.timeout`, `command-result.concurrency`, `run-and-capture-async`, `command-output.get-lines`, `pipe`, `with-timeout.modes`, `trace-context`; `configuration/cli-configuration.set-command-path`; `script-support/script-context.from-entry-point` | sampled, excerpts or test names and assertions |
| The other tests in `core/`, `configuration/`, and `script-support/` | sampled by test name only, or skipped (budget) |
| `json-rpc/json-rpc-child-process.cs`, `json-rpc-client-builder.cs` | neighbour code, launch path only |

31 files were read in full and 12 in excerpts.

Status: complete
