# Challenge round 1

- Challenger: grok-4.7 / 784117
- Independence: different model for every open finding (raiser is claude-opus-5-6 on all of them)
- Snapshot: `5fd887f` in `/home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-amuru/master`
- Scope: the 118 rows whose status is `open`. The eight `merged` rows are covered by their survivors and have no separate verdict.
- Claims: `synthesis.md` corrections and survivor texts replace the boundary text where they differ. Boundary files were read as the claim, then the cited source was read again.
- Method: re-read the cited lines and tried to disprove each claim from control flow, a test, a Design region, or a caller. Targeted probes of the local SDK, `gh`, and `fzf` were used where a finding's impact is "the CLI rejects this" (named under those findings). No full build, test suite, or `ganda repo audit` was run. "No org caller" remains a search of the checkouts on this machine, the same limit synthesis recorded.
- Misses: none. No new `RR-x-NN` finding. Examined areas were not extended past the cited lines; sampled test areas stay sampled.

## Revised claims (round 2)

These eleven are `Revise`. Round 2 challenges the corrected claim, not the frozen boundary text.

| ID | Corrected claim |
|----|-----------------|
| RR-core-07 | `[]` and `[""]` share a mock key. No builder in this tree appends an empty argument, so the trigger is constructed. |
| RR-core-09 | A caller-set `TRACEPARENT` can still be paired with the activity's `TRACESTATE`. Leaving an inherited `TRACESTATE` in place when the activity has none is the Design and the test, not a defect. |
| RR-nativefs-02 | `MoveItem("a", "a/")` is a no-op after `GetFullPath`. `MoveItem("a", "a/b")` and a recursive copy into a child have no bound and can nest. |
| RR-nativetext-09 | One "\ No newline at end of file" marker for both sides is not a valid unified diff. The coarse full-file hunk is the Design at `text-diff.cs:6-7`, not a defect. |
| RR-nativetext-12 | The line path allocates per byte. The non-seekable byte path is a ring after a block read, not the same `WriteByte` loop. A block scan is still the shared fix. |
| RR-docs-04 | Delete guides and architecture docs whose APIs are gone (`exe/`, `TimeWarp.Cli`, `.Cached()`). Do not delete an ADR that still matches the code. Mascot files are named by task 133; the owner question stays. The "about 12,000 lines" total was not re-summed. |
| RR-docs-11 | The cited broken links hold. A recount of inline links is 46 (33 under `documentation/`, 13 under `analysis/`), not 48. |
| RR-gitrepo-09 | A failed tag lookup returns `IsNewVersion = false` with a null `LatestReleaseTag`. No tags returns `IsNewVersion = true`. The result can show the failure if the caller checks `IsNewVersion` first. Ganda tests the null tag first and prints "safe to release". The null worktree path and the empty version strings are as stated. |
| RR-gitrepo-10 | Do not delete `WorktreeAddNewBranchAsync`. `timewarp-ganda` branch `feature-groom-2026-12-17` calls it at `source/timewarp-zana/git/worktree-service.cs:90` and `:94`. The other named `Git` methods still have no caller on the masters that were searched. |
| RR-ghfzf-10 | `typed-builder-table.cs:25` limits the rule to Gh verbs. Delete unused entry points and typed results. Deleting unused options on verbs the org calls is still an open choice. |
| RR-x-02 | The two produced triggers hold (`@Agents.md`, and the four capitalized `.editorconfig` sections). The broken-link count in the evidence is 46, not 48. |

## Upheld (107)

The defect or opportunity is in the cited code. Where synthesis marked the trigger constructed, that label is part of the upheld claim. A one-line disproof attempt is under each id.

### RR-core-01

- Verdict: Uphold
- Evidence: `CompleteMock` (`command-result.cs:509-514`) returns the mock exit code and never reads `CommandResultValidation`. The strict file write is still `Stdout+Stderr` (`:1062`).
- Disproof: Every `CompleteMock` caller was checked, including TTY. None re-checks a non-zero mock exit. Trigger stays constructed: no org caller of `WithZeroExitCodeValidation`.

### RR-core-02

- Verdict: Uphold
- Evidence: `process.Start()` at `command-result.cs:689` runs before `TimeoutSession` at `:692`. `JsonRpcClient.StartAsync` (`json-rpc-client.cs:157-161`) sends `Start` without the caller token. `JsonRpcClientBuilder.StartAsync:57` sets `Started` before any token check. The child check at `json-rpc-child-process.cs:69` sees the machine token only.
- Disproof: The caller token is used later in `WaitForReadyOrSettledAsync` (`:163`), not as an input to `Start`.

### RR-core-03

- Verdict: Uphold
- Evidence: `AsJsonRpcClient` (`shell-builder.cs:213`) passes the raw executable. `GetCommandPath` and the `.cs` rewrite exist only in `command-extensions.cs:72-83`. `json-rpc/` does not mention `CliConfiguration` or `CommandMock`.
- Disproof: Searched `json-rpc/` for those names. Trigger stays constructed.

### RR-core-04

- Verdict: Uphold
- Evidence: The bare `catch` at `command-result.cs:764-766` returns `""` and does not call `Remember`. `CommandExecutionException` is rethrown (`:760`); a failed start is not that type.
- Disproof: The null-command branch six lines above does record `NeverRanExitCode`. This catch does not.

### RR-core-05

- Verdict: Uphold
- Evidence: `PipeCore` (`:837-838`) copies the upstream validation onto the pipeline. The grace path calls `ThrowIfStrictNonZero` (`:400-414`), which reads that merged value. A normal CliWrap execute applies the last stage's own validation.
- Disproof: The existing strict grace test sets strict on the last stage, so both values agree. Trigger stays constructed.

### RR-core-06

- Verdict: Uphold
- Evidence: `TimedOut` is `GraceElapsed` (`command-result.timeout.cs:315-321`), a live cancellation flag. After a normal `WaitForExitAsync` return, `command-result.cs:715` reads it again. This path never calls `NoteChildExit`. The forceful source is disposed only after that read.
- Disproof: The CliWrap path guards the same race with `ChildExitedBeforeDeadline` (`:376`). Trigger stays constructed.

### RR-core-08

- Verdict: Uphold
- Evidence: `FinishUnwind` (`script-context.cs:173-180`) calls `SetCurrentDirectory` and `OnExit` in one `try`. The empty `catch` skips `OnExit` when the restore throws.
- Disproof: There is no second `try` around `OnExit`. Trigger stays constructed.

### RR-core-10

- Verdict: Uphold
- Evidence: `SetCommandPath` (`cli-configuration.cs:26` and `:50`) checks `File.Exists` and stores the original string. `WithStandardInputFile` calls `Path.GetFullPath`. This method does not.
- Disproof: No later resolve-to-absolute on the stored override. Trigger stays constructed.

### RR-core-11

- Verdict: Uphold
- Evidence: Production completion is the ordered `when` filters at `command-result.cs:372-406` and the TTY copy at `:700-720`. The Ramani machine is under `tests/timewarp-amuru/command-completion/` and those tests do not run the runners.
- Disproof: Searched that test project for a real `CommandResult` execution. The steps build a `CommandOutput` only.

### RR-core-12

- Verdict: Uphold
- Evidence: 337 `return await Build().…Async` forwarders: 331 under `dot-net-commands/` and 6 in `fzf.cs`. The seven files RR-dotnet-09 would delete contain 120 of them. `ICommandBuilder` still has no timeout, grace, stdin, or `WithZeroExitCodeValidation`.
- Disproof: Recounted the forwarders. The 337 and the 120 match, so the two savings must not be added.

### RR-core-13

- Verdict: Uphold
- Evidence: `RunAndCaptureAsync` (`command-result.cs:898-916`) keeps two string builders and finishes through the string constructor, which places all stdout lines before all stderr lines and stamps `UtcNow` after exit. `SplitLines` drops trailing blank lines.
- Disproof: Compared with the line-collecting `CaptureAsync` path. The string overload cannot keep interleaving or per-line times.

### RR-core-14

- Verdict: Uphold
- Evidence: Timeout and grace are separate fields, merged by `MergeTimeout` and `GraceForSharedTimeout` (`command-result.cs:243-281`). A null timeout in `TimeoutSession` (`command-result.timeout.cs:379-386`) does not arm the grace.
- Disproof: "Grace with no timeout" can be written and changes no token.

### RR-core-15

- Verdict: Uphold
- Evidence: `File.Exists` is already false for a directory, so the directory `ArgumentException` at `cli-configuration.cs:38` is unreachable after the check at `:26`. `ToSummary`, `ToDetailedString`, and `WriteToConsole` have no caller in the org checkouts that were searched.
- Disproof: Searched those three names. Hits are the definitions.

### RR-jsonrpc-02

- Verdict: Uphold
- Evidence: `StopAsync` (`json-rpc-child-process.cs:131-134`) awaits `InputStream.DisposeAsync` before `TrySignalTerminate`. A dispose that does not return leaves the child running. A second `StopAsync` returns immediately because `Stopped` is already 1 (`:126-128`).
- Disproof: The order is in this file. The block itself is the .NET pipe `DisposeAsync` waiting on an in-flight write; that runtime fact was checked in the decompiled `BufferedFileStreamStrategy`, not by running a child. Trigger stays constructed.

### RR-jsonrpc-03

- Verdict: Uphold
- Evidence: `RunReadyAsync` (`json-rpc-session-activities.cs:43-69`) awaits `DrainOutboundAsync`, which awaits `WriteFrameAsync`, before it handles `pendingRead`. One task both writes and reads.
- Disproof: There is only one in-flight `ReadFrameAsync`. Nothing else drains stdout while that write is awaited. Trigger stays constructed.

### RR-jsonrpc-04

- Verdict: Uphold
- Evidence: `TrySignalTerminate` signals one pid. `WaitOrKillAsync` does not walk the tree. The stdout-closed path does call `Kill(entireProcessTree: true)` (`:229`), and that path waits a fixed 500 ms (`:220`), not `Grace`. `StopAsync` then awaits `StandardErrorTask` (`:152`) with no deadline of its own.
- Disproof: Compared the two kill paths. Trigger stays constructed.

### RR-jsonrpc-05

- Verdict: Uphold
- Evidence: `WriteRequest` (`json-rpc-frames.cs:32-47`) uses a default `Utf8JsonWriter` and appends one newline. `SerializeParams` (`json-rpc-client.cs:300`) serializes with the caller's options, and `WriteRawValue` copies that text, including newlines from `WriteIndented`.
- Disproof: The outer writer sets no `JsonWriterOptions`. Only embedded newlines split the frame. Trigger stays constructed.

### RR-jsonrpc-06

- Verdict: Uphold
- Evidence: `Parse` (`json-rpc-messages.cs:52-55`) uses `GetString() ?? "JSON-RPC error"`, so `""` is kept. `JsonRpcError` (`json-rpc-error.cs:16`) throws `ArgumentException` on empty. The catch at `json-rpc-client.cs:275` does not list `ArgumentException`.
- Disproof: `??` does not replace an empty string. Trigger stays constructed.

### RR-jsonrpc-07

- Verdict: Uphold
- Evidence: The inner catch (`json-rpc-child-process.cs:195`) excludes `OperationCanceledException`. An observer that throws it hits the outer catch (`:200-202`) and the method returns, which ends the stderr loop.
- Disproof: The observer call is the only statement in that inner `try`. Trigger stays constructed.

### RR-jsonrpc-08

- Verdict: Uphold
- Evidence: `Classify` (`json-rpc-frames.cs:106-109`) returns `Ignored` when `method` is present, including a request that also has `id`. `RunReadyAsync` writes no error frame for that kind.
- Disproof: No other writer of a method-not-found reply.

### RR-jsonrpc-09

- Verdict: Uphold
- Evidence: `OnFault` passes `Exception.Message` into a string. The bad-frame throw (`json-rpc-session-activities.cs:59`) carries no line text. The client builds `JsonRpcException` from `FaultReason` only.
- Disproof: `FailPending` does not store the exception or set `InnerException`.

### RR-jsonrpc-10

- Verdict: Uphold
- Evidence: `Send` carries an id; the client looks the entry up and later sends `Release` (`json-rpc-client.cs:81-93`). The signal records have no completion source. `JsonRpcInFlight` already has one.
- Disproof: `Release` exists on `Exited` and `Faulted` only to drop an id the client does not own.

### RR-jsonrpc-11

- Verdict: Uphold
- Evidence: `ReadFault` is used from tests, not production. `TryReadId(string)` is test-only. `JsonRpcInFlight.Id` is never read. The iOS and tvOS branches are unreachable on `net11.0`.
- Disproof: Grepped production for those names. Hits are declarations and tests.

### RR-jsonrpc-12

- Verdict: Uphold
- Evidence: `ReadInbound` parses the frame to classify it, `Complete` stores the raw line, and `JsonRpcMessages.Parse` parses it again. `{"id":"1","error":null}` is a `Response` because `error` exists (`json-rpc-frames.cs:105`), then `Parse` skips a null error and throws because `result` is missing.
- Disproof: Walked both parsers on that payload. They disagree.

### RR-gitrepo-01

- Verdict: Uphold
- Evidence: `FindDirectories` (`repo-clean-service.cs:135-171`) collects every non-link directory named `bin` or `obj`. `HasTrackedFilesAsync` (`:204-210`) treats a failed or empty `git ls-files` as "has tracked files" only when stdout is non-empty or git fails; an ignored `node_modules/**/bin` is empty and is deleted.
- Disproof: `timewarp-ramani` `.github/workflows/workflow.yml:120` runs `npm ci --prefix tests/mermaid-parse`, then `:149-152` runs `dev workflow`, whose first step is this clean. The named package `bin` folders were not re-listed on disk.

### RR-gitrepo-02

- Verdict: Uphold
- Evidence: `CleanAsync_WhenInGitRepo_ShouldDeleteObjDirectories` (`repo-clean-service.cs:55-69`) calls `CleanAsync` on `Git.FindRoot()` of the current directory, which is this checkout, and only deletes `test-obj-dir` in `finally`.
- Disproof: The sibling test in the same file already uses a temporary repository. This one does not.

### RR-gitrepo-03

- Verdict: Uphold
- Evidence: `BranchFromOriginHead` (`git.get-default-branch.cs:65-74`) strips a leading `origin/`. `GetCommitsAheadOfDefaultBranchAsync` (`git.get-commits-ahead.cs:56-64`) then runs `rev-list --count <name>..HEAD` against that local name.
- Disproof: The count is not `origin/<name>..HEAD`. A missing local branch fails the rev-list.

### RR-gitrepo-04

- Verdict: Uphold
- Evidence: `RepoCleanService` (`repo-clean-service.cs:30`) takes `ITerminal` in a public constructor. `timewarp-amuru-tools.csproj` references `TimeWarp.Amuru` and `NuGet.Versioning`, not `TimeWarp.Terminal`. The type is on the shipped public API.
- Disproof: Nothing fails today, and the finding says so. The public signature still exposes a type this package does not declare.

### RR-gitrepo-05

- Verdict: Uphold
- Evidence: `WorktreeRemoveAsync` opens `worktreePath/.git` from the process directory and passes the same relative path to git with the main repository as the working directory (`git.worktree-remove.cs:39-41` and `:60`).
- Disproof: Nothing calls `GetFullPath` on `worktreePath`. Ganda's caller passes a full path. Trigger stays constructed.

### RR-gitrepo-06

- Verdict: Uphold
- Evidence: A page 404, a missing `@id`, or a missing `items` array returns without an error (`nuget-package-service.cs:369-395`) and the snapshot is still stored as found. An index with no `items` is an empty found list (`:333-337`).
- Disproof: The cache predicate keeps that snapshot. Trigger stays constructed.

### RR-gitrepo-07

- Verdict: Uphold
- Evidence: `repo-check-version-service.cs:143` compares versions with `string.Equals`. Feed versions are normalized (`nuget-package-service.cs:99`), so `2.0` does not match `2.0.0`.
- Disproof: This repo's props version is already normalized. The comparison is still text. Trigger stays constructed.

### RR-gitrepo-08

- Verdict: Uphold
- Evidence: The parameterless constructor stores the static `ProcessRegistrations` dictionary (`nuget-package-service.cs:40-50`). A second public constructor takes `HttpMessageHandler` (`:54`). Ganda's feed reader passes a handler to get a private cache, and two dev CLIs leave the service unregistered because of the extra constructor.
- Disproof: Read those three call sites. They match the two workarounds.

### RR-gitrepo-11

- Verdict: Uphold
- Evidence: The only production caller found is ganda's `repo-check-version` command. `TryReadCsprojVersionOverride` still loads every csproj under `source/` for a literal `<Version>` (`repo-check-version-service.cs:180-210`). This repo's source csprojs have none.
- Disproof: Did not re-scan every org master's csproj. The scan and the single caller are in the code that was read.

### RR-gitrepo-12

- Verdict: Uphold
- Evidence: `CleanLocalFeedAsync` deletes only `TimeWarp.Amuru.*.nupkg` and the directories `timewarp.amuru` and `timewarp.amuru.tools` (`repo-clean-service.cs:90` and `:124-127`). The only production caller found is `tools/dev-cli/endpoints/clean-command.cs`.
- Disproof: Searched `CleanLocalFeedAsync` across the org checkouts on this machine. The "twenty-four registrations" count was not re-counted; the filter and the single caller hold, which is what the deletion rests on.

### RR-gitrepo-13

- Verdict: Uphold
- Evidence: `git.get-repository-name.cs:23`, `git.set-upstream.cs:35`, `git.worktree-add.cs:19`, and `git.worktree-add-new-branch.cs:23` call `Shell.Builder("git")` and set the working directory themselves. `GetWorktreePathAsync` parses porcelain beside `WorktreePorcelainParser`.
- Disproof: `clone-bare.cs` also bypasses `GitBuilder`. The blank-line branch in the parser does not see git's separators after `RemoveEmptyEntries`.

### RR-gitrepo-14

- Verdict: Uphold
- Evidence: `DeleteDirectoriesAsync` (`repo-clean-service.cs:173-201`) repeats the tracked-file check, the delete, and the two exception handlers, and skips the reparse check that `TryDeletePathAsync` (`:263-308`) has. Both start `git ls-files` per path.
- Disproof: Compared the two methods. The "about 80 processes" figure was not timed.

### RR-gitrepo-15

- Verdict: Uphold
- Evidence: `ParseVersion`, `CompareVersions`, and `GetUpdateType` use no fields (`nuget-package-service.cs:154-217`) but sit on the interface. `GetUpdateType` returns five literal strings. The test doubles compare with `string.Compare`, which orders `beta.10` before `beta.9`.
- Disproof: Read the three methods and the test doubles.

### RR-build-01

- Verdict: Uphold
- Evidence: Root `Directory.Build.props:14` sets `GeneratePackageOnBuild` with no configuration condition, and `PackageOutputPath` is `artifacts/packages/` (`msbuild/repository.props:11`). Both packable csprojs set it again at line 8. `dev build` is Release (`build-command.cs:38-39`). `dev test` runs `run-tests.cs` with no configuration (`test-command.cs:44-47`), and `tests/timewarp-amuru/Directory.Build.props:14-15` references both packable projects, so the Debug build packs over the same file names. `dev workflow` runs build, then test (`workflow-command.cs:195-214`). CI uploads `artifacts/packages/*.nupkg` after that workflow.
- Disproof: The overwrite path is this order. The cached DLL's `DebuggableAttribute` was not re-decoded; the props and the workflow are enough for the cause.

### RR-build-02

- Verdict: Uphold
- Evidence: `build-command.cs:55` and `test-command.cs:53` call `Environment.Exit(1)`. `workflow-command.cs` only sees a failure if the handler returns (`StopOnFailure` at `:199` and `:217`).
- Disproof: `verify-samples-command.cs` sets `Environment.ExitCode` and returns. These two do not.

### RR-build-03

- Verdict: Uphold
- Evidence: `source/.editorconfig:6-15` puts `RS0026.severity = none` under the section for `json-rpc-session-machine.cs` only. Root `.editorconfig:306`, `:315`, `:322`, and `:327` name `Scripts`, `Tests`, `Samples`, and `Source`. Those folders are lowercase here, and `Scripts` does not exist.
- Disproof: EditorConfig section matching is case-sensitive on Linux. No tracked file matches those four sections.

### RR-build-04

- Verdict: Uphold
- Evidence: `build-command.cs:38-48`, `test-command.cs:44-48`, and `verify-samples-command.cs` call `CaptureAsync` and print after the child returns.
- Disproof: A cancel or a hang therefore shows none of the child's output. The handlers do not stream.

### RR-build-05

- Verdict: Uphold
- Evidence: `tools/dev-cli/Directory.Build.targets:11-45` still lowers AMURU0001 for four DevCli files. Those files call `DotNet.Builder()` or `Gh` builders. Their remaining `Shell.Builder` calls are `git`.
- Disproof: Searched the four files for `Shell.Builder("dotnet")` and `Shell.Builder("gh")`. None.

### RR-build-06

- Verdict: Uphold
- Evidence: This repo defines `CheckTagPinAsync`, `CheckHeadAncestorOfMasterAsync`, `LocateCiRunAsync`, and `DownloadPackagesArtifactAsync` in `workflow-command.cs`. The same names are local code on the masters of nuru, builder, multiavatar, muundo, ramani, taratibu, pele, and Roslynk.
- Disproof: Matched the method names. The bodies were not diffed.

### RR-build-07

- Verdict: Uphold
- Evidence: `shell-builder-analyzer.cs:190-192` tells an unknown dotnet verb to use `DotNet.Tool().Run`. `DotNet.Builder()` exists at `dot-net.base.cs:16` and is named in neither message.
- Disproof: Traced `ReportDotNet` against the verb tables. Deleting builders (RR-dotnet-09) without moving those verbs and fixing this message would point callers at the wrong API.

### RR-build-08

- Verdict: Uphold
- Evidence: `Directory.Packages.props:35-37` is a self-pin comment with no pins. Dev CLI turns warnings back on and still silences removed rule RCS1046. `AnalyzerReleases.Shipped.md` is only a header. `verbose` in `build-command.cs` is hardcoded false.
- Disproof: Read each cited file. The leftovers are unused or contradictory.

### RR-nativefs-01

- Verdict: Uphold
- Evidence: `CopyGlob` (`direct.copy-item.cs:88-108`) copies each matched file to `destination/Name` only. A recursive match of both a directory and a file inside it writes the file twice, the second time flattened, and can overwrite.
- Disproof: Nothing drops a descendant already copied inside a matched directory. Trigger stays constructed.

### RR-nativefs-03

- Verdict: Uphold
- Evidence: After `Directory.Move` throws, `MoveDirectory` (`direct.move-item.cs:95-102`) copies then `RemoveItem(..., force: true)`. `CopyDirectory` skips reparse children (`direct.copy-item.cs:122-137`), so the delete removes links that were not recreated.
- Disproof: No `LinkTarget` is recreated. Trigger stays constructed.

### RR-nativefs-04

- Verdict: Uphold
- Evidence: Force sets `FileInfo.IsReadOnly = false` before delete (`direct.remove-item.cs:22-26` and `:63-74`). On Unix that changes the inode mode shared by every hard link. `IsReparsePoint` is false for a hard link.
- Disproof: The tests stop directory and file symlinks from being followed. They do not exclude another name of the same inode. Trigger stays constructed.

### RR-nativefs-05

- Verdict: Uphold
- Evidence: `PatternImpliesRecursive` (`glob-matcher.cs:49-52`) is true only for `**`. `GetChildItem` of `src/*/readme.md` walks one level, produces no nested relative path, and returns success with an empty result.
- Disproof: `GlobMatcher.IsMatch` can match that pattern. The walk never feeds it a nested path unless recursion is already on. Trigger stays constructed.

### RR-nativefs-06

- Verdict: Uphold
- Evidence: `Fail` (`commands.shared.cs:51-64`) replaces `DirectoryNotFoundException` with a fixed phrase and prefixes the path passed to `Invoke`. `MoveItem` passes the source, so a missing destination parent is named as the source.
- Disproof: `MoveFile` already throws `DirectoryNotFoundException` with the missing parent (`direct.move-item.cs:69`). `Fail` drops that text. Trigger stays constructed.

### RR-nativefs-07

- Verdict: Uphold
- Evidence: For `C:\*.txt`, after `\` is rewritten to `/`, `SplitGlobPath` (`glob-matcher.cs:39-44`) leaves root `C:`. On Windows `C:` is the current directory of that drive, not `C:\`.
- Disproof: Only an empty root is rewritten to `/`. Trigger stays constructed.

### RR-nativefs-08

- Verdict: Uphold
- Evidence: On Windows the normalized paths are compared `OrdinalIgnoreCase`, and equality returns (`direct.move-item.cs:29-34`) before `File.Move`.
- Disproof: There is no second path that performs a case-only rename. Trigger stays constructed.

### RR-nativefs-09

- Verdict: Uphold
- Evidence: `CreateFile` (`direct.new-item.cs:56-62`) updates the timestamp only when `File.Exists` is already true. Otherwise `File.WriteAllBytes` replaces the path with an empty file. The check and the write are separate calls.
- Disproof: A file created between the two calls is truncated. Trigger stays constructed.

### RR-nativefs-10

- Verdict: Uphold
- Evidence: The file commands, text commands, and aliases named in the survivor have no caller in the org checkouts that were searched. `PathResolver` is used and is not part of this deletion. `native/text` uses the walk only for a folder path or an include/exclude glob.
- Disproof: Searched ganda, nuru, and architecture for the command names. No caller of this surface outside the package and its tests. Task 127's decision to keep the surface is the owner question synthesis already recorded; it does not make the unused code have a caller.

### RR-nativefs-11

- Verdict: Uphold
- Evidence: Copy is public as `Commands.CopyItem`, `Commands.Cp`, `Direct.CopyItem`, `Direct.Cp`, `Bash.Cp`, and `Bash.CpDirect`. `Bash.Ls` forwards only a path. `Commands.GetChildItem` also takes recursive, pattern, and exclude.
- Disproof: The alias bodies call the narrower overloads. The extra parameters are not forwarded.

### RR-nativefs-12

- Verdict: Uphold
- Evidence: `FileSystemWalk.Enumerate` is synchronous. `Direct.GetChildItem` and `Direct.FindItem` `await Task.Yield()` after entries. The command wrappers repeat that loop.
- Disproof: The only await in those `Direct` methods is `Task.Yield`.

### RR-nativefs-13

- Verdict: Uphold
- Evidence: `GetContent`, `RemoveItem`, and `SetLocation` have their own catch blocks. Move, copy, find, new-item, and get-item-property call the shared `Invoke`. `GetContent` does not map `DirectoryNotFoundException` to the short message.
- Disproof: Those three bodies are not calls to `Fail`.

### RR-nativefs-14

- Verdict: Uphold
- Evidence: `FileSystemWalk.Walk` does not catch, so the first unreadable directory throws. `TextFiles.WalkDirectory` yields the error and continues (`text-files.cs:202-218`). The name-only glob test is copied in four places.
- Disproof: `FindItem` cannot keep entries already seen once `Enumerate` throws.

### RR-nativefs-15

- Verdict: Uphold
- Evidence: A missing path throws. The object that is returned always has `Exists = true`, with `IsFile` and `IsDirectory` from opposite branches (`direct.get-item-property.cs:22-56`). `ItemType` is already `File` or `Directory`.
- Disproof: No returned `ItemProperty` can have `Exists` false or both flags true.

### RR-nativetext-01

- Verdict: Uphold
- Evidence: `ReadFile` (`tail-engine.cs:258`) reads `FileStream.Length` and its catch list omits `NotSupportedException`, so a pipe path leaves the operand loop. A reported length of 0 returns without reading (`tail-slice.cs:246-250`).
- Disproof: Nothing treats length 0 or a short `/sys` size as "read forward." Trigger stays constructed.

### RR-nativetext-02

- Verdict: Uphold
- Evidence: `WalkDirectory` skips directory reparse points and yields file links (`text-files.cs:222-249`). `ResolveTarget` (`text-replace.cs:136-146`) writes the final target, so one file can be edited twice or a file outside the folder can be edited.
- Disproof: A broken symlink fails open. That is a different failure, not a guard against the follow. Trigger stays constructed.

### RR-nativetext-03

- Verdict: Uphold
- Evidence: The file is folded to `\n` before the match. The replacement goes through `Match.Result` unchanged (`text-replace.cs:82-94`). `NewlineStyle.Apply` then turns every `\n` into `\r\n` for a CRLF file, so a replacement that already contains `\r\n` becomes `\r\r\n`.
- Disproof: The CRLF test inserts `\n` only. Trigger stays constructed.

### RR-nativetext-04

- Verdict: Uphold
- Evidence: `Poll`'s `catch (IOException)` (`tail-engine.cs:298-319`) includes the write to the caller stream. A broken-pipe `IOException` is ignored and the loop waits until the token is canceled.
- Disproof: Follow never checks that stdout is still open. Trigger stays constructed.

### RR-nativetext-05

- Verdict: Uphold
- Evidence: `OpenError` (`tail-engine.cs:408-416`) returns "Is a directory" when `Exception.Message` contains "directory". A sharing-violation message includes the path, so a path that contains that word matches after `Directory.Exists` was already false.
- Disproof: The `UnauthorizedAccessException` arm already covers access denied. The substring test also sees the path. Trigger stays constructed.

### RR-nativetext-06

- Verdict: Uphold
- Evidence: Both search loops (`text-search.cs:47` and `:114`) treat `ReadLine` as one line. Those APIs end a line on a lone `\r`, so `foo` in `a\rb\nfoo\n` is line 3.
- Disproof: Search does not split on `\n` only. Trigger stays constructed.

### RR-nativetext-07

- Verdict: Uphold
- Evidence: The save note is skipped only when `!cut && !Capped` (`tail-engine.cs:198-211`). One line larger than the cap has `seen == 1`, so `-n 10` is not a cut, but `Capped` still writes "showed last 10 of 1 lines".
- Disproof: The capture stream stops the file at the limit and still returns every byte to the slice. Trigger stays constructed.

### RR-nativetext-08

- Verdict: Uphold
- Evidence: A caller-supplied `StreamDirectory` still goes through `Directory.CreateDirectory`, mode 0700, and `Cleanup` (`tail-store.cs:43-50`). `Cleanup` deletes every `tail-*` file older than 24 hours (`:137-142`).
- Disproof: The public path has no "created by this call" check. Trigger stays constructed.

### RR-nativetext-10

- Verdict: Uphold
- Evidence: `Commit` and `CommitAsync` (`text-replace.cs:165-166` and `:187-188`) write the temp file with `WriteAllBytes`, then `CopyUnixMode`. The create uses the process umask. `TailStore` creates with mode 0600 before any byte is written.
- Disproof: The replace temp file never sets `UnixCreateMode`. Trigger stays constructed.

### RR-nativetext-13

- Verdict: Uphold
- Evidence: `Help` and `Version` are bools on `TailOptions` (`tail-options.cs:35-37`). `TailEngine` returns early when either is set (`tail-engine.cs:45-48`). A failed parse still returns a default `TailOptions` that would run, plus an error string.
- Disproof: Help, version, and failure are not separate result types. The caller must test the flags before `Direct.Tail`.

### RR-nativetext-14

- Verdict: Uphold
- Evidence: `SimpleMatch` only `Regex.Escape`s the pattern (`text-patterns.cs:106`). The replacement always goes through `Match.Result` (`text-replace.cs:94`), so `$` in the replacement is a substitution.
- Disproof: There is no branch that inserts the replacement unchanged.

### RR-nativetext-15

- Verdict: Uphold
- Evidence: The same private non-seekable `PipeStream` is declared in `commands.tail.cs`, `commands.tail.compare.cs`, `commands.tail.follow.cs`, `commands.tail.save.cs`, and `commands.tail.save.full-store.cs`.
- Disproof: The five classes are copied, not shared.

### RR-dotnet-01

- Verdict: Uphold
- Evidence: `dot-net.list-packages.cs:166-171` emits `list`, `package`, then the project. The SDK form is `dotnet list <project> package`. `dotnet list package app.csproj` exits 1 with "Unrecognized command or argument".
- Disproof: Re-ran that command against SDK 11.0.101. Add and Remove still insert the project before the verb. Trigger stays constructed: no org caller of `ListPackages` with a project.

### RR-dotnet-02

- Verdict: Uphold
- Evidence: `ToListAsync` (`dot-net.list-packages.cs:277-280`) returns `Stdout.Split('\n')` and never reads `Success`. A failed `dotnet list` puts usage text on stdout.
- Disproof: Captured stdout and stderr of a failing list. The usage lines come back as entries. Trigger stays constructed.

### RR-dotnet-03

- Verdict: Uphold
- Evidence: `dot-net.tool.run.cs:48-51` appends tool arguments with no `--`. The Design at `:6-7` says the separator is unnecessary. `dotnet tool run not-a-real-tool --help` exits 0 and prints `dotnet tool run` help. The same call with `-- --help` exits 1 with "Cannot find a tool".
- Disproof: Ran both forms. `timewarp-flexbox/runfiles/test.cs` passes arguments through this builder. Ganda already inserts `--` itself.

### RR-dotnet-04

- Verdict: Uphold
- Evidence: `dot-net.run.cs:233-246` and `:259-262` emit `--no-dependencies`, `--nologo`, and `--force` before `--`. A file-based program started with those flags received them as its own arguments.
- Disproof: Ran `dotnet run --force --no-dependencies --nologo --file app.cs -- a`. `dotnet run --help` does not list those three options. Trigger stays constructed.

### RR-dotnet-05

- Verdict: Uphold
- Evidence: The repair builder adds `--temp-dir` (`dot-net.workload.cs:830-833`). `dotnet workload repair --temp-dir …` reports that flag as unrecognized. `dotnet workload install --help` lists `--temp-dir`.
- Disproof: Ran the repair command with an extra unknown flag so parsing stopped before any repair. Trigger stays constructed.

### RR-dotnet-06

- Verdict: Uphold
- Evidence: `dot-net.build.cs:255` writes `--property:Name=Value` with no encoding. The same interpolation is in clean, pack, publish, restore, run, and test. `dotnet build empty.csproj "--property:Foo=A;B"` fails with MSB1006 "Switch: B". `"--property:Foo=A%3BB"` succeeds.
- Disproof: Quoted the semicolon so the shell could not split it. The other builders were not each executed; their format string is the same. Trigger stays constructed.

### RR-dotnet-07

- Verdict: Uphold
- Evidence: `Tag` (`dot-net.build-telemetry.cs:48-60`) calls `SetTag` on `Activity.Current` for the same three names. A later command replaces the earlier values. A later command with no configuration leaves the previous configuration tag in place.
- Disproof: Read `timewarp-state` `verify-samples-command.cs`: it builds, publishes, packs, then builds again on one command span. The last `build.command` is `build`.

### RR-dotnet-08

- Verdict: Uphold
- Evidence: `dot-net.nu-get.cs:232-236` and `:367-370` put the API key in argv. `dotnet nuget push --help` and `delete --help` say a missing key is read from `NUGET_API_KEY`.
- Disproof: Read the help text. Did not execute a push. The argv placement is in this source.

### RR-dotnet-09

- Verdict: Uphold
- Evidence: The seven builder files are still present, with analyzer rows. Searches of the ganda, nuru, architecture, mediator, and flow masters on this machine found no call to `DotNet.Workload(`, `Watch(`, `Sln(`, `ListPackages`, `PackageSearch`, or `RemovePackage(`.
- Disproof: That search is a sample of masters on this machine, the same limit synthesis stated. It did not turn up a caller. RR-build-07 must move the deleted verbs before this deletion, as synthesis ordered.

### RR-dotnet-10

- Verdict: Uphold
- Evidence: Option state is a private field, a `With…` method, and an `if` in `Build()`. The same `--property:` loop is copied across the build-family builders.
- Disproof: The shape is in the files. The stated field count was not re-counted one by one; the repetition is the claim.

### RR-dotnet-12

- Verdict: Uphold
- Evidence: `dot-net.cli-smoke.cs` runs Build, Restore, Run, Publish, Pack, Test, DevCerts, a few NuGet verbs, Watch, and Tool. It has no case for `ListPackages`, `AddPackage`, `RemovePackage`, `PackageSearch`, `Reference`, `Sln`, `New`, `Workload`, `UserSecrets`, `Format`, or `MsBuild`.
- Disproof: Listed the test methods. Workload validation does set one bogus verbosity, so "no options" is slightly broad. The missing builders and the broken combinations in RR-dotnet-01, 03, 04, and 05 are still untested against the SDK.

### RR-dotnet-13

- Verdict: Uphold
- Evidence: Tool install emits `--global` and `--tool-path` together (`dot-net.tool.install.cs:125-138`). The SDK allows only one. The gh pairs named in the merged gh finding (slurp with jq, watch with json, comments with json, and the others) are rejected by `gh`.
- Disproof: Ran `dotnet tool install … --global --tool-path` and the gh pairs. Do this after the deletions, as the survivor says.

### RR-dotnet-14

- Verdict: Uphold
- Evidence: `dot-net.run.cs:131-134` replaces `ProgramArguments` on a second call. `dot-net.base.cs:48-53`, test options, `dot-net.watch.cs:141-144`, and `dot-net.tool.run.cs:36-39` append. Null is ignored by some and throws from `AddRange` on others.
- Disproof: Compared the five methods. No shared implementation makes them mean the same thing.

### RR-dotnet-15

- Verdict: Uphold
- Evidence: `dot-net.md:25` says several builders expose only `RunAsync` and `CaptureAsync`. Each also has `PassthroughAsync`, `TtyPassthroughAsync`, and `SelectAsync`. The page omits `MsBuild` from the `WithProperty` list and says every builder has `WithWorkingDirectory`. `DotNetNuGetPushBuilder` does not.
- Disproof: Checked those members. `tools/dev-cli/telemetry.md:13` still omits `msbuild` from `build.command`. The fix is the document.

### RR-ghfzf-01

- Verdict: Uphold
- Evidence: `AddOption` (`gh.command-builder.cs:124-130`) skips null, empty, and whitespace. `gh.pr.merge.cs:84-99` therefore drops an empty subject, body, or `--match-head-commit`.
- Disproof: `gh issue create --title t` stops with "must provide `--title` and `--body`". The same command with `--body ""` gets past that check. No issue was created. Trigger stays constructed for the org's current callers; the drop is in this code.

### RR-ghfzf-02

- Verdict: Uphold
- Evidence: `BuildStdin` (`fzf.cs:126-134`) joins items with `\n`. `WithRead0` (`fzf.scripting-options.cs:50-53`) adds `--read0` and does not change the joiner. `fzf --read0` then treats the newline-joined list as one item.
- Disproof: Ran `fzf --read0 --filter=alp` on `alpha\nbeta\n`. It printed both lines as one match. Trigger stays constructed.

### RR-ghfzf-03

- Verdict: Uphold
- Evidence: `FromStdin` only sets `UseStdin` (`fzf.input-methods.cs:39-42`). `Build` (`fzf.cs:86-88`) then calls `Shell.Run("fzf", …)` with no stdin string, the same as the default branch. `SelectAsync` and `CaptureAsync` do not open the caller's stdin. Passthrough does (`command-result.cs:626-629`).
- Disproof: Followed `Build()` into the CliWrap setup. An empty `FromInput` falls through the same branch. Trigger stays constructed.

### RR-ghfzf-04

- Verdict: Uphold
- Evidence: `BuildFileListInput` (`fzf.cs:153-160`) sets `AttributesToSkip = FileAttributes.None` and recurses. `Directory.EnumerateFiles` then follows directory links. The core walk's Design says it does not.
- Disproof: Ran those `EnumerationOptions` on a directory link and stopped at 30 paths so a cycle could not hang. Trigger stays constructed.

### RR-ghfzf-05

- Verdict: Uphold
- Evidence: `GetStatusAsync` (`gh.auth.status.cs:43-46`) returns signed-out on any unsuccessful exit, and `:87` is signed-in only when state is `success`. A transport failure and a successful JSON body whose state is not `success` both become signed out.
- Disproof: Did not repeat an unreachable-proxy run. Both paths in this file still collapse to signed out. Trigger stays constructed.

### RR-ghfzf-06

- Verdict: Uphold
- Evidence: `UseJsonFields` (`gh.command-builder.cs:231-235`) clears JSON fields and jq and leaves `--comments`. `gh.pr.view.cs:28-31` calls it on the same builder the caller holds. `gh pr view --comments --json title` returns "specify only one of `--comments` or `--json`".
- Disproof: Ran that pair. `ListRunsAsync` uses the same in-place call. Trigger stays constructed.

### RR-ghfzf-07

- Verdict: Uphold
- Evidence: `gh.telemetry.cs:36-39` tags `gh.repo` with the repository string as given. `EndpointPath` strips userinfo only for the API endpoint. The Design says tokens never reach a tag.
- Disproof: The tag is set in `Start` before gh runs, so a URL that contains userinfo is tagged even if gh later rejects it. Trigger stays constructed. No real token was sent.

### RR-ghfzf-09

- Verdict: Uphold
- Evidence: `SelectAsync` (`fzf.cs:119-121`) returns trimmed stdout, or `""` from the bare catch in `command-result.cs:764-766`. It does not branch on fzf exit 1, 2, or 130.
- Disproof: Ran fzf with no match (exit 1) and with `--not-a-real-flag` (exit 2). Both are indistinguishable from an empty selection once they go through this method, except that exit 2 still throws from fzf's own failure only when validation is strict. Default validation returns the text.

### RR-ghfzf-11

- Verdict: Uphold
- Evidence: The three ganda call sites use `FromInput` and a handful of display options. The fzf folder has 74 distinct public builder methods and no `WithArgument`.
- Disproof: Counted the public methods and searched ganda master for `FromFiles` and `WithRead0`. No callers there. Add `WithArgument` before deleting options, as synthesis ordered.

### RR-ghfzf-12

- Verdict: Uphold
- Evidence: `GhCommandBuilder` is constructed only inside this assembly (`gh.command-builder.cs:28`), and the span opens in `ExecuteAsync`. There is no general `Gh` entry. Ganda's `github-cli-invocation.cs` still uses `Shell.Builder("gh")` for verbs with no typed builder.
- Disproof: `typed-builder-table.cs:25` closes which verbs get a class. It does not give those raw calls a span.

### RR-ghfzf-13

- Verdict: Uphold
- Evidence: `gh.run.cs:25` takes `Download(string runId)`. `gh.pr.cs:23` and `:33` take text selectors. `GhWorkflowRun.DatabaseId` is a `long`.
- Disproof: Read the signatures. A number cannot be passed without `ToString`.

### RR-ghfzf-14

- Verdict: Uphold
- Evidence: `fzf.cs:16-17` says `Pipe` has no options overload and that options reach only the source command. `fzf.cs:83` passes `CommandOptions` into `Pipe`, whose overload is `command-result.cs:787-794`. The two `UseStdin` branches at `:86-91` return the same call.
- Disproof: Read `CommandOptions_Should_ReachTheFzfStage`. The Design sentence is the one that is wrong.

### RR-docs-01

- Verdict: Uphold
- Evidence: `CLAUDE.md:1` is `@Agents.md`. The tracked file is `AGENTS.md`. `Agents.md` does not exist. Claude's import match is case-sensitive on Linux.
- Disproof: This review session still saw `AGENTS.md` because the harness loads that filename itself. That does not make `@Agents.md` resolve.

### RR-docs-02

- Verdict: Uphold
- Evidence: `skills/tw-amuru/SKILL.md:43` and `:49` call `Shell.Builder("dotnet", …)` with `build` or `test`. `typed-builder-table.cs` reports those verbs as AMURU0001. The skill does not mention `Gh`.
- Disproof: Compared the skill samples with the analyzer table. The samples are the calls the analyzer rejects.

### RR-docs-03

- Verdict: Uphold
- Evidence: `readme.md:55` says it documents the 2.0 API and names package `3.0.0-beta.4`. `source/Directory.Build.props:9` is `3.0.0-beta.18`, and the readme documents `WithStandardInputFile` and `AsJsonRpcClient`. `documentation/user/installation.md:65` and `:74` still name `1.0.0-beta.10`, and the install commands have no `--prerelease`.
- Disproof: Did not re-query nuget.org for which version `dotnet add package` resolves. The version strings in the documents disagree with the props.

### RR-docs-05

- Verdict: Uphold
- Evidence: `how-to-use-script-context.md` calls `GetLinesAsync`, `ExecuteAsync`, and `Shell.Builder("dotnet", "build")`. `Shell` (`shell.cs`) takes one command string and has none of those methods. The three samples set preview properties the guide requires.
- Disproof: The cited calls use members that are not on the type. The guides were not recompiled; the members are absent in source.

### RR-docs-09

- Verdict: Uphold
- Evidence: `cliwrap-exit-code-tests/readme.md` blames `CommandResultValidation.None` and names `03-failing-commands.cs` and `04-without-validation.cs`, which are not in the folder. No workflow names the folder.
- Disproof: The Design of `command-result.cs` does not say both pipes must stay connected. The folder's stated cause does not match the code, and the folder has no caller.

### RR-docs-12

- Verdict: Uphold
- Evidence: `AGENTS.md:42` points at `.ai/04-csharp-coding-standards.md`, which does not exist. `:11` says NetAnalyzers matches SDK 11.0.100. `Directory.Packages.props` pins 11.0.101. `:23` stops the shipped surface at beta.2 plus two members. `PublicAPI.Shipped.txt` also contains `Gh` and `Tail`. `:38` still says `rm -rf`.
- Disproof: Read those lines against the manifests and the shipped API files.

### RR-docs-13

- Verdict: Uphold
- Evidence: `releasing.md` lists eight guards and says the command tags `HEAD`. The pinned DevCli adds an attestation guard whose unset mode is Require, and this repo's `dev.jsonc` sets no mode. The command tags `targetSha` and adds `--prerelease` for a beta version, which the guide omits.
- Disproof: Read the pinned DevCli sources and `dev.jsonc`. Did not run a release.

### RR-docs-14

- Verdict: Uphold
- Evidence: `Git` has 23 public method names. `git-commands.md` has sections for ten of them. `FetchAsync`, `WorktreeAddAsync`, `WorktreeRemoveAsync`, and `CloneBareAsync` have none.
- Disproof: Listed the public `Git` methods and the `###` headings. The "complete" line at the top of the reference is the drift.

### RR-docs-15

- Verdict: Uphold
- Evidence: `readme.md:1` uses a relative `src="assets/mascot/amuru-hero.png"`. `source/Directory.Build.props:14` packs that readme as the package page. Relative documentation links have no repository root on nuget.org.
- Disproof: Did not re-open the nuget.org page. The packed file is the readme, and the image src is relative.

### RR-x-01

- Verdict: Uphold
- Evidence: `typed-builder-table.cs:25` limits "the verbs the org calls" to Gh. The Design regions of `dot-net.cs`, `gh.cs`, `fzf.cs`, and `git.cs` state no such rule for the rest of the surface. `Gh` has no general entry, `Fzf` has no `WithArgument`, and the analyzer names `DotNet.Tool().Run` rather than `DotNet.Builder()`.
- Disproof: Checked ganda and nuru for `CliConfiguration` and found none. Did not repeat the 31-checkout census. The gap is the absence of a rule in an intent source, which is what was read.

## Revised findings

### RR-core-07

- Verdict: Revise
- Evidence: `CreateKey` (`testing/mock-state.cs:129-131`) is `executable + NUL + string.Join(NUL, arguments)`. `string.Join` of `[]` and of `[""]` are both empty, so both keys are `exe\0`.
- Disproof: Searched `source/` for a builder that appends `""` or `string.Empty`. None. `["a"]` versus `["a", ""]` do not collide.
- Correction: The collision is real. The trigger is constructed. No builder in this tree emits one empty argument, so the "produced builder bug" is withdrawn.

### RR-core-09

- Verdict: Revise
- Evidence: `VariablesToAdd` (`trace-context-propagation.cs:54-62`) skips `TRACEPARENT` when the caller set it, and still adds `TRACESTATE` from the activity when the caller did not set that key. Setting `TRACEPARENT` (including a null opt-out) therefore keeps the activity's state. When the activity's state is null, the method adds nothing for `TRACESTATE` and does not remove an inherited value.
- Disproof: Design lines 9-14 say an empty activity state leaves the child environment alone, and the test `EmptyTraceState_Should_LeaveTraceStateUntouched` locks that in. The proposed fix that removes an inherited `TRACESTATE` would break that contract.
- Correction: Scenarios 1 and 2 are a real mix: if the caller set `TRACEPARENT`, do not add `TRACESTATE`. Scenario 3 is the tested contract, not a defect.

### RR-nativefs-02

- Verdict: Revise
- Evidence: `CopyDirectory` creates the destination before it enumerates (`direct.copy-item.cs:118-139`). `MoveDirectory` turns an `IOException` while the source still exists into copy-then-delete (`direct.move-item.cs:95-102`). `NormalizePath` is `Path.GetFullPath` (`file-system-walk.cs:16-19`).
- Disproof: `MoveItem("a", "a/")` normalizes to the same path and returns at `direct.move-item.cs:29-34`. It does not nest.
- Correction: `MoveItem("a", "a/b")` and `CopyItem("a", "a/b", recursive: true)` copy without a bound. `MoveItem("a", "a/")` is a no-op. Refusing a destination that is the source or lies under it is still the smallest fix. Trigger stays constructed.

### RR-nativetext-09

- Verdict: Revise
- Evidence: `AppendHunk` adds one "\ No newline at end of file" when either side lacks a newline (`text-diff.cs:120-123`). A change with no final newline on both sides is then not a valid unified diff. `BuildEdits` (`:177-180`) emits every old line and then every new line when the product of the lengths exceeds 250,000.
- Disproof: Design at `text-diff.cs:6-7` says that coarse hunk "is still a valid unified diff." The full-file preview is the written contract.
- Correction: The defect is the single newline marker. Mark each side that lacks a newline. Do not treat the coarse hunk as a bug.

### RR-nativetext-12

- Verdict: Revise
- Evidence: `CopyLastLinesForward` (`tail-slice.cs:290-321`) sends bytes through `MemoryStream.WriteByte` and allocates every line. The non-seekable `-c` path (`:176-196`) copies into a ring one byte at a time after a block read and does not use `MemoryStream`.
- Disproof: The byte-count timing is not the `WriteByte` loop, so one cause does not cover both paths.
- Correction: The line path is per-byte allocation. The byte path is a per-byte ring. A block scan is still the shared fix.

### RR-docs-04

- Verdict: Revise
- Evidence: The installation guide, the shell command reference, the migration guide, and the three architecture documents still describe `exe/`, `TimeWarp.Cli`, or `.Cached()`. Those are not in the tree. ADR 0001 is still marked accepted and the static entry point it describes still exists. Every mascot file is named in `kanban/done/133-create-amuru-mascot/task.md`.
- Disproof: Compared the named documents with `source/`. There is no `exe/` directory. Not every file in the deletion list is a document of removed code.
- Correction: Delete the stale guides, the three architecture documents, `analysis/`, `.agent/`, and the ADR index entries that point at removed names. Do not delete an ADR whose decision still matches the code. Keep the owner question on the mascot files. The "about 12,000 lines" total was not re-summed.

### RR-docs-11

- Verdict: Revise
- Evidence: `git-commands.md:449-450`, the two how-to cross-links, `installation.md:591` and `:593`, and the relative links under `analysis/` do not resolve. A full pass of `](` links found 33 broken links under `documentation/` and 13 under `analysis/`.
- Disproof: Enumerated inline links and checked the targets. The original 48 was not reproduced.
- Correction: The cited examples hold. The recount is 46 broken inline links. Deleting the documents in RR-docs-04 still removes most of them. The two how-to links and `git-commands.md:449-450` are the ones outside that deletion.

### RR-gitrepo-09

- Verdict: Revise
- Evidence: A failed `git tag -l` returns true from `ExactVersionTagExistsAsync` (`repo-check-version-service.cs:267-269`), so `IsNewVersion` is false, while a failed latest-tag lookup leaves `LatestReleaseTag` null. No tags is `IsNewVersion = true`. Ganda's command tests the null tag first (`repo-check-version-command.cs:111-115`) and prints "safe to release".
- Disproof: Read both result paths. The result can show the failure. The caller does not look.
- Correction: The null worktree path and the empty version strings are as stated. The tag case is not "the result cannot say the check failed." It can, if `IsNewVersion` is read before the null tag. A closed result is still the better shape, because the current pair invites the wrong check.

### RR-gitrepo-10

- Verdict: Revise
- Evidence: Ganda master refuses `Git.WorktreeAddNewBranchAsync` in a comment and creates the branch through `Shell.Builder`. The same file on `feature-groom-2026-12-17` calls `Git.WorktreeAddNewBranchAsync` at `worktree-service.cs:90` and `:94`.
- Disproof: Read that branch. The master-only search missed a caller that is in the org today.
- Correction: Do not delete `WorktreeAddNewBranchAsync` until that branch is accounted for. The other named methods (`BranchExistsAsync`, `SetUpstreamAsync`, `IsWorktree`, `UpdateWorktreeAsync`, `UpdateDefaultWorktreeAsync`, `GetDefaultWorktreePathAsync`, `ParseWorktreeList`) were not found as calls on the masters that were searched.

### RR-ghfzf-10

- Verdict: Revise
- Evidence: `typed-builder-table.cs:25-26` says Gh covers only the verbs the org calls. There is no gap list for options. `Gh.Pr().Checks` and `Release().List` still have table rows. `GetStatusAsync`, `ListRunsAsync`, and `ViewPullRequestAsync` still mutate the builder the caller holds.
- Disproof: Sampled ganda and state masters. The same method names there are local methods, not `Gh` calls. The Design sentence is about verbs, not about every flag.
- Correction: Delete unused entry points and typed results. That matches the Design. Deleting unused options on a verb the org calls is still an open choice, which is RR-x-01. `WithArgument` on the builder stays.

### RR-x-02

- Verdict: Revise
- Evidence: `CLAUDE.md:1` is `@Agents.md`. `.editorconfig:306`, `:315`, `:322`, and `:327` name `Scripts`, `Tests`, `Samples`, and `Source`, which are not the tracked folders. The broken-link recount under RR-docs-11 is 46, not 48.
- Disproof: Read those sections. Did not re-run `ganda repo audit --list-checks`. Synthesis already recorded that `kebab-path-names` checks names, not references.
- Correction: The two produced triggers hold, and one proposed check for `@file` imports, editorconfig sections that match no file, and relative Markdown links is still the right recurrence. The link count in the evidence is 46.

Status: complete
