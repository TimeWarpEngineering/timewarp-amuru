# Boundary review: ghfzf

- Reviewer: claude-opus-5-6 / 5b6cdc28-4029-448d-9498-cbfeddd9e216
- Snapshot: `5fd887f`, read in the source checkout
- Scope: the 34 files of the `ghfzf` row in `scope.md`
- Method: code reading, plus probes of the installed `gh` 2.106.0 and `fzf` 0.75.0. No build or test of this repository
  was run.

Paths starting with `gh-commands/` or `fzf-command/` are under `source/timewarp-amuru-tools/`. "Org callers" means the
`master`, `dev`, and `main` checkouts (and `wasmi/timewarp`) under
`/home/steve/worktrees/github.com/TimeWarpEngineering/` on this machine, without this repository, searched for `.cs`
files on 2026-12-23. Those repositories are evidence only and were not reviewed.

**Probes.** They ran in a temporary folder outside every repository, which was deleted afterwards. "Measured" below
means one of these:

- `fzf` ran in filter mode, which needs no terminal.
- `gh` commands that could write (`issue create`, `pr create`, `release create`) ran with an invalid token against a
  repository that does not exist, so nothing could be posted.
- A hook on this machine blocks `gh pr merge`, so nothing about `merge` was measured. Claims about it come from the
  code and from `gh pr merge --help`.
- One small .NET program ran the same directory enumeration as `FromFiles`.

This is the same model as the earlier boundary reviewers, in a separate session. The findings index was read before
this unit, so agreement with those reviews is not independent.

## Summary

| ID | Kind | Title |
|----|------|-------|
| RR-ghfzf-01 | Violation, constructed | A blank option value is dropped, so a filter or a safety check disappears |
| RR-ghfzf-02 | Violation, constructed | `WithRead0` turns the whole `FromInput` list into one item |
| RR-ghfzf-03 | Violation, constructed | `FromStdin` gives fzf an empty list when the selection is captured |
| RR-ghfzf-04 | Violation, constructed | `FromFiles` follows folder links and repeats files |
| RR-ghfzf-05 | Violation, constructed | `GetStatusAsync` reports "signed out" when GitHub cannot be reached |
| RR-ghfzf-06 | Violation, constructed | The typed gh methods change the builder and can conflict with options already set |
| RR-ghfzf-07 | Violation, constructed | A repository URL that contains a token is written to the span |
| RR-ghfzf-08 | Opportunity | Use types that exclude option combinations gh rejects |
| RR-ghfzf-09 | Opportunity | Return a selection result from fzf, not a string |
| RR-ghfzf-10 | Opportunity | Delete the gh options and typed results no org repository uses |
| RR-ghfzf-11 | Opportunity | Reduce the fzf builder to what is used, plus `WithArgument` |
| RR-ghfzf-12 | Opportunity | Add a general `Gh` entry so every gh call gets a span |
| RR-ghfzf-13 | Opportunity | Take run ids and pull request numbers as numbers |
| RR-ghfzf-14 | Opportunity | Delete small leftovers and correct one Design note |

## Findings

### RR-ghfzf-01

**Violation, constructed.** A blank option value is dropped, so a filter or a safety check disappears.

- **Location:** `gh-commands/gh.command-builder.cs:124-131` (`AddOption`); the blank-selector checks in
  `gh.pr.merge.cs:84`, `gh.pr.view.cs:43`, `gh.pr.checks.cs:52`, and `gh.run.download.cs:39`
- **Trigger (constructed):** the caller passes an empty string, for example a commit id that a failed lookup left empty.
  The org callers that were read check the lookup's exit code first, or guard the value themselves
  (`timewarp-ganda/master/source/timewarp-ganda-host-checks/gh-task-pull-request-store.cs:113`).
- **Evidence:** `AddOption` skips null, empty, and whitespace values without an error. The result depends on the option:
  - `WithMatchHeadCommit("")` on a merge: the check that the head has not moved is gone, and the merge goes ahead.
  - `Merge("")`: no selector, so gh picks the pull request of the current branch.
  - `WithRepo("")`: gh uses the repository of the working directory.
  - `WithCommit("")` on `run list`: runs of every commit come back. DevCli's `CiRunPromotion` filters by commit again
    for its own reasons, so its callers are safe.
  - `WithBody("")` on `pr create` or `issue create`: a legitimate value is lost. Without a terminal gh then stops with
    "must provide `--title` and `--body`", while `--body ""` passes that check (measured).
- **Impact:** a caller's mistake widens the command instead of failing it.
- **Fix:** null means "not set". Throw `ArgumentException` in the `With…` method for a blank repository, commit, branch, or
  selector, as `Gh.Api` and `Release().Create` already do for their arguments. Pass an empty body, title, or notes through.
- **Recurrence:** one test per option group with an empty string.

### RR-ghfzf-02

**Violation, constructed.** `WithRead0` turns the whole `FromInput` list into one item.

- **Location:** `fzf-command/fzf.cs:126-136` (`BuildStdin`), `:162-171`; `fzf-command/fzf.scripting-options.cs:50-60`
- **Trigger (constructed):** `Fzf.Builder().WithRead0().FromInput("a", "b")`. No org caller uses `WithRead0`.
- **Evidence (measured):** `BuildStdin` always ends items with a newline, and `--read0` makes fzf split on NUL only. Given
  `alpha\nbeta\n`, `fzf --read0 --filter=alp` returned both lines as one match. The test
  `NullHandling_Should_AddFlags` checks only the command text for this combination.
- **Same cause, two smaller cases:**
  - Without `WithRead0`, an item that contains a newline becomes two choices.
  - With `WithPrint0`, the result ends in a NUL character. `SelectAsync` trims only `\r` and `\n`, so the caller gets
    `"alpha\0"`.
- **Fix:** delete `WithRead0` and `WithPrint0` (RR-ghfzf-11). If they stay, the separator must be one value that writes the
  input, sets the flag, and splits the output.
- **Recurrence:** a real-fzf test in filter mode with two items.

### RR-ghfzf-03

**Violation, constructed.** `FromStdin` gives fzf an empty list when the selection is captured.

- **Location:** `fzf-command/fzf.cs:86-91`; Design at `:18`; `fzf-command/fzf.input-methods.cs:39-43`
- **Trigger (constructed):** `Fzf.Builder().FromStdin().SelectAsync()` in a script that has data piped into it. No org caller.
- **Evidence (read in the code):** the Design says `FromStdin` leaves stdin to the caller. `Build()` returns a command with no
  configured stdin, and only the two passthrough modes connect the caller's stdin (`core/command-result.cs:626-630`).
  `SelectAsync`, `CaptureAsync`, and `RunAsync` keep CliWrap's default, which is an empty stream. fzf then has nothing to list.
  The passthrough modes do connect stdin, but they do not return the selection.
- **Same cause:** an empty `FromInput` list, an empty `FromCommand` string, and no source at all fall through to the same branch.
  Under `TtyPassthroughAsync` fzf then sees a terminal and lists the files of the working directory instead of nothing.
- **Impact:** the piped data is ignored without an error.
- **Fix:** delete `FromStdin`. Hold one input source that is either set or not, so that an empty list stays an empty list, and
  throw in `Build()` when no source was chosen.
- **Recurrence:** a test that builds each source empty and checks the configured stdin.

### RR-ghfzf-04

**Violation, constructed.** `FromFiles` follows folder links and repeats files.

- **Location:** `fzf-command/fzf.cs:153-163`
- **Trigger (constructed):** a folder link that points to one of its own parents, below the working directory. No org caller
  uses `FromFiles`.
- **Evidence (measured):** the same enumeration options over a tree with one `.cs` file, one link to its folder, and one link
  from that folder to itself returned 81 paths.
- **Related:**
  - The walk also enters `.git`, `bin`, `obj`, and `node_modules`. fzf's own walker skips `.git` and `node_modules` by default.
  - The whole tree is read before fzf starts.
  - The core package already has a walk whose Design says links are not followed (`native/file-system/file-system-walk.cs:7`),
    so the two packages disagree.
- **Fix:** delete `FromFiles`. A caller can pass any list to `FromInput`, or pipe `git ls-files` through `SelectWithFzf`.
- **Recurrence:** none needed after the deletion.

### RR-ghfzf-05

**Violation, constructed.** `GetStatusAsync` reports "signed out" when GitHub cannot be reached.

- **Location:** `gh-commands/gh.auth.status.cs:39-50`, `:86-88`; `gh-commands/gh.json.cs:18-27`
- **Trigger (constructed):** a network failure during the call. No org repository calls `GetStatusAsync`.
- **Evidence (measured):** with an unreachable proxy, `gh auth status --json hosts` exits 0 and gives the account the state
  `error`. An invalid token gives the same state. The method maps both to `SignedIn` false, and `GhAuthAccount` does not read
  the `error` text that the test's own sample JSON contains. A non-zero exit, for example from a gh too old to know `--json`
  here, also becomes `SignedIn` false.
- **Impact:** a script tells the user to run `gh auth login` when the network is down.
- **Fix:** delete the method (RR-ghfzf-10). The two org callers of `Auth().Status()` use the exit code or parse the text. If it
  stays, return signed in, signed out, or could not check, and carry gh's error text.
- **Recurrence:** RR-gitrepo-09 is the same problem in the git helpers, and one result shape could serve both.

### RR-ghfzf-06

**Violation, constructed.** The typed gh methods change the builder and can conflict with options already set.

- **Location:** `gh-commands/gh.pr.view.cs:28-31`; `gh-commands/gh.run.list.cs:62-65`; `gh-commands/gh.auth.status.cs:41`;
  `gh-commands/gh.command-builder.cs:231-236`
- **Trigger (constructed):** either of these. No org caller uses the typed methods.
  1. `Gh.Pr().View("42").WithComments().ViewPullRequestAsync()`. The method clears `--json` and `--jq` but keeps
     `--comments`. gh rejects the pair: "specify only one of --comments or --json" (measured). The result says there was no
     success, which reads like "no such pull request".
  2. A second call on the same builder. After `GetStatusAsync()`, `CaptureAsync()` also sends `--json hosts`. After
     `ListRunsAsync()`, the caller's own `WithJson` fields and `WithJq` expression are gone.
- **Impact:** running a command changes what the next run does. No other execution method in the package does that.
- **Fix:** build the typed argument list in a local copy and leave the fields alone.
- **Recurrence:** a test that `ToArguments()` is the same before and after each typed call.

### RR-ghfzf-07

**Violation, constructed.** A repository URL that contains a token is written to the span.

- **Location:** `gh-commands/gh.telemetry.cs:36-40`; Design at `:9-13`
- **Trigger (constructed):** `WithRepo("https://user:<token>@github.com/o/r")`. Five org calls of the builder's `WithRepo`
  were found. By their names, the values are owner and repository slugs, not URLs. The values themselves were not traced.
- **Evidence:** gh accepts such a URL for `--repo` (measured: the request went to `repos/o/r`). `Start` tags the value as given.
  The endpoint tag has a cleaner for exactly this case (`EndpointPath`), and the repository tag has none.
- **Rule broken:** the file's Design says tokens never reach a tag.
- **Fix:** tag only the last two path segments, or refuse a URL in `WithRepo`. Refusing is simpler and also answers part of
  RR-ghfzf-01.
- **Recurrence:** extend `ApiWithFullUrl_Should_TagOnlyThePath` with a repository case.

### RR-ghfzf-08

**Opportunity.** Use types that exclude option combinations gh rejects.

- **Location:** `gh-commands/gh.api.cs`, `gh.pr.checks.cs`, `gh.command-builder.cs:225-248`, `gh.pr.view.cs`
- **Evidence (measured):** the builders accept each of these, and gh refuses to run them:

  | Built | gh's answer |
  |-------|-------------|
  | `Api(…).WithPaginate().WithSlurp().WithJq(…)` | `--slurp` is not supported with `--jq` |
  | `Api(…).WithSlurp()` | `--paginate` is required |
  | `Pr().Checks().WithWatch().WithJson(…)` | cannot use `--watch` with `--json` |
  | `Pr().Checks().WithFailFast()` | needs `--watch` |
  | `….WithJq(…)` without `WithJson` | needs `--json` |
  | `Pr().View().WithComments().WithJson(…)` | only one of the two |

- **The tests hide it:** `Api_Should_EmitEndpointMethodFieldsAndFlags` and `PrChecks_Should_EmitWatchFlags` assert the first and
  third rows as expected output. They compare text and never ask gh.
- **Fix:** put dependent options on the option they need: `WithPaginate(slurp: true)`, `WithWatch(interval, failFast)`,
  `WithJson(fields, jq)`. Most of the rest goes away with RR-ghfzf-10.
- **Also:** `WithState`, `WithStatus`, and `WithEvent` take any text, though gh lists fixed values for state and status.
- **Recurrence:** every answer above is a flag error, not an answer from GitHub, so the check proposed in RR-dotnet-12 should work for gh too.
  Run it with an invalid token, and leave out commands that write.

### RR-ghfzf-09

**Opportunity.** Return a selection result from fzf, not a string.

- **Location:** `fzf-command/fzf.cs:119-122`
- **Evidence:** fzf documents separate exit codes: 1 for no match, 2 for an error, and 130 for a cancel. No match and an unknown
  option were confirmed as 1 and 2 (measured). `SelectAsync` returns `""` for all of them, and also when fzf is not installed (RR-core-04).
  - ganda has code for a missing fzf that cannot run: two `catch` blocks look for an `InvalidOperationException` that mentions
    fzf (`timewarp-ganda/master/source/ganda-worktree/endpoints/worktree-add-command.cs`). `SelectAsync` throws no such
    exception when fzf is missing. The user reads "No task selected." and not the install hint.
  - With `WithMulti`, the choices come back as one string with newlines. With `WithExpect` or `WithPrintQuery`, the first line is
    not a choice at all.
- **Fix:** give `FzfBuilder.SelectAsync` its own result: the selected items, or nothing matched, or cancelled, or failed with the
  error text. This does not need the core change in RR-core-04, but the missing-program case does need the start error to get
  through.
- **Impact:** the three org call sites change by one line each, and ganda's install hint starts to work.
- **Recurrence:** the compiler makes a caller look at the result before it can read an item.

### RR-ghfzf-10

**Opportunity.** Delete the gh options and typed results no org repository uses.

- **Location:** `gh-commands/`
- **Evidence:** calls through the `Gh` entry points were counted in org code.
  - **Used:** `Api` (30 lines), `Run().List` (15), `Run().Download` (12), `Auth().Token` (6), `Pr().View` (4), `Auth().Status` (2),
    `Release().Create` (2), and one each for `Issue().List`, `Pr().Create`, and `Pr().Merge`. Calls split across lines after
    `Gh.Run()` are not in these numbers.
  - **Entry points with no caller:** `Pr().Checks` and `Release().List`.
  - **Typed results with no caller:** `ListRunsAsync`, `ViewPullRequestAsync`, and `GetStatusAsync`, with their six public
    types. Findings 05 and 06 are in this code.
  - **Options with no caller include:** `WithSlurp`, `WithSilent`, `WithInclude`, `WithHostname`, `WithActive`, `WithBodyFile`,
    `WithMilestone`, `WithAssignee`, `WithAuthor`, `WithDraft`, `WithFill`, `WithReviewer`, `WithSquash`, `WithRebase`,
    `WithDeleteBranch`, `WithAdmin`, `WithSubject`, `WithMatchHeadCommit`, `WithComments`, `WithAsset`, `WithNotes`,
    `WithNotesFile`, `WithTarget`, and `WithLatest`.
- **Fix:** delete them, their tests, and the two analyzer rows. `WithArgument` still reaches every flag.
- **Counterpoint for the disposition:** task 152 asked for `Checks`, `Release().List`, and the typed results by name, so that ganda and
  the dev CLIs could move to them. That has not happened a month later. `ListRunsAsync` is the one worth a second look: many
  repositories parse the same run list into their own `CiRunSummary`. If RR-build-06 gives the release pipeline one owner, that
  owner could use it. Otherwise delete it too.
- **Recurrence:** the same as RR-dotnet-09.

### RR-ghfzf-11

**Opportunity.** Reduce the fzf builder to what is used, plus `WithArgument`.

- **Location:** `fzf-command/`
- **Evidence:** the org has three fzf call sites, all in ganda. They use 8 of the builder's 74 distinct public builder methods: `FromInput`,
  `WithDelimiter`, `WithNth`, `WithWithNth`, `WithPrompt`, `WithHeight`, `WithLayout`, and `WithBorder`. `SelectWithFzf` has no caller.
  - Findings 02, 03, and 04 are all in methods nobody calls.
  - The builder has no `WithArgument`, unlike `Gh`. A flag that is not modeled cannot be passed at all, which is why the
    list has to be complete. fzf 0.75 has many that are missing, such as `--accept-nth`, `--style`, and `--footer`.
  - `FromCommand` contains an 80-line parser for quoted command text (`fzf.cs:174-257`). An unclosed quote is accepted.
    `Shell.Builder(…).WithArguments(…).Build().SelectWithFzf()` does the same job without parsing.
- **Fix:** add `WithArgument(s)`. Then delete `FromCommand`, `FromFiles`, `FromStdin`, and the option methods without a caller. Keep
  `SelectWithFzf`, which replaces `FromCommand`, and the options the docs show (`WithPreview` and
  `WithHeader`). Eight of the ten files can become one.
- **Impact:** most of 849 lines and most of the package's 95 public API lines that name fzf.
- **Docs that change with it:** `skills/tw-amuru/SKILL.md:208-211` shows `FromCommand`.
- **Recurrence:** with `WithArgument` in place, a new method needs a caller first.

### RR-ghfzf-12

**Opportunity.** Add a general `Gh` entry so every gh call gets a span.

- **Location:** `gh-commands/gh.cs`; `gh-commands/gh.command-builder.cs:28` (the constructor is not public)
- **Evidence:** task 152 exists because raw gh calls do not show up in SigNoz. ganda still makes raw calls for commands without a
  builder: `run view`, `repo view`, `pr list`, `pr edit`, `run rerun`, `release view`, and others. Its
  `GitHubCliInvocation` Design says so: "`BuilderAsync` wraps `Shell.Builder("gh")` for verbs with no typed builder (gh pr list)
  and for callers that pass arbitrary arguments." Those calls get no gh span.
- **Fix:** add `Gh.Command("run", "view")`, which returns a `GhCommandBuilder` with the same execution methods. The span takes its
  name from those fixed words, and everything else goes through `WithArgument` and stays untagged. This matches
  `DotNet.Builder()` and is much smaller than one class per command.
- **Limit:** many of ganda's raw calls go through its own process service, not through Amuru. They benefit only if ganda moves
  them.
- **Recurrence:** the analyzer could then name `Gh.Command` for every raw `gh` call, not only the covered ones.

### RR-ghfzf-13

**Opportunity.** Take run ids and pull request numbers as numbers.

- **Location:** `gh-commands/gh.run.cs:25`; `gh-commands/gh.pr.cs:23`, `:27`, `:33`
- **Evidence:** `Download(string runId)` takes text, while `GhWorkflowRun.DatabaseId` is a `long`. All 12 org calls found on one line
  convert the id first, 11 of them with `ToString(CultureInfo.InvariantCulture)` and one through a helper. ganda does the same
  for a pull request number.
- **Fix:** change `Download` to take a `long`. Add an `int` overload to `View` and `Merge`, and keep the text one for branches and URLs.
- **Recurrence:** the compiler. A blank or malformed run id can no longer be passed, which also closes that part of
  RR-ghfzf-01.

### RR-ghfzf-14

**Opportunity.** Delete small leftovers and correct one Design note.

- **`fzf-command/fzf.cs:16-17`, wrong Design:** it says `Pipe` has no options overload and that the options reach the source command
  only. `Build()` passes them to `Pipe` at `:83`, and the test `CommandOptions_Should_ReachTheFzfStage` proves they reach fzf.
  Delete the two lines.
- **`fzf.cs:38`, `:86-89`:** the `UseStdin` branch returns the same command as the default. Task 088 kept it because removing the
  branch alone gives an unused-field warning. Removing `FromStdin` with it (RR-ghfzf-03) solves that.
- **`fzf.extensions.cs:27-30`:** `ExtractFzfArguments` only calls `CopyArguments`.
- **`gh.telemetry.cs:24`, `:59`:** `gh.elapsed_ms` repeats the span's own duration. No reader of the tag was found in org code. Task 152
  asked for it, so check saved SigNoz queries before removing it.
- **`gh.pr.cs`, `gh.run.cs`, `gh.auth.cs`, `gh.issue.cs`, `gh.release.cs`:** each group class stores a `Verb` that its only creator
  always sets to the same word. A constant does the same.
- **Recurrence:** none needed.

## Rules checked

- **Lead from the `dotnet` review (RR-dotnet-07):** settled, no finding. Each gh execution opens its own span, so several calls in one
  command do not overwrite each other. The tests cover this.
- **fzf flags:** every flag the builder can emit is accepted by fzf 0.75 (measured). `--header-lines=1` gave no match in the probe
  only because it used up the matching line.
- **gh flags:** every flag the builders emit is in `gh <command> --help` for 2.106. No finding.
- **Secrets in spans:** apart from RR-ghfzf-07, only the command words, the endpoint path, the exit code, and the time are tagged. An
  exception adds its type name only. No finding.
- **An expected non-zero exit is an error span:** `pr checks` with pending checks (exit 8) and `pr view` without a pull request are
  marked as errors. The Design and `gh.md` say so. No finding.
- **No raw process start:** both folders go through `Shell.Run` (I2, I5). **No use of Ramani (I3).** No finding.
- **`gh.md`:** its table, base classes, and span section match the code. No drift found.
- **Repeated execution methods:** `Gh` writes them once in its base class, which is the shape RR-core-12 asks for. `FzfBuilder`
  repeats them, does not implement `ICommandBuilder`, and has no `WithTimeout`. `Gh` lacks `TtyPassthroughAsync` and
  `SelectAsync`. All of that belongs to RR-core-12.

## Evidence gaps

- **Is the `Gh` surface meant to cover gh or only what the org calls?** RR-ghfzf-10 and RR-ghfzf-12 depend on the answer, as
  RR-dotnet-09 does. Checked: the Design regions and task 152, which lists commands but gives no rule for adding more. The rule
  would live in the Design of `gh.cs`.
- **Which gh versions are supported?** `auth status --json` is newer than the 2.40 that ganda's doctor asks for as a minimum. The first
  version that has it was not checked. The rule would live in the same place.

## Leads for other boundaries

Not findings, and no ids.

- `docs`: `readme.md:163-171`, `:351-369` and `skills/tw-amuru/SKILL.md:196-217` show members that RR-ghfzf-10 and RR-ghfzf-11 would
  delete.
- Synthesis: RR-dotnet-09, RR-nativefs-10, RR-nativetext-11, RR-gitrepo-10, and RR-ghfzf-10 and 11 all report public code without an
  org caller. They may be one root cause. RR-dotnet-13 and RR-ghfzf-08 are the same pattern in two folders.

## Coverage

| Files | Status |
|-------|--------|
| All 34 files of the boundary, `gh.md` included | examined |
| Tests: `gh.arguments`, `gh.telemetry`, `gh.typed-results`; `fzf-builder.from-input`, `.select-async`, `.validation`; `fzf-extensions.select-with-fzf` | read in full |
| Tests: `fzf-builder.build-comprehensive`, `.with-scripting`, `.with-layout` | read without their file headers |
| The other 8 fzf test files | not read (budget) |
| `core/command-result.cs`, `core/command-extensions.cs`, `core/command-options.cs`, `typed-builder-table.cs` | excerpts, as neighbours |
| Kitchens of tasks 088 and 152 | 088 read; 152 without the end of its Results |
| Org repositories | excerpts, as consumers |

41 files were read in full, 1 over the budget.

Status: complete
