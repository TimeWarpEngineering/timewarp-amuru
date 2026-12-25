# Synthesis

- Snapshot: `5fd887f`, read in the source checkout (clean, and unchanged outside the host task folder)
- Input: the nine files under `boundaries/`, `findings.md`, and `architecture.md`
- Method: all nine boundary files were read in full. Where findings overlap or disagree, the code was read again. No
  build, test, or audit was run.

"Org repositories" below means the `master` checkouts under `/home/steve/worktrees/github.com/TimeWarpEngineering/` on
this machine, without this repository, searched on 2026-12-23. Their `.cs` files are evidence only.

All nine boundary reviews and this synthesis come from one model, `claude-opus-5-6`, in separate sessions. Nothing here has
had an independent check yet.

## Result

| | Count |
|---|---:|
| Findings raised by the boundary reviews | 124 |
| Merged into another finding | 8 |
| New cross-boundary findings | 2 |
| **Open for challenge** | **118** |
| of which Violations with a trigger the org produces today | 12 |
| of which Violations with a constructed trigger | 48 |
| of which Opportunities | 58 |

Three results matter most:

1. **Every published package that could be checked is a Debug build** (RR-build-01). This affects every consumer, and the fix is small.
2. **Much of the public surface has no caller in the org.** Seven findings say so, across six boundaries. Of the 48 constructed
   Violations, 20 are in code that those findings, or RR-gitrepo-11, would delete. Decide the deletions before fixing any of the 20.
3. **The other Violations with a produced trigger are mostly small and independent.** They can be fixed in any order.

## Merged findings

The survivor keeps the evidence of both. Details stay in the boundary files.

| Merged | Survivor | Why they are one finding |
|--------|----------|--------------------------|
| RR-jsonrpc-01 | RR-core-02 | The same missing check, on another launch path |
| RR-dotnet-11 | RR-core-12 | The missing timeout and standard input come from the same missing shared builder contract |
| RR-nativetext-11 | RR-nativefs-10 | One decision: does `Native` keep code without a caller? |
| RR-ghfzf-08 | RR-dotnet-13 | The same problem and the same kind of fix, in two folders |
| RR-docs-06, RR-docs-07, RR-docs-08, RR-docs-10 | RR-docs-04 | Documents that stayed after their code was removed or renamed. The fix for each is deletion |

### Survivors as they now read

- **RR-core-02.** A cancelled token still starts the process, on all three launch paths: CliWrap, the TTY process, and the
  JSON-RPC child. Fix: check the token once at the start of every execution mode of `CommandResult`, before mock matching, and as the
  first line of `JsonRpcClientBuilder.StartAsync`, before `Started` is set.
- **RR-core-12.** Write the execution methods, timeout, grace period, standard input, and validation once, on the shared builder
  contract. Of the 337 forwarding methods, 331 are in `dot-net-commands/` and 6 in `fzf-command/`. 120 of them are in the
  files RR-dotnet-09 would delete, so the two savings must not be added together.
- **RR-nativefs-10.** Delete the file commands, the text commands, and the aliases that no org repository calls. See "The two `Native`
  deletions together" below for what else goes.
- **RR-dotnet-13.** Use types that exclude the option combinations `dotnet` and `gh` reject. The gh cases were measured. Do this
  after the deletions, because several of the options would be gone.
- **RR-docs-04.** Delete the documents whose code was removed or renamed: the installation guide, the shell command reference, the
  migration guide, three architecture documents, the decision records, `overview.md`, `analysis/`, and `.agent/`. That is about
  12,000 lines. The unused images in `assets/` are part of it, but ask the owner about the mascot variants first.

## New cross-boundary findings

### RR-x-01

**Opportunity (evidence gap).** No rule says which members the public API should have.

- **Location:** `source/timewarp-amuru-tools/dot-net-commands/dot-net.cs:5`; `source/timewarp-amuru-tools/gh-commands/gh.cs:5`;
  `source/timewarp-amuru-tools/fzf-command/fzf.cs`; `source/timewarp-amuru-tools/git-commands/git.cs`;
  `source/timewarp-amuru-analyzers/shell-builder-analyzer.cs:190`
- **Evidence:**
  - Seven findings report public members that no org repository calls: RR-core-15 (in part), RR-gitrepo-10, RR-nativefs-10, RR-nativetext-11,
    RR-dotnet-09, RR-ghfzf-10, and RR-ghfzf-11. The `dotnet` and `ghfzf` reviews both recorded the missing rule as an evidence gap.
  - One more case was found here: no `.cs` file in an org repository uses `CliConfiguration`. RR-core-15 names only two of its
    members.
  - The rule exists in two places, for part of the surface. `source/timewarp-amuru-analyzers/typed-builder-table.cs:25` says "Gh covers only
    the verbs the org calls". Task 127 asked for "the concrete consumer that needs it" before a native command group comes back. Neither
    covers `DotNet`, `Git`, `Fzf`, or single options.
  - The surface is large partly because there is no way around it. `DotNet.Builder()` reaches any command, but `Fzf` has no
    `WithArgument` (RR-ghfzf-11), `Gh` has no general entry (RR-ghfzf-12), and the analyzer does not name `DotNet.Builder()`
    (RR-build-07).
- **Trigger (produced):** each task that adds a builder. Task 152, for example, added typed results and commands that still have no caller.
- **Impact:** unused members hide defects. 20 of the 60 open Violations are in code proposed for deletion. Each member also needs tests,
  documents, and API baseline lines.
- **Fix:**
  1. State the rule in the Design regions of the four entry files: a public member has a caller in the org, and everything else goes through the
     general entry.
  2. Give `Gh` and `Fzf` a general entry, and name the general entry in the analyzer messages (RR-ghfzf-12, RR-ghfzf-11, RR-build-07).
  3. Then apply the deletions that are accepted. Each keeps its own ID, because each has its own exceptions.
- **Recurrence:** a proposed check that lists the members of `PublicAPI.Shipped.txt` that no org repository calls. It needs the other
  checkouts, so it fits a scheduled report better than CI. One text search over 31 checkouts took 0.1 seconds.

### RR-x-02

**Opportunity.** Nothing checks that a path written in a file exists with the same letter case.

- **Location:** `CLAUDE.md:1`; `.editorconfig:306`, `:315`, `:322`, `:327`; `documentation/`; `analysis/`
- **Trigger (produced):** two different mistakes, found by the `build` and `docs` reviews.
  - Folders were renamed to kebab-case on 2026-03-18 (commits `ec7833c` and `78d1179`). The four `.editorconfig` sections
    (RR-build-03) and most of the 48 broken links (RR-docs-11) still use the old names.
  - `CLAUDE.md` has imported `@Agents.md` since the commit that added `AGENTS.md` (`8f43c04`, 2025-08-27). It never worked on Linux
    (RR-docs-01).
- **Evidence:** `ganda repo audit --list-checks` has `kebab-path-names`, which checks the names themselves. No listed check covers references to
  them.
- **Impact:** each case failed silently. Claude sessions ran without the repository's rules for sixteen months.
- **Fix:** one proposed audit check in `timewarp-ganda` for three kinds of reference, with exact case: `@file` imports in `CLAUDE.md`,
  `.editorconfig` sections that match no tracked file, and relative Markdown links. The three findings keep their own fixes here. Only
  their proposed checks move into this one.
- **Recurrence:** the check is the prevention. The next rename then fails the audit.

## Corrections to boundary findings

The boundary files are frozen, so corrections are recorded here. A challenger should use these versions.

| Finding | Correction | Basis |
|---------|------------|-------|
| RR-core-02 | The text says the JSON-RPC child checks the caller's token at `json-rpc-child-process.cs:69`. It does not. That token comes from the state machine, which `json-rpc-client.cs:157` starts without the caller's token | read again in the code; RR-jsonrpc-01 was right |
| RR-core-01 | The trigger is **constructed**. No org repository calls `WithZeroExitCodeValidation` | search of 31 checkouts |
| RR-core-05 | The trigger is **constructed**. No org repository calls `.Pipe(` or `WithZeroExitCodeValidation` | the same search |
| RR-core-03 | The trigger is **constructed**. No org repository sets a path override. The two JSON-RPC callers start `codex` and `grok`, not a `.cs` file. No ganda test names those two classes or creates the probes that use them with their defaults | search of ganda and the other checkouts |
| RR-core-06 | The trigger is **constructed**. No org file uses both `TtyPassthroughAsync` and `WithTimeout`. A call split over two files would not be seen | the same search |
| RR-core-07 | The trigger is labelled produced, but it rests on "a builder bug" and names none. Not settled here, and counted as constructed below | for the challenger |
| RR-ghfzf-10, RR-ghfzf-12 | Their evidence gap is partly answered for commands: `typed-builder-table.cs:25` states the rule. It is still open for options | read in the code |

The defects in RR-core-01, 03, 05, and 06 are unchanged. Only the claim that something reaches them today is withdrawn.

## Findings that depend on each other

### Deletions settle other findings

| If this is accepted | These need no fix of their own |
|---------------------|--------------------------------|
| RR-nativefs-10 (with RR-nativetext-11) | RR-nativefs-01 to 09, RR-nativefs-11, 12, 13, 14, and 15, RR-nativetext-02 and 09 |
| RR-dotnet-09 | RR-dotnet-01, 02, and 05 |
| RR-ghfzf-10 | RR-ghfzf-05 and 06, part of RR-ghfzf-01 |
| RR-ghfzf-11 | RR-ghfzf-02, 03, and 04 |
| RR-gitrepo-11 | RR-gitrepo-07, two of the three symptoms in RR-gitrepo-09 |
| RR-core-11 | RR-core-05, 06, and 14 |
| RR-docs-04 | 44 of the 48 links in RR-docs-11 |

### The two `Native` deletions together

The two reviews each keep something for the other:

- RR-nativefs-10 keeps `FindItem`, `FindCriteria`, the directory walk, and the glob matcher, because `native/text/` uses them.
- RR-nativetext-11 deletes the folder and glob search. The only org caller, in ganda, passes one file path.

In the code, `native/text/text-files.cs` is the only file in `native/text/` that uses the walk. It needs the walk only when the path is a
folder, or when `Include` or `Exclude` is set. If `SelectString` and `ReplaceInFiles` take one file and drop those two options, the walk
has no user left. `file-system-walk.cs`, `glob-matcher.cs`, `find-criteria.cs`, and `direct.find-item.cs` (503 lines) can go too, and so can
most of `text-files.cs`. That is why RR-nativefs-12 and 14 are in the table above.

If the owner keeps folder search instead, RR-nativefs-14 and RR-nativetext-02 are still needed.

### Order matters

1. **RR-build-07 before RR-dotnet-09.** Deleting a builder also deletes its analyzer row. `workload`, `watch`, `sln`, `solution`, `reference`,
   `list`, and `remove` would then be unknown verbs. `shell-builder-analyzer.cs:190-192` tells the caller of an unknown verb to try
   `DotNet.Tool().Run("workload")`, which is wrong, and warnings are errors in this org. So the deletion must also move those verbs to
   `DotNetGapVerbs`, and the message must name `DotNet.Builder()`. The table test does not catch a verb that is in neither list.
2. **RR-ghfzf-11 adds `WithArgument` before it deletes options.** RR-ghfzf-12 comes before or with RR-ghfzf-10.
3. **RR-dotnet-09, then RR-core-12, then RR-dotnet-10.** Each step leaves less code for the next. RR-dotnet-12 and RR-dotnet-13 come after the
   deletions.
4. **RR-core-04 with RR-ghfzf-09.** Both need the start error of a missing program to reach the caller. RR-core-04 on its own reverses part of
   task 111-001.
5. **RR-build-06 before the last word on `ListRunsAsync`** (RR-ghfzf-10). A shared release pipeline could be its first caller.
6. **RR-build-01 does not wait for RR-build-06.** RR-docs-13 comes after RR-build-01, because one of its corrections depends on it.
7. **RR-gitrepo-10 before RR-docs-14.** The API deletions come before the `Gh` and builder parts of RR-docs-02.

## Shared causes without a separate finding

These patterns cross boundaries, but each fix already belongs to a finding. They are listed so that the fixes follow one direction.

- **A failure is returned as ordinary data.** RR-core-04, RR-gitrepo-09, RR-dotnet-02, RR-ghfzf-05, and RR-ghfzf-09. The Design of `command-result.cs`
  already says that a command that never ran must be distinguishable from one that succeeded. The Tools helpers do not follow it. After
  the deletions, RR-core-04, RR-gitrepo-09, and RR-ghfzf-09 remain. That is too little for a shared result type.
- **Tests compare command text and never ask the program.** Tests assert the broken form in RR-dotnet-01, 03, and 05, RR-gitrepo-03, and
  RR-ghfzf-08. RR-dotnet-12 is the fix for `dotnet`, and the merged gh finding shows that the same check should work for `gh`.
- **Release rules are owned by `TimeWarp.Nuru.DevCli` and copied here.** RR-build-06, RR-gitrepo-11, and RR-docs-13. RR-build-01 shows the cost: Nuru
  fixed the same defect, and the fix did not reach this copy.
- **Examples in documents are not compiled.** RR-docs-02 and RR-docs-05 need one test. RR-docs-03 and RR-docs-14 use it too.

## Ranking

Violations come first, then Opportunities. Within a group, the first one matters most.

### 1. Violations with a produced trigger (12)

| Rank | Finding | Why it is here |
|-----:|---------|----------------|
| 1 | RR-build-01 | Every consumer gets Debug builds of both packages and the analyzer |
| 2 | RR-gitrepo-01 | Clean deletes parts of installed npm packages. Two CI workflows do this today |
| 3 | RR-core-02 | A cancelled command can still take effect, a `git push` for example |
| 4 | RR-docs-01 | Claude workers never see the repository rules. The fix is one line |
| 5 | RR-gitrepo-03 | The commit count is wrong or fails when the local default branch is behind or missing |
| 6 | RR-core-04 | "The tool is missing" looks like "nothing was picked" |
| 7 | RR-dotnet-03 | A tool's `--help` shows the wrong help and reports success |
| 8 | RR-build-02 | Failed builds and tests can lose their telemetry |
| 9 | RR-dotnet-07 | A publish is recorded as a build |
| 10 | RR-gitrepo-02 | Every test run deletes the checkout's build output |
| 11 | RR-gitrepo-04 | An undeclared package dependency. Nothing fails today |
| 12 | RR-build-03 | Settings that have no effect. Nothing fails today |

### 2. Violations with a constructed trigger, in code that stays (28)

- **Can hang, leave a process running, or lose or expose data:** RR-jsonrpc-02, RR-jsonrpc-03, RR-jsonrpc-04, RR-ghfzf-01, RR-nativetext-08,
  RR-nativetext-04, RR-jsonrpc-07, RR-nativetext-03, RR-ghfzf-07, RR-nativetext-10
- **Wrong result without an error:** RR-core-01, RR-core-03, RR-nativetext-01, RR-gitrepo-06, RR-core-05, RR-core-06, RR-core-07, RR-dotnet-04,
  RR-gitrepo-05, RR-core-09, RR-nativetext-06, RR-core-08
- **Fails with an error, or gives a misleading message:** RR-jsonrpc-05, RR-dotnet-06, RR-core-10, RR-jsonrpc-06, RR-nativetext-05, RR-nativetext-07

### 3. Violations with a constructed trigger, in code proposed for deletion (20)

Decide the deletion first. If the code stays, the first six can lose or change data or file modes, and they
move to the top of group 2.

RR-nativefs-02, RR-nativefs-03, RR-nativefs-01, RR-nativetext-02, RR-nativefs-04, RR-nativefs-09, RR-nativefs-05, RR-nativefs-07, RR-nativefs-08,
RR-nativefs-06, RR-nativetext-09, RR-dotnet-01, RR-dotnet-02, RR-dotnet-05, RR-ghfzf-02, RR-ghfzf-03, RR-ghfzf-04, RR-ghfzf-05, RR-ghfzf-06,
RR-gitrepo-07

### 4. Opportunities (58)

- **Decide the surface, then delete:** RR-x-01, RR-nativefs-10, RR-dotnet-09, RR-ghfzf-11, RR-ghfzf-10, RR-gitrepo-10, RR-gitrepo-11, RR-docs-04
- **Remove repeated code:** RR-core-12, RR-build-06, RR-dotnet-10, RR-core-11, RR-gitrepo-13, RR-gitrepo-14, RR-nativefs-14
- **Checks that prevent a repeat:** RR-dotnet-12, RR-x-02
- **Better behaviour for current callers:** RR-dotnet-08, RR-gitrepo-08, RR-ghfzf-09, RR-ghfzf-12, RR-build-07, RR-build-04, RR-core-13,
  RR-gitrepo-09, RR-jsonrpc-08, RR-jsonrpc-09, RR-nativetext-14, RR-nativetext-12
- **Types and simpler structure:** RR-dotnet-13, RR-dotnet-14, RR-ghfzf-13, RR-gitrepo-15, RR-nativetext-13, RR-jsonrpc-10, RR-jsonrpc-12, RR-core-14
- **Documents that mislead a reader today:** RR-docs-02, RR-docs-03, RR-docs-13, RR-docs-05, RR-docs-12, RR-docs-15, RR-docs-14, RR-docs-11, RR-dotnet-15
- **Small deletions:** RR-docs-09, RR-core-15, RR-jsonrpc-11, RR-gitrepo-12, RR-build-05, RR-build-08, RR-ghfzf-14, RR-nativetext-15
- **Only if the native file commands stay:** RR-nativefs-13, RR-nativefs-12, RR-nativefs-11, RR-nativefs-15

## Questions only the owner can answer

The code cannot settle these. Disposition should route them and not decide them.

1. **Should `Native` keep file and text commands that have no caller?** (RR-nativefs-10) Task 127 decided to keep them.
2. **Is "a public member has a caller in the org" the rule for the Tools package?** (RR-x-01) Tasks 151 and 152 asked for some of the
   unused members by name: `NuGet().Verify`, `Pr().Checks`, `Release().List`, and the typed gh results.
3. **Which documents does this repository keep?** (RR-docs-04) This includes the accepted decision records and the mascot images.
4. **May the machine that decides how a command ends run in production?** (RR-core-11) Task 138 left it in the tests. One benchmark should
   come first.

## For the challenge

- **Scope of round 1:** all 118 findings with status `open`. The eight merged rows are covered by their survivors.
- **Reviewer:** a model other than `claude-opus-5-6`, which raised everything. If only that model is available, independence is "same model,
  fresh context".
- **Size:** 118 findings may be too many for one challenger. The groups under **Ranking** can each go to one session.
- **Where a second look is worth most:**
  - RR-build-01: the build configuration of the published DLLs, read again from the packages.
  - RR-jsonrpc-02, 03, and 04: argued from decompiled runtime code and never run.
  - Every "no org caller" claim: the searches cover this machine's checkouts only.
  - The corrected trigger labels above, and RR-core-07.
  - The order rule for RR-build-07 and RR-dotnet-09.

## Coverage

The coverage of each area is in `coverage.md`, and this unit did not extend it. All production source was read. Five test areas, the
root `.editorconfig`, and the older documents were sampled. So a statement here such as "no test covers this" comes from a sample
wherever `coverage.md` says `sampled`.

Status: complete
