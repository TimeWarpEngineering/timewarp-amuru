# Disposition

- Writer of every row: claude-opus-5-6 / 9245a2ef-f0f4-4d05-a995-ed9fca00f301, written `opus-9245a2ef` in the tables
- Independence of the writer: a fresh session that raised and challenged nothing here. It runs the same model that raised
  118 of the findings. The challenges came from two other models (grok-4.7 and gpt-6.3-astra).
- Snapshot: `5fd887f`, read in the source checkout. The later commit there changed only this host's `task.md`.
- Scope: the 120 rows that were `open`. The eight merged rows follow their survivor and have no row here.
- Challenge column: R1 is [round 1](challenge/round-1/grok-4.7-784117.md), and R2 is
  [round 2](challenge/round-2/gpt-6.3-astra-01a2a321.md). Each has a heading per finding ID.
- `C/` is `source/timewarp-amuru/`, and `T/` is `source/timewarp-amuru-tools/`.
- "Org `master` checkouts" are the 33 on this machine. A caller anywhere else would not have been seen.

## Result

| Verdict | Count |
|---------|------:|
| Accept | 104 |
| Revise | 3 |
| Escalate, reason `fact`, settled in this file as Revise | 7 |
| Escalate, reason `human`, open | 6 |
| Reject | 0 |
| **Total** | **120** |

Nothing was rejected, because no challenge refuted a finding. Round 1 upheld or corrected every one it covered.

**How to read a verdict**

- **Accept** means the claim holds as `synthesis.md` states it, or as the boundary file states it where synthesis has no
  correction. A limit in the rationale is part of the verdict.
- **Revise** means the corrected claim in this file replaces the earlier text.
- **Constructed** means that no org repository is known to reach the defect today. By the org rule "we are the primary
  consumer", such a finding is recorded as real but does not justify a task by itself. Fix it when a task already
  changes that code.
- **"Waits for question N"** means the finding is true, but its fix depends on an answer under
  [Questions for the owner](#questions-for-the-owner).

## Verdicts

### Core

| ID | Verdict | Writer | Rationale and source | Challenge |
|----|---------|--------|----------------------|-----------|
| RR-core-01 | Accept | opus-9245a2ef | Constructed. `C/core/command-result.cs:509-514`: `CompleteMock` returns the mock exit code and never reads the validation setting. No mock path checks it later. | R1 Uphold |
| RR-core-02 | Accept | opus-9245a2ef | Produced. `C/core/command-result.cs:689` starts the process before the token is linked, and `C/json-rpc/json-rpc-client.cs:157-161` starts without the caller token. Use the survivor text in `synthesis.md`: one check on all three launch paths, before mock matching. | R1 Uphold |
| RR-core-03 | Accept | opus-9245a2ef | Constructed. `C/core/shell-builder.cs:213` passes the raw executable. The override and the `.cs` rewrite exist only in `C/core/command-extensions.cs:72-83`. | R1 Uphold |
| RR-core-04 | Accept | opus-9245a2ef | Produced. `C/core/command-result.cs:764-766` returns `""` and records nothing. Accepted for the missing record only: `Remember(…NeverRanExitCode)`. Task 111-001 chose the empty return value on purpose, so removing the catch is not accepted here. | R1 Uphold |
| RR-core-05 | Accept | opus-9245a2ef | Constructed. `C/core/command-result.cs:409-414` reads the merged validation, but CliWrap uses the last stage's own. Folds into RR-core-11 if question 4 is answered yes. | R1 Uphold |
| RR-core-06 | Accept | opus-9245a2ef | Constructed. `C/core/command-result.cs:715` reads a live flag after the child has already exited. The CliWrap path guards the same race. Folds into RR-core-11 if question 4 is answered yes. | R1 Uphold |
| RR-core-07 | Escalate | opus-9245a2ef | Reason `fact`: the rounds disagree on whether anything passes one empty argument. [Settled below](#rr-core-07-fact-route-outcome). **Final verdict: Revise.** | R1 Revise, R2 Revise |
| RR-core-08 | Accept | opus-9245a2ef | Constructed. `C/script-context.cs:173-180`: the directory restore and `onExit` share one `try`, so a failed restore skips `onExit`. | R1 Uphold |
| RR-core-09 | Revise | opus-9245a2ef | Constructed. Corrected claim: when the caller sets `TRACEPARENT` (null included), `C/core/trace-context-propagation.cs:54-62` can still add the activity's `TRACESTATE`. Fix: return no additions in that case. Leaving an inherited `TRACESTATE` alone when the activity has none is the Design (`:9-14`) and a test, not a defect. The boundary fix that removes it is dropped. | R1 Revise, R2 Uphold |
| RR-core-10 | Accept | opus-9245a2ef | Constructed. `C/cli-configuration.cs:26` and `:50` check the file and then store the relative text. Store `Path.GetFullPath(path)`. | R1 Uphold |
| RR-core-11 | Escalate | opus-9245a2ef | Reason `human` (question 4). The defect class is upheld: `C/core/command-result.cs:372-406` and `:700-720` decide one protocol twice, and the machine's tests never run the runners. Task 138 left the runners alone "in this task". Whether Ramani drives every production command is the owner's choice. | R1 Uphold |
| RR-core-12 | Accept | opus-9245a2ef | 337 forwarders, recounted in round 1. 120 are in files RR-dotnet-09 deletes, so do that first and do not add the two savings. Covers the merged RR-dotnet-11 (timeout and standard input). | R1 Uphold |
| RR-core-13 | Accept | opus-9245a2ef | `C/core/command-result.cs:898-916` keeps two string builders, so interleaving, line times, and trailing blank lines are lost. `CaptureAsync` keeps them. | R1 Uphold |
| RR-core-14 | Accept | opus-9245a2ef | `C/core/command-result.cs:243-281`: a grace period without a timeout can be written and does nothing. Folds into RR-core-11 if question 4 is answered yes. | R1 Uphold |
| RR-core-15 | Accept | opus-9245a2ef | The directory error in `C/cli-configuration.cs:31-46` cannot be reached after the check at `:26`. The named public members have no org caller (searched again here in the org `master` checkouts). | R1 Uphold |

### JSON-RPC

| ID | Verdict | Writer | Rationale and source | Challenge |
|----|---------|--------|----------------------|-----------|
| RR-jsonrpc-02 | Accept | opus-9245a2ef | Constructed. `C/json-rpc/json-rpc-child-process.cs:131-134` waits for the input stream to close before it signals the child. The blocking close was read in the runtime and never run, so the task writes the failing test first. | R1 Uphold |
| RR-jsonrpc-03 | Accept | opus-9245a2ef | Constructed. `C/json-rpc/json-rpc-session-activities.cs:43-69`: one task writes and reads, so a blocked write stops the read. Never run. The task writes the failing test first. | R1 Uphold |
| RR-jsonrpc-04 | Accept | opus-9245a2ef | Constructed. `C/json-rpc/json-rpc-child-process.cs:152` waits for stderr without a limit, and the normal stop signals one process, not the tree. Never run. The task writes the failing test first. | R1 Uphold |
| RR-jsonrpc-05 | Accept | opus-9245a2ef | Constructed. `C/json-rpc/json-rpc-client.cs:300` uses the caller's options, and the raw write copies the newlines of indented JSON into a one-line frame. | R1 Uphold |
| RR-jsonrpc-06 | Accept | opus-9245a2ef | Constructed. `C/json-rpc/json-rpc-messages.cs:52-55` keeps an empty message, and `json-rpc-error.cs:16` throws on it. The text comes from another process, so it is data. Delete the guard. | R1 Uphold |
| RR-jsonrpc-07 | Accept | opus-9245a2ef | Constructed. The filter at `C/json-rpc/json-rpc-child-process.cs:195` lets an observer's `OperationCanceledException` end the stderr loop. | R1 Uphold |
| RR-jsonrpc-08 | Accept | opus-9245a2ef | `C/json-rpc/json-rpc-frames.cs:106-109` ignores a request that has an id, so the server gets no answer. Tasks 083 and 139 ruled out dispatching server methods. A fixed "method not found" reply is not dispatch. | R1 Uphold |
| RR-jsonrpc-09 | Accept | opus-9245a2ef | `C/json-rpc/json-rpc-session-activities.cs:59` and the fault path keep only a message. Carry the exception and a shortened copy of the bad line. | R1 Uphold |
| RR-jsonrpc-10 | Accept | opus-9245a2ef | `Release` exists only to drop an entry the client does not own (`C/json-rpc/json-rpc-client.cs:81-93`). Letting the client own it removes a signal. | R1 Uphold |
| RR-jsonrpc-11 | Accept | opus-9245a2ef | The named members are used only by declarations and tests, and all are internal. | R1 Uphold |
| RR-jsonrpc-12 | Accept | opus-9245a2ef | `C/json-rpc/json-rpc-frames.cs:105` and `json-rpc-messages.cs:39` parse the same line and disagree on `{"id":"1","error":null}`. | R1 Uphold |

### Git, NuGet, and repo services

| ID | Verdict | Writer | Rationale and source | Challenge |
|----|---------|--------|----------------------|-----------|
| RR-gitrepo-01 | Accept | opus-9245a2ef | Produced. `T/repo/repo-clean-service.cs:135-171` collects every folder named `bin` or `obj`, and the tracked-file guard passes ignored folders. The ramani workflow runs `npm ci` and then this clean. The deleted npm folders come from the lock files. They were not listed on disk. | R1 Uphold |
| RR-gitrepo-02 | Accept | opus-9245a2ef | Produced. The test at `tests/timewarp-amuru/single-file-tests/repo-services/repo-clean-service.cs:55-69` cleans the checkout it runs in. A sibling test already uses a temporary repository. | R1 Uphold |
| RR-gitrepo-03 | Accept | opus-9245a2ef | Produced. `T/git-commands/git.get-commits-ahead.cs:56-64` counts against the local branch name after `origin/` is stripped. Count against `origin/<name>`. | R1 Uphold |
| RR-gitrepo-04 | Accept | opus-9245a2ef | Produced, nothing fails today. A transitive leak needs no stated rule: `T/repo/repo-clean-service.cs:30` exposes `ITerminal`, and the Tools csproj does not declare `TimeWarp.Terminal`. | R1 Uphold |
| RR-gitrepo-05 | Accept | opus-9245a2ef | Constructed. `T/git-commands/git.worktree-remove.cs:39-41` and `:60` read one relative path against two folders. Ganda passes a full path. | R1 Uphold |
| RR-gitrepo-06 | Accept | opus-9245a2ef | Constructed. `T/nu-get/nuget-package-service.cs:369-395` returns without an error on a missing page, and the partial list is cached. | R1 Uphold |
| RR-gitrepo-07 | Accept | opus-9245a2ef | Constructed. `T/repo/repo-check-version-service.cs:143` compares version text. Needs no fix of its own if RR-gitrepo-11 removes the class. | R1 Uphold |
| RR-gitrepo-08 | Accept | opus-9245a2ef | `T/nu-get/nuget-package-service.cs:40-54`: a static cache and a second public constructor. Ganda and two dev CLIs already work around them. | R1 Uphold |
| RR-gitrepo-09 | Escalate | opus-9245a2ef | Reason `fact`: the rounds disagree on whether the tag result can show a failure. [Settled below](#rr-gitrepo-09-fact-route-outcome). **Final verdict: Revise.** | R1 Revise, R2 Revise |
| RR-gitrepo-10 | Escalate | opus-9245a2ef | Reason `fact`: the rounds disagree on whether `WorktreeAddNewBranchAsync` has a live caller. [Settled below](#rr-gitrepo-10-fact-route-outcome). **Final verdict: Revise**, for the seven other methods. The eighth waits for question 5. | R1 Revise, R2 Revise |
| RR-gitrepo-11 | Accept | opus-9245a2ef | Ganda is the only org consumer: `repo check-version` uses `RepoCheckVersionService`, and ganda's service setup registers it. Ganda has to move first, so this is a two-repository change. If the service stays, delete only the csproj scan (`T/repo/repo-check-version-service.cs:180-210`). | R1 Uphold |
| RR-gitrepo-12 | Accept | opus-9245a2ef | `T/repo/repo-clean-service.cs:90` and `:124-127` name this repository's own packages, and its dev CLI is the only production caller. The registration count in the boundary file was not checked again and is not part of this verdict. | R1 Uphold |
| RR-gitrepo-13 | Accept | opus-9245a2ef | `T/git-commands/` starts git in several files outside `GitBuilder` and parses worktrees twice. Do it after RR-gitrepo-10, which deletes some of those files. | R1 Uphold |
| RR-gitrepo-14 | Accept | opus-9245a2ef | `T/repo/repo-clean-service.cs:173-201` repeats the guarded delete of `:263-308` without its link check. The process count in the boundary file was not measured. | R1 Uphold |
| RR-gitrepo-15 | Accept | opus-9245a2ef | `T/nu-get/nuget-package-service.cs:154-217`: three functions without state sit on the interface, and `GetUpdateType` returns text. The test doubles order `beta.10` before `beta.9`. | R1 Uphold |

### Build, analyzer, and dev CLI

| ID | Verdict | Writer | Rationale and source | Challenge |
|----|---------|--------|----------------------|-----------|
| RR-build-01 | Accept | opus-9245a2ef | Produced. Checked again here: every 3.0.0 beta of both packages in this machine's NuGet cache, beta.18 included, carries the Debug `DebuggableAttribute`, and so does the packed analyzer. The cause is `Directory.Build.props:14` with the Debug test build that follows the Release build. | R1 Uphold |
| RR-build-02 | Accept | opus-9245a2ef | Produced. `tools/dev-cli/endpoints/build-command.cs:55` and `test-command.cs:53` call `Environment.Exit(1)`, so the workflow's failure handling never runs. | R1 Uphold |
| RR-build-03 | Accept | opus-9245a2ef | Produced, nothing fails today. Four sections in `.editorconfig:306-327` name folders that do not exist with that case, and the RS0026 line covers one file (`source/.editorconfig:6-15`). Delete the four sections. Correcting the case would relax rules the code already meets. | R1 Uphold |
| RR-build-04 | Accept | opus-9245a2ef | `tools/dev-cli/endpoints/build-command.cs:38-48` and two others print only after the child ends, so a hang or a cancel shows nothing. | R1 Uphold |
| RR-build-05 | Accept | opus-9245a2ef | `tools/dev-cli/Directory.Build.targets:11-45` lowers AMURU0001 for four files that no longer have such a call. | R1 Uphold |
| RR-build-06 | Accept | opus-9245a2ef | Nine repositories hold the same method names. The bodies were not compared, so the first step is that comparison. Most of the work is in `timewarp-nuru`. RR-build-01 does not wait for it. | R1 Uphold |
| RR-build-07 | Accept | opus-9245a2ef | `source/timewarp-amuru-analyzers/shell-builder-analyzer.cs:190-192` never names `DotNet.Builder()`. This comes before RR-dotnet-09. | R1 Uphold |
| RR-build-08 | Accept | opus-9245a2ef | Round 1 read each file it cites and found the leftover unused or in conflict with another setting. | R1 Uphold |

### Native file system

| ID | Verdict | Writer | Rationale and source | Challenge |
|----|---------|--------|----------------------|-----------|
| RR-nativefs-01 | Accept | opus-9245a2ef | Constructed. `C/native/file-system/direct/direct.copy-item.cs:88-108` copies a file inside a matched folder a second time, to the top of the destination. Waits for question 1. | R1 Uphold |
| RR-nativefs-02 | Escalate | opus-9245a2ef | Reason `fact`: the rounds disagree on what `MoveItem("a", "a/")` does. [Settled below](#rr-nativefs-02-fact-route-outcome). **Final verdict: Revise.** Waits for question 1. | R1 Revise, R2 Revise |
| RR-nativefs-03 | Accept | opus-9245a2ef | Constructed. The fallback at `C/native/file-system/direct/direct.move-item.cs:95-102` deletes links that `CopyDirectory` skipped. Waits for question 1. | R1 Uphold |
| RR-nativefs-04 | Accept | opus-9245a2ef | Constructed. `C/native/file-system/direct/direct.remove-item.cs:22-26` clears the read-only flag on an inode that another name may share. Waits for question 1. | R1 Uphold |
| RR-nativefs-05 | Accept | opus-9245a2ef | Constructed. `C/native/file-system/glob-matcher.cs:49-52` recurses only for `**`, so `src/*/readme.md` finds nothing and succeeds. Waits for question 1. | R1 Uphold |
| RR-nativefs-06 | Accept | opus-9245a2ef | Constructed. `C/native/file-system/commands/commands.shared.cs:51-64` drops the exception's own path and names the source. Waits for question 1. | R1 Uphold |
| RR-nativefs-07 | Accept | opus-9245a2ef | Constructed. `C/native/file-system/glob-matcher.cs:39-44` leaves `C:`, which is the current folder of that drive. Waits for question 1. | R1 Uphold |
| RR-nativefs-08 | Accept | opus-9245a2ef | Constructed. `C/native/file-system/direct/direct.move-item.cs:29-34` ignores case on Windows and returns before the rename. Waits for question 1. | R1 Uphold |
| RR-nativefs-09 | Accept | opus-9245a2ef | Constructed. `C/native/file-system/direct/direct.new-item.cs:56-62` checks and then writes in two calls. Waits for question 1. | R1 Uphold |
| RR-nativefs-10 | Escalate | opus-9245a2ef | Reason `human` (question 1). That the code has no caller was checked again here: the only org calls to the `Native` search and replace methods are the one-path `Direct.SelectString` and `Direct.ReplaceInFiles` in ganda, which stay. Task 127 decided to "keep Native scoped to file-system (112) and text (021)", and this finding would reverse part of that. | R1 Uphold |
| RR-nativefs-11 | Accept | opus-9245a2ef | Copy alone has six public names. Waits for question 1. | R1 Uphold |
| RR-nativefs-12 | Accept | opus-9245a2ef | The only `await` in the two `Direct` listings is `Task.Yield()`. Waits for question 1. | R1 Uphold |
| RR-nativefs-13 | Accept | opus-9245a2ef | `GetContent`, `RemoveItem`, and `SetLocation` carry their own error handling beside the shared `Invoke`. Waits for question 1. | R1 Uphold |
| RR-nativefs-14 | Accept | opus-9245a2ef | `C/native/file-system/file-system-walk.cs` stops at the first unreadable folder, and the walk in `C/native/text/text-files.cs:202-218` continues. Waits for question 1. Still needed if folder search stays. | R1 Uphold |
| RR-nativefs-15 | Accept | opus-9245a2ef | `C/native/file-system/direct/direct.get-item-property.cs:22-56` can never return `Exists` false or both flags true. Waits for question 1. | R1 Uphold |

### Native text

| ID | Verdict | Writer | Rationale and source | Challenge |
|----|---------|--------|----------------------|-----------|
| RR-nativetext-01 | Accept | opus-9245a2ef | Constructed. `C/native/text/tail-engine.cs:258` reads `Length` on a pipe and does not catch the failure, and a file that reports length 0 is never read (`tail-slice.cs:246-250`). | R1 Uphold |
| RR-nativetext-02 | Accept | opus-9245a2ef | Constructed. `C/native/text/text-files.cs:222-249` yields file links, and the write goes to the link's target. Waits for question 1. Still needed if folder search stays. | R1 Uphold |
| RR-nativetext-03 | Accept | opus-9245a2ef | Constructed. `C/native/text/text-replace.cs:82-94` inserts the replacement unchanged, and the CRLF step then turns `\r\n` into `\r\r\n`. This is in the one-path code ganda uses, which stays. | R1 Uphold |
| RR-nativetext-04 | Accept | opus-9245a2ef | Constructed. The catch at `C/native/text/tail-engine.cs:298-319` also covers the write, so a closed reader is ignored. Ganda's output stream needs a matching change. | R1 Uphold |
| RR-nativetext-05 | Accept | opus-9245a2ef | Constructed. `C/native/text/tail-engine.cs:408-416` searches the message for "directory", and the message contains the path. | R1 Uphold |
| RR-nativetext-06 | Accept | opus-9245a2ef | Constructed. `C/native/text/text-search.cs:47` and `:114` end a line at a lone `\r`. | R1 Uphold |
| RR-nativetext-07 | Accept | opus-9245a2ef | Constructed. `C/native/text/tail-engine.cs:198-211` writes the note when only the save was capped. | R1 Uphold |
| RR-nativetext-08 | Accept | opus-9245a2ef | Constructed. `C/native/text/tail-store.cs:43-50` and `:137-142` treat a folder the caller supplied as Tail's own. | R1 Uphold |
| RR-nativetext-09 | Escalate | opus-9245a2ef | Reason `fact`: the rounds disagree on when one marker is a valid diff. [Settled below](#rr-nativetext-09-fact-route-outcome). **Final verdict: Revise.** Waits for question 1. | R1 Revise, R2 Revise |
| RR-nativetext-10 | Accept | opus-9245a2ef | Constructed. `C/native/text/text-replace.cs:165-166` and `:187-188` write the temporary file first and set its mode after. | R1 Uphold |
| RR-nativetext-12 | Escalate | opus-9245a2ef | Reason `fact`: the rounds disagree on whether the line path allocates per byte. [Settled below](#rr-nativetext-12-fact-route-outcome). **Final verdict: Revise.** | R1 Revise, R2 Revise |
| RR-nativetext-13 | Accept | opus-9245a2ef | `C/native/text/tail-options.cs:35-37`: help and version are flags on options that would otherwise run, and a failed parse still carries such options. | R1 Uphold |
| RR-nativetext-14 | Accept | opus-9245a2ef | `C/native/text/text-patterns.cs:106` escapes only the pattern, so `$` in a literal replacement is still a substitution (`text-replace.cs:94`). | R1 Uphold |
| RR-nativetext-15 | Accept | opus-9245a2ef | Five test files declare the same private pipe stream. | R1 Uphold |

### DotNet builders

| ID | Verdict | Writer | Rationale and source | Challenge |
|----|---------|--------|----------------------|-----------|
| RR-dotnet-01 | Accept | opus-9245a2ef | Constructed. `T/dot-net-commands/dot-net.list-packages.cs:166-171` puts the project after `package`. The SDK rejects that (run in round 1). Needs no fix if RR-dotnet-09 deletes the builder. | R1 Uphold |
| RR-dotnet-02 | Accept | opus-9245a2ef | Constructed. `T/dot-net-commands/dot-net.list-packages.cs:277-280` never reads `Success`. Needs no fix if RR-dotnet-09 deletes the builder. | R1 Uphold |
| RR-dotnet-03 | Accept | opus-9245a2ef | Produced. `T/dot-net-commands/tool/dot-net.tool.run.cs:48-51` emits no `--`, and round 1 saw the SDK take `--help` for itself. The Design at `:6-7` says the separator is not needed, so that note changes too. Ganda then drops its own `--`. | R1 Uphold |
| RR-dotnet-04 | Accept | opus-9245a2ef | Constructed. `T/dot-net-commands/dot-net.run.cs:233-262` emits three options that `dotnet run` does not list, and the program receives them (run in round 1). | R1 Uphold |
| RR-dotnet-05 | Accept | opus-9245a2ef | Constructed. `T/dot-net-commands/dot-net.workload.cs:830-833` adds a flag that repair rejects (run in round 1). Needs no fix if RR-dotnet-09 deletes the builder. | R1 Uphold |
| RR-dotnet-06 | Accept | opus-9245a2ef | Constructed. `T/dot-net-commands/dot-net.build.cs:255` writes `;` unescaped and MSBuild fails with MSB1006 (run in round 1). The other builders use the same format text and were not run. | R1 Uphold |
| RR-dotnet-07 | Accept | opus-9245a2ef | Produced. `T/dot-net-commands/dot-net.build-telemetry.cs:48-60` replaces three tags on one activity. `timewarp-state` runs four commands in one span. | R1 Uphold |
| RR-dotnet-08 | Accept | opus-9245a2ef | `T/dot-net-commands/dot-net.nu-get.cs:232-236` and `:367-370` put the key on the command line. The SDK help names `NUGET_API_KEY`. No push was run, so the task checks one before it relies on this. | R1 Uphold |
| RR-dotnet-09 | Accept | opus-9245a2ef | Accepted for the seven listed files only. The search was repeated here in the org `master` checkouts and found no caller. The review found no recorded decision that asks for them. `NuGet().Verify` and the other partly unused builders are outside this verdict (question 2). RR-build-07 comes first. | R1 Uphold |
| RR-dotnet-10 | Accept | opus-9245a2ef | Each option is a field, a method, and an `if`, and the property loop is copied between builders. Do it after RR-dotnet-09 and RR-core-12. | R1 Uphold |
| RR-dotnet-12 | Accept | opus-9245a2ef | `tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.cli-smoke.cs` does not run the broken combinations of RR-dotnet-01, 03, 04, and 05. Do it after the deletions. | R1 Uphold |
| RR-dotnet-13 | Accept | opus-9245a2ef | The SDK rejects `--global` with `--tool-path`, and gh rejects the pairs from the merged RR-ghfzf-08 (both run in round 1). Do it after the deletions, because some options go away. | R1 Uphold |
| RR-dotnet-14 | Accept | opus-9245a2ef | `T/dot-net-commands/dot-net.run.cs:131-134` replaces earlier arguments, and four other builders append. Append everywhere. | R1 Uphold |
| RR-dotnet-15 | Accept | opus-9245a2ef | The documents are wrong, not the code: `T/dot-net-commands/dot-net.md:25` and `tools/dev-cli/telemetry.md:13`. | R1 Uphold |

### Gh and fzf builders

| ID | Verdict | Writer | Rationale and source | Challenge |
|----|---------|--------|----------------------|-----------|
| RR-ghfzf-01 | Accept | opus-9245a2ef | Constructed. `T/gh-commands/gh.command-builder.cs:124-130` drops blank values, so a blank `--match-head-commit` removes a safety check without an error. | R1 Uphold |
| RR-ghfzf-02 | Accept | opus-9245a2ef | Constructed. `T/fzf-command/fzf.cs:126-134` always joins with newlines (run in round 1). Needs no fix if RR-ghfzf-11 deletes the method. | R1 Uphold |
| RR-ghfzf-03 | Accept | opus-9245a2ef | Constructed. `T/fzf-command/fzf.cs:86-88` ignores the flag that `FromStdin` sets. Needs no fix if RR-ghfzf-11 deletes the method. | R1 Uphold |
| RR-ghfzf-04 | Accept | opus-9245a2ef | Constructed. `T/fzf-command/fzf.cs:153-160` follows folder links. Needs no fix if RR-ghfzf-11 deletes the method. | R1 Uphold |
| RR-ghfzf-05 | Accept | opus-9245a2ef | Constructed. `T/gh-commands/gh.auth.status.cs:43-46` and `:87` turn every failure into "signed out". Waits for question 2. Needs no fix if RR-ghfzf-10 deletes the method. | R1 Uphold |
| RR-ghfzf-06 | Accept | opus-9245a2ef | Constructed. `T/gh-commands/gh.command-builder.cs:231-235` changes the caller's builder and leaves `--comments`. Waits for question 2. Needs no fix if RR-ghfzf-10 deletes the typed methods. | R1 Uphold |
| RR-ghfzf-07 | Accept | opus-9245a2ef | Constructed. `T/gh-commands/gh.telemetry.cs:36-39` tags the repository text as given. The Design there says tokens never reach a tag. | R1 Uphold |
| RR-ghfzf-09 | Accept | opus-9245a2ef | `T/fzf-command/fzf.cs:119-121` returns `""` both for no match and for a missing fzf, and does not look at the exit code. Ganda's install hint can therefore never show. The missing-fzf case also needs the RR-core-04 record. | R1 Uphold |
| RR-ghfzf-10 | Escalate | opus-9245a2ef | Reason `human` (question 2). No org caller of `Pr().Checks`, `Release().List`, or the three typed methods was found in either round or in a new search here. Task 152 asked for them by name. Corrected claim from round 1, upheld in round 2: the unused entry points and typed results are the candidates, `WithArgument` stays, and unused options on used verbs are a separate choice. | R1 Revise, R2 Uphold |
| RR-ghfzf-11 | Accept | opus-9245a2ef | Ganda's three call sites are the only org use of the builder (searched again here). Add `WithArgument` first, then delete what has no caller. The review found no recorded decision that asks for the unused methods. | R1 Uphold |
| RR-ghfzf-12 | Accept | opus-9245a2ef | `T/gh-commands/gh.command-builder.cs:28` has no public constructor, so a verb without a builder gets no span. Task 152 exists to give gh calls spans. Useful whatever the answer to question 2 is. | R1 Uphold |
| RR-ghfzf-13 | Accept | opus-9245a2ef | `T/gh-commands/gh.run.cs:25` takes text for an id that gh returns as a number. | R1 Uphold |
| RR-ghfzf-14 | Accept | opus-9245a2ef | `T/fzf-command/fzf.cs:16-17` states a limit that `:83` disproves. The Design note is wrong, and that code stays. | R1 Uphold |

### Documentation

| ID | Verdict | Writer | Rationale and source | Challenge |
|----|---------|--------|----------------------|-----------|
| RR-docs-01 | Accept | opus-9245a2ef | Produced. `CLAUDE.md:1` is `@Agents.md`, and only `AGENTS.md` exists. This Claude session received that line without the contents of `AGENTS.md`. | R1 Uphold |
| RR-docs-02 | Accept | opus-9245a2ef | `skills/tw-amuru/SKILL.md:43` and `:49` show calls that `source/timewarp-amuru-analyzers/typed-builder-table.cs` reports. Edit the skill, not the analyzer. Do it after the API deletions it depends on. | R1 Uphold |
| RR-docs-03 | Accept | opus-9245a2ef | `readme.md:55` and `documentation/user/installation.md:65` name versions that disagree with `source/Directory.Build.props:9`. Which version a plain install gives was not checked again. | R1 Uphold |
| RR-docs-04 | Revise | opus-9245a2ef | Corrected claim: delete the installation guide, the shell command reference, the migration guide, the three architecture documents, root `overview.md`, `analysis/`, and `.agent/`, with their incoming links and audit baseline entries. Without root `overview.md` (470 lines) that is 10,109 lines, counted again here. The earlier "about 12,000" is withdrawn. No decision record is deleted under this verdict: ADR 0001 still matches `C/core/shell.cs`. The records that contradict the code and the mascot images are question 3. | R1 Revise, R2 Uphold |
| RR-docs-05 | Accept | opus-9245a2ef | The guide calls `GetLinesAsync`, `ExecuteAsync`, and `Shell.Builder("dotnet", "build")`, and round 1 found none of them on the type. | R1 Uphold |
| RR-docs-09 | Accept | opus-9245a2ef | The folder's readme names two files that are not there and blames validation settings. Nothing calls it. Move the real cause into the Design of `C/core/command-result.cs`. | R1 Uphold |
| RR-docs-11 | Escalate | opus-9245a2ef | Reason `fact`: the rounds agree on 46 links and disagree on which two of the 48 do not count. [Settled below](#rr-docs-11-fact-route-outcome). **Final verdict: Revise.** | R1 Revise, R2 Revise |
| RR-docs-12 | Accept | opus-9245a2ef | Round 1 read the cited lines of `AGENTS.md` against the manifests and the shipped API file. The document changes, not the code. | R1 Uphold |
| RR-docs-13 | Accept | opus-9245a2ef | The guide omits the attestation guard and `--prerelease`. Open task 167 already rewrites the version step of this guide, so make the two one change or put them in order. The `docs` review, synthesis, and both challenges do not mention that task. | R1 Uphold |
| RR-docs-14 | Accept | opus-9245a2ef | `Git` has 23 public method names, and the "complete" reference covers ten. Do it after RR-gitrepo-10. | R1 Uphold |
| RR-docs-15 | Accept | opus-9245a2ef | `source/Directory.Build.props:14` packs the readme as the package page, and `readme.md:1` uses a relative image path. The nuget.org page was not opened again. | R1 Uphold |

### Cross-boundary

| ID | Verdict | Writer | Rationale and source | Challenge |
|----|---------|--------|----------------------|-----------|
| RR-x-01 | Escalate | opus-9245a2ef | Reason `human` (question 2). The gap itself is upheld: `source/timewarp-amuru-analyzers/typed-builder-table.cs:25` states a rule for gh verbs only, and the entry files state none. What the rule should be is the owner's choice. | R1 Uphold |
| RR-x-02 | Revise | opus-9245a2ef | Corrected claim: `CLAUDE.md:1` and the four sections at `.editorconfig:306-327` name paths that do not exist with that case, `.editorconfig:11` names a file that does not exist, and 46 rendered links are broken. One proposed audit check covers all three kinds. It must allow the custom `[ganda.audit]` section and template examples. The `.editorconfig` fix stays with RR-build-03. | R1 Revise, R2 Uphold |
| RR-x-03 | Escalate | opus-9245a2ef | Reason `human`: no independent challenge (question 6). [Position quoted below](#rr-x-03). Needs no fix if question 1 deletes the preview. | raised in R2 |
| RR-x-04 | Escalate | opus-9245a2ef | Reason `human`: no independent challenge (question 6). [Position quoted below](#rr-x-04). | raised in R2 |

## Fact routes

In seven findings, round 2 contradicted a fact that round 1 stated. Both positions are quoted. The reference settles a fact by
reading the code or running a read-only check, so each one was settled that way here. In all seven, round 2 was right on the
disputed fact.

### RR-core-07 fact route outcome

- **Round 1:** "No builder in this tree emits one empty argument, so the "produced builder bug" is withdrawn."
- **Round 2:** "The claim that no builder in this tree appends an empty argument is false."
- **Check:** `C/core/shell-builder.cs:46-51` adds arguments unchanged, and
  `tests/timewarp-amuru/single-file-tests/core/command-output.get-lines.cs:66` passes one empty argument. That test runs a
  real command and has no mock, so it does not reach the collision.
- **Final verdict: Revise.** `[]` and `[""]` share the key `exe\0` (`C/testing/mock-state.cs:129-132`), against the Design's
  promise that keys cannot collide. The trigger is constructed: neither round found a caller that sets up both. Fix: use the
  executable alone as the key when there are no arguments, and keep the present encoding otherwise. Add a strict-mock test
  in both directions.

### RR-nativefs-02 fact route outcome

- **Round 1:** "`MoveItem("a", "a/")` normalizes to the same path and returns at `direct.move-item.cs:29-34`. It does not nest."
- **Round 2:** "`GetFullPath("a/")` preserves the trailing directory separator on Unix. For an existing `a`, the comparison
  with `GetFullPath("a")` fails. Destination resolution then produces `a/a`."
- **Check:** a small program on this machine printed `…/a` and `…/a/` for the two calls. Moving `…/a` to `…/a/a` then threw
  `IOException` with the source still in place, which is the condition for the copy fallback at
  `direct.move-item.cs:99-102`. The unbounded copy itself was read in `direct.copy-item.cs:112-139` and not run.
- **Final verdict: Revise.** On Unix, `MoveItem("a", "a/")`, `MoveItem("a", "a/b")`, and a recursive `CopyItem` of `a` into itself
  or below itself all reach a copy without a bound. Fix: trim ending separators before the same-path check, which stays a
  no-op for a move. Then refuse a resolved folder destination that is the source or lies below it, before creating
  anything. Compare whole path parts. Cover the wildcard copy too. Constructed, and waits for question 1.

### RR-nativetext-09 fact route outcome

- **Round 1:** "A change with no final newline on both sides is then not a valid unified diff." Its fix was: "Mark each side
  that lacks a newline."
- **Round 2:** "A shared, unterminated final context line legitimately needs only one marker. The number of markers alone does
  not determine validity."
- **Check:** `C/native/text/text-diff.cs:103-123` collects two flags and writes one marker after the whole hunk. For `foo`
  changed to `bar`, both without a final newline, the deleted line has no marker. For a shared last line, one marker is
  right, so a marker for each side would be one too many.
- **Final verdict: Revise.** The defect is where the marker goes. Write it directly after each last line that has no newline,
  whether that line is deleted, added, or shared, and remove the two flags. The whole-file hunk for large texts is the
  stated Design (`:6-7`) and is not a defect. Constructed, and waits for question 1.

### RR-nativetext-12 fact route outcome

- **Round 1:** "The line path is per-byte allocation. The byte path is a per-byte ring."
- **Round 2:** "`WriteByte` does not allocate on every invocation. The stream grows when capacity is exhausted, and
  `SetLength(0)` retains its buffer."
- **Check:** `C/native/text/tail-slice.cs:290-321` reuses one `MemoryStream` and allocates one array per line with `ToArray()`.
  The byte window at `:169-196` is one array, filled one byte at a time.
- **Final verdict: Revise.** The cost is work per byte on both paths, plus one allocation per line on the line path. Copy spans
  into the byte window, keep recent blocks for the line window, and share one counting loop (`:346-419` holds two). The
  gain from that change is a hypothesis. Measure the two paths separately before and after.

### RR-docs-11 fact route outcome

- **Round 1:** "A full pass of `](` links found 33 broken links under `documentation/` and 13 under `analysis/`." It added: "The
  original 48 was not reproduced."
- **Round 2:** "A literal `](` scan found 48 missing targets, split 35/13." After parsing the Markdown it counted "46 rendered
  missing links, split 34/12".
- **Check:** a new literal scan gave 48, split 35/13. Two of those do not render as links. `adr-template.md:72` is inside an HTML
  comment, and `analysis/architecture/core-shell-api.md:203` is inside a code block that opens at line 182 and never closes.
- **Final verdict: Revise.** 46 rendered links are broken, 34 under `documentation/` and 12 under `analysis/`. The template example
  at `adr-template.md:3` is one of them and may stay. RR-docs-04 deletes the files that hold many of the rest. These need
  their own repair: one link in each of the two how-to guides, `documentation/developer/reference/git-commands.md:449-450`,
  and the links in the decision records that stay (the index, and records 0006 and 0008).

### RR-gitrepo-09 fact route outcome

- **Round 1:** "The result can show the failure. The caller does not look."
- **Round 2:** "Reading the boolean first prevents one false success but cannot identify failure reliably."
- **Check:** `T/repo/repo-check-version-service.cs:54-66` runs two separate git queries. A failed exact query gives
  `IsNewVersion = false`, the same as "already released" (`:267-270`). A failed latest-tag query with a working exact query
  gives `(true, null)`, the same as "no tags". So neither field can name a failure. Ganda tests the null tag first and prints
  "safe to release" (`timewarp-ganda` `8cc46e5e8`, `source/ganda-repo/endpoints/repo-check-version-command.cs:111-116`).
- **Final verdict: Revise.** Two steps in two repositories:
  1. In ganda, now: refuse whenever `IsNewVersion` is false, before reading the tag, and call the result inconclusive when
     the displayed tag does not prove a release.
  2. In Amuru: return `New`, `AlreadyReleased`, or `Failed`, with the display tag kept separate. `GetWorktreePathAsync` also
     needs to tell a failed `git worktree list` from "not checked out" (`T/git-commands/git.get-worktree-path.cs:32-35`).

  If RR-gitrepo-11 deletes the service, only the worktree part of step 2 remains.

### RR-gitrepo-10 fact route outcome

- **Round 1:** "Do not delete `WorktreeAddNewBranchAsync` until that branch is accounted for." The branch is ganda's
  `feature/groom-2026-12-17`, which calls the method.
- **Round 2:** "The grooming tip is already an ancestor of master with no unique commits." It concluded: "Restore
  `WorktreeAddNewBranchAsync` to the deletion candidates alongside the other seven methods."
- **Check:** `git rev-list --left-right --count master...feature/groom-2026-12-17` in ganda gives `1401 0`, and the branch is an
  ancestor of `master`. No other org `master` calls any of the eight methods. So neither the branch nor a `master` is a live
  caller.
- **New evidence that neither round cites:** task 166 is open in this repository's `to-do` column. It asks for a no-tracking
  option on `WorktreeAddNewBranchAsync`, "so timewarp-ganda can go back to the helper". Deleting the method and doing task
  166 exclude each other. The boundary file named both options and said "Pick one".
- **Final verdict: Revise.** Delete `BranchExistsAsync`, `SetUpstreamAsync`, `IsWorktree`, `UpdateWorktreeAsync`,
  `UpdateDefaultWorktreeAsync`, `GetDefaultWorktreePathAsync`, and `ParseWorktreeList`, together with their analyzer rows, tests,
  and public API lines. Round 2's remedy for the eighth method, `WorktreeAddNewBranchAsync`, is recorded as written, but it
  waits for question 5 because it would cancel an open task.

## Raised in round 2, not challenged

The two rounds are used up, so no challenger has judged these. This session read the cited lines and found nothing that
contradicts them. That is not a challenge and does not replace one.

### RR-x-03

- **Position, gpt-6.3-astra:** "Newline-only edits disappear from dry-run previews." It adds: "A constructed replacement from
  `"foo"` to `"foo\n"` produces identical line arrays and no hunk, although `text-replace.cs:97-101` reports a change."
- **Read here:** `Split` in `C/native/text/text-diff.cs:249-267` removes the last newline from both texts before they are compared.

### RR-x-04

- **Position, gpt-6.3-astra:** "Small requested line windows can exhaust memory on a pipe." It adds: "A constructed `tail -n 1`
  over a sufficiently large delimiter-free stream accumulates the entire line in a `MemoryStream` and then copies it."
- **Read here:** `C/native/text/tail-slice.cs:224` chooses the spill file by the requested number of lines only, never by bytes held.

## Questions for the owner

> Steven answered on 2026-12-25: see [decisions.md](decisions.md).

The code cannot answer these. The other candidate tasks can be written without them.

| # | Question | Findings that wait |
|---|----------|--------------------|
| 1 | Should `Native` keep its file commands, folder search, dry-run preview, and aliases, which no org repository calls? Task 127 decided to keep them. If they go, `Tail`, `PathResolver`, and the one-path `Direct.SelectString` and `Direct.ReplaceInFiles` stay. | RR-nativefs-10 (escalated); the fixes of RR-nativefs-01 to 09 and 11 to 15, RR-nativetext-02, RR-nativetext-09, and RR-x-03 |
| 2 | Is "a public member has a caller in the org" the rule for the Tools package? If so, does it also remove what tasks 151 and 152 asked for by name (`NuGet().Verify`, `Pr().Checks`, `Release().List`, and the typed gh results)? | RR-x-01 and RR-ghfzf-10 (escalated); the fixes of RR-ghfzf-05 and 06 |
| 3 | What happens to the decision records that contradict the code? The `docs` review names 0003, 0004, 0008, 0009, and 0010. Are the unused mascot images needed outside git? | Those files only. The rest of RR-docs-04 can go ahead |
| 4 | May the Ramani machine that decides how a command ends run in production? Task 138 kept it in the tests. A benchmark should come first. | RR-core-11 (escalated); how RR-core-05, 06, and 14 are fixed |
| 5 | Delete `WorktreeAddNewBranchAsync`, or do open task 166 and move ganda back to it? | That method in RR-gitrepo-10 |
| 6 | Who should challenge RR-x-03 and RR-x-04, or do you accept them without a challenge? Both are constructed. | RR-x-03 and RR-x-04 (escalated) |

This session's suggestions, which decide nothing:

- **1 and 2:** yes to the deletions. That code holds 13 of the challenged constructed Violations, and it has no org caller.
- **5:** do task 166, because it names a consumer that wants the method.
- **6:** leave both unchallenged until a task touches that code.

## For the recommendations unit

- Build tasks from the Accept and Revise rows and from the seven settled fact routes. Use this file's text for those seven.
- Where a row waits for a question, list the question under Depends on. Do not leave the task out for that reason.
- The order rules in `synthesis.md`, "Order matters", still hold.
- Two open tasks overlap: 166 (RR-gitrepo-10) and 167 (RR-docs-13). Point to them, and do not propose duplicates.
- Work in other repositories: ganda (step 1 of RR-gitrepo-09, the move in RR-gitrepo-11, and the audit check of RR-x-02) and
  nuru (RR-build-06).
- No debate or ballot is set up. The open routes are the six questions, all with reason `human`.

Status: complete
