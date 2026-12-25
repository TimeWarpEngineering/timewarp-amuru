# Recommendations

- Writer: claude-opus-5-6 / 8f23301f-0631-46f1-a63f-6d9086f49c64
- Snapshot: `5fd887f`
- Input: the 104 Accept rows, the 3 Revise rows, and the 7 settled fact routes of [disposition.md](disposition.md)
- This is a proposal. No task has been filed.

There are 35 candidate tasks. 30 are in this repository, 3 in `timewarp-ganda`, and 2 in `timewarp-nuru`. Of the 114 findings,
111 are in a task here, one belongs to open task 167, and two are recorded without a task.

## Where to start

If you pick only a few, pick these. None waits for a question or for another task.

1. **T1** ships Release builds. Every consumer gets Debug builds today.
2. **T2** makes Claude sessions load this repository's rules. The main fix is one line.
3. **T3** stops `clean` from deleting parts of installed npm packages in CI.
4. **T4** stops a command that was already cancelled from running anyway.
5. **T8** stops ganda from printing "safe to release" after a failed check.

## Candidate tasks (proposal only)

"Depends on" lists only what must come first. A **Q** number is a question in [disposition.md](disposition.md#questions-for-the-owner),
repeated [below](#questions-that-hold-a-task). Findings in **bold** are defects that something in the org reaches today.

### Ready now

| # | Task | Depends on | Finding |
|---|------|------------|---------|
| T1 | Publish Release builds of both packages and the analyzer | none | **RR-build-01** |
| T2 | Make `CLAUDE.md` import `AGENTS.md`, and correct `AGENTS.md` | none | **RR-docs-01**, RR-docs-12 |
| T3 | Make `RepoCleanService` delete only build output, and test it in a temporary repository | none | **RR-gitrepo-01**, **RR-gitrepo-02**, **RR-gitrepo-04**, RR-gitrepo-12, RR-gitrepo-14 |
| T4 | Check the cancellation token before every launch, and record a select that never started | none | **RR-core-02**, **RR-core-04**, RR-core-01 |
| T5 | Count commits ahead against `origin/<default branch>` | none | **RR-gitrepo-03** |
| T6 | Fix the arguments, telemetry, and API keys of the `DotNet` builders in use | none | **RR-dotnet-03**, **RR-dotnet-07**, RR-dotnet-04, RR-dotnet-08 |
| T7 | Let a failed `dev build` or `dev test` finish its reporting, and delete dead build settings | none | **RR-build-02**, **RR-build-03**, RR-build-04, RR-build-05, RR-build-08 |
| T8 | `timewarp-ganda`: make `repo check-version` refuse when the check failed | none | RR-gitrepo-09 (step 1) |
| T9 | Correct the install commands, the ScriptContext guide, and the readme links | none | RR-docs-03, RR-docs-05, RR-docs-15, RR-docs-02 (the rejected examples) |
| T10 | Delete the documents whose code is gone, and repair the links that remain | none for most of it; Q3 for five decision records and the mascot images | RR-docs-04, RR-docs-11 |
| T11 | Name `DotNet.Builder()` in the analyzer messages when no typed builder exists | none | RR-build-07 |

### Smaller API, then less repeated code

| # | Task | Depends on | Finding |
|---|------|------------|---------|
| T12 | Delete the seven `DotNet` builder files without a caller | T11 | RR-dotnet-09; closes RR-dotnet-01, RR-dotnet-02, RR-dotnet-05 |
| T13 | Reduce the fzf builder to what is used, add `WithArgument`, and return a selection result | T4 | RR-ghfzf-11, RR-ghfzf-09, RR-ghfzf-14 (fzf part); closes RR-ghfzf-02, RR-ghfzf-03, RR-ghfzf-04 |
| T14 | Add a general `Gh.Command` entry so that every gh call gets a span | T11 | RR-ghfzf-12, RR-ghfzf-07, RR-ghfzf-14 (gh part) |
| T15 | Delete the unused `Git` methods, use one git runner, and shorten the git reference | T5; Q5 for `WorktreeAddNewBranchAsync` only | RR-gitrepo-10, RR-gitrepo-13, RR-gitrepo-05, RR-gitrepo-09 (worktree path), RR-docs-14 |
| T16 | `timewarp-ganda`: move `repo check-version` to the check in `TimeWarp.Nuru.DevCli` | T8 | RR-gitrepo-11 (consumer side) |
| T17 | Delete `RepoCheckVersionService` | T16 | RR-gitrepo-11; closes RR-gitrepo-07 and the rest of RR-gitrepo-09 |
| T18 | Give `NuGetPackageService` one cache per instance, one public constructor, and static version functions | T17 | RR-gitrepo-08, RR-gitrepo-15, RR-gitrepo-06 |
| T19 | Write the execution methods, timeout, and standard input once for all builders | T12, T13 | RR-core-12 |
| T20 | Hold each `DotNet` builder's options as one argument list | T6, T19 | RR-dotnet-10, RR-dotnet-14, RR-dotnet-06, RR-dotnet-15 |
| T21 | Use types that exclude the option combinations `dotnet` and `gh` reject | T20; Q2 for the gh options it would remove | RR-dotnet-13, RR-ghfzf-13, RR-ghfzf-01 |
| T22 | Check the arguments of every `DotNet` builder against the pinned SDK | T21 | RR-dotnet-12 |

### Core, JSON-RPC, and text

| # | Task | Depends on | Finding |
|---|------|------------|---------|
| T23 | Collect output lines in one place, and delete unused core code | T4 | RR-core-13, RR-core-15, RR-docs-09, RR-core-08, RR-core-10 |
| T24 | JSON-RPC: parse each frame once, answer server requests, and keep the cause of a fault | T4 | RR-jsonrpc-08, RR-jsonrpc-09, RR-jsonrpc-11, RR-jsonrpc-12, RR-jsonrpc-05, RR-jsonrpc-06 |
| T25 | JSON-RPC: let the client own its requests, and make shutdown and blocked writes safe | T24 | RR-jsonrpc-10, RR-jsonrpc-02, RR-jsonrpc-03, RR-jsonrpc-04, RR-jsonrpc-07, RR-core-03 |
| T26 | `Tail`: return separate parse results, read pipes by block, and fix the follow and store defects | none | RR-nativetext-13, RR-nativetext-12, RR-nativetext-15, RR-nativetext-01, RR-nativetext-04, RR-nativetext-05, RR-nativetext-07, RR-nativetext-08 |
| T27 | Offer a literal replacement, and fix the one-file search and replace | none; easier after T28 | RR-nativetext-14, RR-nativetext-03, RR-nativetext-06, RR-nativetext-10 |

### Waiting for an answer

| # | Task | Depends on | Finding |
|---|------|------------|---------|
| T28 | Delete the unused `Native` commands, or fix them | Q1 | RR-nativefs-01 to RR-nativefs-09, RR-nativefs-11 to RR-nativefs-15, RR-nativetext-02, RR-nativetext-09 |
| T29 | Delete the unused typed gh results, or fix them | Q2, T14, T34 | RR-ghfzf-05, RR-ghfzf-06 |
| T30 | Decide timeout and strict-exit results in one place | Q4, T23 | RR-core-05, RR-core-06, RR-core-14 |

### Checks and shared code, after the repairs

| # | Task | Depends on | Finding |
|---|------|------------|---------|
| T31 | Add `Gh` and the analyzer rules to the `tw-amuru` skill, and compile the examples in the documents | T9, T10, T12, T13, T14, T15, T28, T29 | RR-docs-02 |
| T32 | `timewarp-ganda`: audit check that a path written in a file exists with the same letter case | T2, T7, T10 | RR-x-02 |
| T33 | `timewarp-nuru`: make the release verify step refuse a Debug DLL | T1 | RR-build-01 (recurrence) |
| T34 | `timewarp-nuru`: move the release pipeline into `TimeWarp.Nuru.DevCli` | T1, T33 | RR-build-06 |
| T35 | Delete this repository's copy of the release pipeline | T34 | RR-build-06 (this repository) |

## Notes per task

A task that is not listed here needs only the text of its findings.

**T1.** All three parts of the fix are needed. The unconditional `GeneratePackageOnBuild` line in each csproj overrides a condition in the
props file. Without a Release test run, the tests still check a different build from the one that ships.

**T3.** `RR-gitrepo-04` is one `PackageReference` to `TimeWarp.Terminal` in the Tools csproj. Add a `PackageConformance.Check` test for that kind of
leak in the same task. `CleanLocalFeedAsync` leaves the package, and this repository's dev CLI deletes its own feed.

**T4.** `RR-core-04` is limited to the missing record. Task 111-001 chose the empty return value on purpose, so it stays. `RR-core-01` is
constructed and is here because the same mock path changes.

**T6.** Two points need care:

- `timewarp-ganda` passes its own `--` (`tools/dev-cli/endpoints/test-coverage-session.cs:97`). It must drop that in the change that
  takes the new package. Otherwise the tool receives a second `--`.
- Check one real push with `NUGET_API_KEY` before relying on `RR-dotnet-08`. An SDK that ignores the variable would push without a key.

**T7.** Delete the four `.editorconfig` sections. Correcting their letter case would relax rules that the code already meets. Add
`Environment.Exit` to `BannedSymbols.txt`.

**T8.** Do this now, even if T16 follows. Refuse whenever `IsNewVersion` is false, before reading the tag.

**T10.** The form Steven chose for the decision records and the mascot images is in [decisions.md](decisions.md). Everything except the five decision records (0003, 0004, 0008, 0009, 0010) and the images can go ahead. Decision record 0001 still matches
the code and stays. The template example at `adr-template.md:3` may stay broken.

**T12.** Move `workload`, `watch`, `sln`, `solution`, `reference`, `list`, and `remove` to `DotNetGapVerbs` in the same change. Without
that, the analyzer gives wrong advice for them. Keep `NuGet().Verify` and the other partly unused builders until Q2 is answered.

**T13.** Add `WithArgument` first. The three call sites in ganda change with the new result type.

**T14.** Before removing `gh.elapsed_ms`, check that no saved SigNoz query reads it.

**T15.** Seven methods can be deleted without an answer. The eighth, `WorktreeAddNewBranchAsync`, is the subject of open task 166. If you
choose task 166, do it before the git runner change in this task, because both edit that file.

**T18.** This is a breaking change for ganda, whose test doubles implement `INuGetPackageService`. It is after T17 because T17
removes one user of the interface and its test doubles.

**T19.** This task has a risk that no earlier file names. The tests here run on released `TimeWarp.Jaribu` and `TimeWarp.Nuru` packages,
which were compiled against an earlier Amuru. Jaribu calls `CaptureAsync` on `DotNet.Builder()`
(`timewarp-jaribu/source/timewarp-jaribu/runfile-coverage.static.cs:258-270`), and Nuru calls it on `Shell.Builder()`
(`timewarp-nuru/source/timewarp-nuru/repl/input/repl-console-reader.clipboard.cs:78-82`). The accepted fix turns those methods into extension members, so those two
packages would no longer find them at run time. Two ways around it:

- Put the methods in a shared base class, as `GhCommandBuilder` already does. The runtime should find inherited methods, so the released packages
  should keep working. This was not tested. **This is the recommended way.**
- Use extension members, and keep the instance methods on `ShellBuilder` and `DotNetBuilder`.

Prove the choice by calling both paths from the released packages before converting the other builders. Count the savings again after
T12 and T13, because 120 of the 337 forwarding methods are in files T12 deletes.

**T20.** `RR-dotnet-06` was measured for `build` only. Many tests that compare command text need new expected text. The builder lists in
`dot-net.md` go away here.

**T21.** Do the `dotnet` part first. A blank `--match-head-commit` (`RR-ghfzf-01`) removes a safety check without an error, so if Q2 stays open, do
that part on its own.

**T23.** Record in the Design of `command-result.cs` why every mode connects stdout and stderr, then delete `cliwrap-exit-code-tests/`.

**T24.** Task 083 ruled out dispatching server methods. A fixed "method not found" reply is not dispatch.

**T25.** This is the least urgent JSON-RPC work, because five of its six findings are constructed. `RR-jsonrpc-02`, `03`, and `04` were read
in the code and never run. Write the failing test first. If a test passes without a change, close that finding.

**T26.** `RR-nativetext-04` needs a matching change in ganda's output stream. Measure both pipe paths before and after `RR-nativetext-12`, because
the gain is a hypothesis.

**T28.** If the answer to Q1 is to delete, one deletion settles all 16 findings, plus RR-nativefs-10 and RR-x-03. `Tail`,
`PathResolver`, and the one-file `Direct.SelectString` and `Direct.ReplaceInFiles` stay. If the answer is to keep the code, fix these first, because they can
lose or change data or file modes: RR-nativefs-02, 03, 01, 04, and 09, and RR-nativetext-02.

**T29.** T34 comes first because a shared release pipeline could become the first caller of `ListRunsAsync`. If the answer to Q2 is to delete,
write the rule into the Design regions of the four entry files (RR-x-01).

**T30.** If the answer to Q4 is yes, measure `CaptureAsync` on `true` first. Then the machine replaces the three fixes. If it is no, the
three fixes are small and separate. All three findings are constructed or minor, so this can wait.

**T31.** Wait for T28 and T29 only if they are going to happen. The test needs the final API, not every answer.

**T32.** The check comes after the repairs, so that it does not fail on day one. It must allow the custom `[ganda.audit]` section and template examples.

**T33.** Every repository that takes this check needs Release packages first, or its next release is refused.

**T34.** Nine repositories hold methods with the same names. The bodies were not compared, so the first step is that comparison.

## Findings without a task of their own

| Finding | Reason |
|---------|--------|
| RR-docs-13 | Belongs to open task 167, which rewrites the same guide. Add three points to it: the attestation guard, the missing `--prerelease`, and the wrong claim about which step makes the packages. Do task 167 after T1, because T1 makes the last one true |
| RR-core-07 | Constructed, and no task here changes `testing/mock-state.cs`. Fix it with the next change to that file |
| RR-core-09 | Constructed, and no task here changes `core/trace-context-propagation.cs`. Fix it with the next change to that file |

## Questions that hold a task

> Steven answered on 2026-12-25: see [decisions.md](decisions.md).

The full questions are in [disposition.md](disposition.md#questions-for-the-owner). Six findings are escalated and have no task of their own.

| # | Question, in short | Holds | Escalated findings |
|---|--------------------|-------|--------------------|
| Q1 | Keep the `Native` commands that nobody in the org calls? | T28 | RR-nativefs-10 |
| Q2 | Is "a public member has a caller in the org" the rule for the Tools package? | T29, the gh part of T21 | RR-x-01, RR-ghfzf-10 |
| Q3 | What happens to the five decision records that contradict the code, and to the unused mascot images? | those files in T10 | none |
| Q4 | May the Ramani machine that decides how a command ends run in production? | T30 | RR-core-11 |
| Q5 | Delete `WorktreeAddNewBranchAsync`, or do open task 166? | that method in T15 | none |
| Q6 | Who challenges RR-x-03 and RR-x-04, or do you accept them as they are? | nothing | RR-x-03, RR-x-04 |

If accepted, RR-x-03 joins T28 and RR-x-04 joins T26.

## Limits

- "No caller in the org" means the `master` checkouts on this machine.
- Reviews and synthesis came from one model. The two challenge rounds came from two other models.
- No build, test, or audit was run for this review. Each task has to confirm its own defect.
- Every deletion here breaks the public API. Both packages are in beta, so that is allowed.

Status: complete
