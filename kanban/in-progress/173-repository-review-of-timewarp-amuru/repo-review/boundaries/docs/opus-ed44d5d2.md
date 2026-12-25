# Boundary review: docs

- Reviewer: claude-opus-5-6 / ed44d5d2-3568-42c3-81a7-d5f35580f33b
- Snapshot: `5fd887f`, read in the source checkout
- Scope: the `docs` row in `scope.md`
- Method: documents were compared with the code, the public API lists, and the published packages. No build or test of
  this repository was run.

Documentation is never evidence of what the code should do. Where a document and the code disagree, the finding is about
the document. Every such finding is an Opportunity and says "Documentation drift" in its first line.

**Probes.** "Measured" below means one of these, run on 2026-12-23. The scratch folder was outside every repository and
was deleted afterwards.

- The C# examples of `readme.md`, `SKILL.md`, `how-to-use-script-context.md`, and `installation.md` were compiled against
  the published 3.0.0-beta.18 packages. Two kinds of illustration were adjusted first: the property list at
  `SKILL.md:65-78`, and the `private static` line at `readme.md:286`.
- A script checked every relative link, and every method name in a call, against the files and the public API lists.
- Small programs ran `echo` through CliWrap 3.12.0 and through Amuru 3.0.0-beta.18.
- Download links, GitHub releases, and nuget.org were only read.

This is the same model as the earlier boundary reviewers, in a separate session. The findings index was read before this
unit, so agreement with those reviews is not independent.

## Summary

| ID | Kind | Title |
|----|------|-------|
| RR-docs-01 | Violation | `CLAUDE.md` imports a file that does not exist, so Claude never loads `AGENTS.md` |
| RR-docs-02 | Opportunity | Documentation drift: the `tw-amuru` skill teaches calls that the analyzer rejects, and omits `Gh` |
| RR-docs-03 | Opportunity | Documentation drift: the install commands give 2.0.0, but the readme describes 3.0 |
| RR-docs-04 | Opportunity | Documentation drift: two user documents describe tools that left this repository |
| RR-docs-05 | Opportunity | Documentation drift: the ScriptContext guide does not compile |
| RR-docs-06 | Opportunity | Documentation drift: the migration guide's "new way" does not compile |
| RR-docs-07 | Opportunity | Documentation drift: three architecture documents describe layers that do not exist |
| RR-docs-08 | Opportunity | Documentation drift: accepted decision records contradict the code |
| RR-docs-09 | Opportunity | Delete `cliwrap-exit-code-tests/` and record the real cause |
| RR-docs-10 | Opportunity | Delete the historical folders and unused images |
| RR-docs-11 | Opportunity | Documentation drift: 48 relative links are broken, and nothing checks them |
| RR-docs-12 | Opportunity | Documentation drift: `AGENTS.md` has five outdated statements |
| RR-docs-13 | Opportunity | Documentation drift: the release guide omits a guard that can refuse a release |
| RR-docs-14 | Opportunity | Documentation drift: the "complete" git reference covers 10 of 23 methods |
| RR-docs-15 | Opportunity | Use absolute URLs in the readme, because it is also the nuget.org page |

## Findings

### RR-docs-01

**Violation.** `CLAUDE.md` imports a file that does not exist, so Claude never loads `AGENTS.md`.

- **Location:** `CLAUDE.md:1`
- **Trigger (produced):** any Claude Code session in this repository on Linux.
- **Evidence:** the file is one line, `@Agents.md`. The tracked file is `AGENTS.md`, and Linux file names are case-sensitive.
  This review session shows the result: its project instructions contained the text `@Agents.md` and nothing from `AGENTS.md`.
- **Impact:** Claude workers miss every repository rule. Examples are the public API procedure, the strict mock default, and the
  stale runfile cache.
- **Fix:** change the line to `@AGENTS.md`, as `timewarp-architecture` and `timewarp-software` have it.
- **Recurrence:** a proposed `ganda repo audit` check that every `@file` import in `CLAUDE.md` resolves with exact case.

### RR-docs-02

**Opportunity.** Documentation drift: the `tw-amuru` skill teaches calls that the analyzer rejects, and omits `Gh`.

- **Location:** `skills/tw-amuru/SKILL.md:21`, `:32`, `:43`, `:49`; `readme.md:209`
- **Evidence:**
  - Lines 43 and 49 show `Shell.Builder("dotnet")` with `build` and `test`. The package's own analyzer reports both as errors
    (AMURU0001, measured). `readme.md:209` has the same problem.
  - The skill never mentions the `Gh` builders or the three analyzer rules. An agent that writes `Shell.Builder("gh")` for
    `gh run list` gets a compile error that the skill does not prepare it for.
  - Line 32 looks up versions without `--prerelease`, so it lists nothing newer than 2.0.0 (measured).
- **Impact:** `ganda` copies this skill to the org's agents. The copy in `timewarp-flow` is byte-identical. The first example an agent
  reads does not compile.
- **Fix:** use a neutral command such as `npm` in those examples. Add a short `Gh` section and one line per analyzer rule. Add
  `--prerelease` to line 32.
- **Related:** RR-ghfzf-11 and RR-dotnet-09 would remove members shown at `:153` and `:208-211`.
- **Recurrence:** a test that compiles the C# blocks of `SKILL.md` and `readme.md` with the analyzer on. The probe for this review
  did that in one small project.

### RR-docs-03

**Opportunity.** Documentation drift: the install commands give 2.0.0, but the readme describes 3.0.

- **Location:** `readme.md:49`, `:52`, `:55`, `:77`; `documentation/user/installation.md:65`, `:74`
- **Evidence:**
  - `dotnet add package TimeWarp.Amuru` installs 2.0.0 (measured). Every 3.0 version is a prerelease.
  - The readme documents members that 2.0.0 does not have, such as `AsJsonRpcClient` and `WithStandardInputFile`.
  - `readme.md:55` says it documents "the 2.0 API" and that the package version is `3.0.0-beta.4`. The version is
    `3.0.0-beta.18` (`source/Directory.Build.props`).
  - A runfile with `#:package TimeWarp.Amuru` and no version fails with NU1015 unless central package management supplies one
    (measured). The Quick Start and both runfile guides show that form.
  - `installation.md` names `1.0.0-beta.10`.
- **Related, outside the files:** the GitHub release `v3.0.0-beta.1` is marked as a full release and as "Latest".
- **Fix:** add `--prerelease` to the commands and `@*-*` to the runfile examples while 3.0 is in beta. Delete the version sentence at
  `readme.md:55` and link to GitHub Releases.
- **Also:** hand-written release notes stop at beta.9, while GitHub generates notes for every release. Notes exist for beta.6 and
  beta.7, which were never published. Keep the 2.0.0 notes and write one 3.0 note at the stable release.
- **Recurrence:** no version numbers in the documents. The compile test in RR-docs-02 covers the members.

### RR-docs-04

**Opportunity.** Documentation drift: two user documents describe tools that left this repository.

- **Location:** `documentation/user/installation.md` (593 lines); `documentation/developer/reference/shell-commands.md` (265 lines)
- **Evidence:**
  - Most of `installation.md` explains how to install `multiavatar`, `generate-avatar`, and similar programs from this repository's
    releases. There is no `exe/` folder and no CI step that builds them.
  - The download links return 404 for the two files tried, the Linux installer and the Linux archive (measured). The last release with
    any attached file is v1.0.0-beta.21, from March.
  - The "CI/CD Pipeline" section (`:564-585`) describes a pipeline that no longer exists.
  - `shell-commands.md` is entirely about those programs, and `documentation/overview.md:16` calls it the "complete shell command
    reference". The two files also disagree on the Windows install folder (`.tools` and `.local\bin`).
  - The one C# example in `installation.md` (`:78`) does not compile (measured).
- **Impact:** a new user who follows the installation guide reaches dead downloads.
- **Fix:** delete both files and their links. The readme's install section covers the library.
- **Recurrence:** the link check in RR-docs-11, extended to download links.

### RR-docs-05

**Opportunity.** Documentation drift: the ScriptContext guide does not compile.

- **Location:** `documentation/developer/how-to-guides/how-to-use-script-context.md:30`, `:45`, `:105`, `:115`, `:119`;
  `how-to-use-app-context-extensions.md:18-19`, `:149-153`; `samples/*.cs` lines 3-4
- **Evidence:**
  - `GetLinesAsync`, `ExecuteAsync`, and `Shell.Builder("dotnet", "build")` do not exist. Four of the five lines failed in the probe.
    Line 119 uses the same missing `ExecuteAsync`.
  - The AppContext guide says scripts need `LangVersion=preview` and `EnablePreviewFeatures=true`. They do not: a script without them
    compiled and ran on the pinned SDK (measured). All three samples set them too.
- **Fix:** use `CaptureAsync` with `GetStdoutLines()`, and `RunAsync`. Remove both properties from the guide and the samples.
- **Recurrence:** the compile test in RR-docs-02, extended to the how-to guides. The samples are already compiled by
  `verify-samples`, so moving guide code into samples also works.

### RR-docs-06

**Opportunity.** Documentation drift: the migration guide's "new way" does not compile.

- **Location:** `analysis/migration-guide.md`; link at `readme.md:483`
- **Evidence:** the readme offers it for "migrating from older versions", but it covers 0.x to 1.0. Its new-style code uses
  `Shell.Builder("npm", "install")`, `result.Lines`, and `WithValidation(…)`. None of them is in the public API. It also sends `vim` to
  `PassthroughAsync` (`:118`), while the readme says `vim` needs `TtyPassthroughAsync`.
- **Fix:** delete the file and the link. The breaking changes of 2.0 are in `documentation/release-notes/2.0.0.md`.
- **Recurrence:** none needed after the deletion.

### RR-docs-07

**Opportunity.** Documentation drift: three architecture documents describe layers that do not exist.

- **Location:** `documentation/conceptual/architectural-layers.md` (976 lines);
  `documentation/developer/progressive-enhancement-pattern.md` (1414 lines);
  `documentation/conceptual/timewarp-ecosystem-architecture.md` (250 lines)
- **Evidence:**
  - Layers 5 and 6 are the `timewarp` tool and an `exe/` folder. Neither is in this repository.
  - Builders are placed under `Source/TimeWarp.Amuru/`. They live in the Tools package.
  - The documents show `Direct.FindRoot()`, `Bash.GitRoot()`, `Ghq.Builder()`, `Gwq.Builder()`, and the extensions `When`, `WhenNotNull`,
    and `Unless`. None is in the public API.
  - The ecosystem document says Ganda, Multiavatar, and Kijamii are in this repository and lists the move as "in progress".
- **Impact:** 2640 lines that a reader has to disprove. An agent that follows the pattern document would add layers the repository dropped.
- **Fix:** delete all three. The readme's Architecture section and the Design regions describe the current structure. If the
  `Direct` and `Commands` split needs a home, it is one paragraph in a Design region.
- **Related:** RR-nativefs-10 and RR-nativetext-11 decide how much of that split stays.
- **Recurrence:** structure is described only beside the code.

### RR-docs-08

**Opportunity.** Documentation drift: accepted decision records contradict the code.

- **Location:** `documentation/conceptual/architectural-decision-records/`; link at `readme.md:477`
- **Evidence:** the readme sends readers here "for detailed design rationale". These records are marked accepted or approved:

  | Record | It decides | The code |
  |--------|------------|----------|
  | 0003 | Opt-in caching through `.Cached()` | No such method. The readme says "NO CACHING" |
  | 0004 | No interfaces and no mocks | `ICommandBuilder<TBuilder>` and `CommandMock` are public |
  | 0008 | Tests use real commands, and a failure gives an empty string | `CommandMock` exists. A failure is reported in the result |
  | 0009 | Build scripts use raw `Process`, never this library | The dev CLI references both packages, and `ProcessStartInfo` is banned |
  | 0010 | A `TestRunner` class in a helpers project | Tests use Jaribu |

  Record 0002 is marked superseded and names no successor. The index calls the library `TimeWarp.Cli`, omits 0010, and all nine of its
  links are broken.
- **Fix:** delete the folder and the readme link. The current reasons are in the Design regions and the task kitchens, and
  `ganda why <path>` finds them.
- **Recurrence:** none needed after the deletion.

### RR-docs-09

**Opportunity.** Delete `cliwrap-exit-code-tests/` and record the real cause.

- **Location:** `cliwrap-exit-code-tests/`; `source/timewarp-amuru/core/command-result.cs` (Design region)
- **Answers evidence gap G3** in `architecture.md`: no build, test, or CI step uses the folder, and nothing explains why it stays.
- **Evidence (measured, 60 runs per row on CliWrap 3.12.0):**

  | `echo test` through `ExecuteAsync` | Result |
  |------------------------------------|--------|
  | Validation `None`, output not connected | exit 1 in 59 runs, 0 in 1 |
  | Default validation, output not connected | an exception in 59 runs, 0 in 1 |
  | Validation `None`, output read and discarded | exit 0 in 60 runs |

  The folder's readme blames `CommandResultValidation.None`. That is wrong, because the default validation fails just as often. The
  trigger is that nobody connected the child's output. The likely mechanism is that CliWrap closes the unused pipe and the child
  gets a write error. `true`, which writes nothing, always returned 0.
- **Amuru is not affected.** `RunAsync`, `CaptureAsync`, `PassthroughAsync`, `StreamStderrAsync`, and `StreamToFileAsync` returned 0 in all 40
  runs each. The code connects both streams in every CliWrap mode it was read in.
- **Also:** the readme lists two files that are not there, and its own table reads the same symptom as a validation problem.
- **Fix:** delete the folder (9 files, 615 lines). Add one line to the Design of `command-result.cs`: every mode connects stdout and stderr,
  because CliWrap makes a child fail when its output is not connected. The Design does not say this today, so a later cleanup could
  remove a pipe that looks unused.
- **Recurrence:** a test that `echo` returns 0 through `StreamStderrAsync`, the mode where stdout looks unused.

### RR-docs-10

**Opportunity.** Delete the historical folders and unused images.

- **Location:** `overview.md`; `analysis/`; `.agent/`; `assets/`
- **Evidence:**
  - `overview.md` (470 lines) is an early vision document. Its own banner says it does not match the API. No file links to it.
  - `analysis/` (21 files, 4588 lines) holds design proposals from before 1.0 and reviews of utilities that have left the repository. Only the
    migration guide is linked from outside the folder (RR-docs-06).
  - `.agent/workspace/` (8 files) holds dated diagnoses of finished work.
  - `.agent/step-by-step-workflow.md` tells an agent to stop and ask before every step. That contradicts how `ganda task work` runs. No
    file refers to it.
  - Nine images under `assets/` are not referenced here, in `timewarp-software`, or in `timewarp-flow`. Only `logo.png` and
    `mascot/amuru-hero.png` are used.
- **Impact:** searches for an API name return old proposals beside the real thing.
- **Fix:** delete them. Git keeps the history. Then remove the `.agent` entry from `.editorconfig` and from
  `.tools/timewarp/ganda/audit/line-cap-baseline.json`. Ask the owner about the mascot variants first, because they may be used outside git.
- **Recurrence:** reports belong in the kitchen of the task that produced them.

### RR-docs-11

**Opportunity.** Documentation drift: 48 relative links are broken, and nothing checks them.

- **Location:** 35 links in `documentation/`, 13 in `analysis/`
- **Evidence (measured):** most still use the names from before the folders were renamed in March, such as `HowToUseScriptContext.md` and
  `../Conceptual/ArchitecturalLayers.md`. Two of the 35 are a deliberate example in the decision record template. `readme.md` and
  `SKILL.md` have no broken relative link.
- **Fix:** RR-docs-04, 06, 07, 08, and 10 delete the files that hold 44 of them. The other four are in the two runfile guides (one each) and
  `git-commands.md:449-450`.
- **Recurrence:** a proposed `ganda repo audit` check for relative Markdown links with exact case. None of the listed checks covers links.

### RR-docs-12

**Opportunity.** Documentation drift: `AGENTS.md` has five outdated statements.

- **Evidence:**
  - **`:42`** sends the reader to `.ai/04-csharp-coding-standards.md`. There is no `.ai/` folder. The `tw-csharp` skill covers it.
  - **`:23`** says the shipped API baseline is the `3.0.0-beta.2` surface plus two members. `PublicAPI.Shipped.txt` also holds the `Gh` builders,
    `Tail`, and later additions.
  - **`:11`** says `NetAnalyzers` is pinned to the same build as the SDK. The SDK is 11.0.100 and the analyzers are 11.0.101
    (`Directory.Packages.props:26`).
  - **`:38`** clears a runfile cache with `rm -rf`. `ganda runfile cache --clear` does it now.
  - **`:6-7`** gives raw `dotnet` commands first. The org's `tw-dev-cli` skill prefers `./bin/dev build` and `./bin/dev test`.
- **Same kind, outside the file:** `BannedSymbols.txt:2` points to the `amuru` skill. It is named `tw-amuru`.
- **Fix:** correct the first, fourth, and fifth, and `BannedSymbols.txt`. Delete the version history in `:23` and the sentence in `:11`.
- **Recurrence:** leave out versions that a manifest already states.

### RR-docs-13

**Opportunity.** Documentation drift: the release guide omits a guard that can refuse a release.

- **Location:** `documentation/developer/guides/releasing.md:6`, `:48`, `:65-84`, `:95`
- **Evidence, against `release-command.cs` in the pinned `TimeWarp.Nuru.DevCli` 4.0.0-beta.28:**
  - The guide lists eight guards. A ninth requires a `ganda repo attest` note on the released tree. This repository's `dev.jsonc` sets no
    mode, and the default is to refuse. The guide says only that the release job runs no attestation gate (`:126`).
  - Guard 8 says CI must have passed at `HEAD`. The command also accepts an earlier green commit when only `kanban/` changed after it.
    It then tags that commit, not `HEAD` (`:92`).
  - The `gh release create` line omits `--prerelease`, which the command adds for beta versions. Someone who retries by hand from
    the guide would publish a beta as a full release.
  - Line 48 says the build step produces the packages. The test step then replaces them (RR-build-01).
- **Impact:** the guide says a reader can release "from this document alone". That reader would meet a refusal it does not mention.
- **Fix:** delete the guard list and the pipeline steps, which describe code owned by `timewarp-nuru`. Point to `dev release --dry-run` and
  the `tw-release` skill. Keep what is specific to this repository: the version file, the public API step, and the publishing policy.
- **Recurrence:** the command prints its own guards, so a copy is not needed.

### RR-docs-14

**Opportunity.** Documentation drift: the "complete" git reference covers 10 of 23 methods.

- **Location:** `documentation/developer/reference/git-commands.md:3`
- **Evidence:** the public `Git` class has 23 method names. Ten have a section. The missing ones include `FetchAsync`, `WorktreeAddAsync`,
  `WorktreeRemoveAsync`, and `CloneBareAsync`. The ten sections match the signatures in the public API list.
- **Fix:** decide RR-gitrepo-10 first, because it deletes some of these methods. Then replace the file with one short example per remaining
  group, and drop the copied signatures and record definitions. An editor shows those.
- **Recurrence:** the compile test in RR-docs-02 for the examples.

### RR-docs-15

**Opportunity.** Use absolute URLs in the readme, because it is also the nuget.org page.

- **Location:** `readme.md:1`, `:55`, `:193`, `:467`, `:477-486`, `:503`; packed by both csproj files
- **Evidence (measured):** the nuget.org page of 3.0.0-beta.18 has the image source `assets/mascot/amuru-hero.png`, which is relative to
  nuget.org. None of the readme's documentation links was found as a link in that page.
- **Impact:** the package page shows a broken image, and its reader cannot reach the documents.
- **Fix:** use the raw GitHub URL for the image and full GitHub URLs for the links. The logo at `readme.md:20` already does this.
- **Recurrence:** the link check in RR-docs-11 can reject relative links in a file that is packed as a package readme.

## Rules checked

- **Readme and skill examples:** apart from the lines named in RR-docs-02, every compiled example is valid on 3.0.0-beta.18.
  Two variables in the skill are declared twice inside one block, which is only a presentation choice. No finding.
- **"Tests can never silently run real commands" (`readme.md:183`):** RR-core-03 shows one path that does, `AsJsonRpcClient`. The code is the
  problem, not the sentence.
- **`native-text-commands.md`:** its statements about the saved-stream note and the custom folder describe the intended behaviour. RR-nativetext-07
  and 08 report the code. No finding here.
- **Method names in the current guides:** `command-execution.md`, `native-text-commands.md`, `how-to-use-json-rpc.md`, `git-commands.md`, and
  `json-rpc-support-design.md` name no missing method. Their descriptions of behaviour were read, not tested again.
- **Samples:** all three match the public API. CI compiles them and does not run them.
- **`glossary.md`:** it holds only the template rows. That is the baseline the audit creates. No finding.
- **Release posts under `documentation/posts/`:** announcements of 1.0.0, now edited to say .NET 11. Not worth a finding.

## Evidence gaps

- **Which documents does this repository want to keep?** No enforced rule or Design region says so. The findings above propose the readme,
  `AGENTS.md`, the skill, the release guide, and the guides that compile. Checked: `ganda why` on `installation.md`, the audit's list of
  checks, and `.editorconfig`. The rule would live in `AGENTS.md`, with the link and compile checks behind it.

## Leads for other boundaries

Not findings, and no ids.

- Synthesis: RR-docs-04, 06, 07, 08, and 10 share one root cause. Documents were kept after the code they describe was removed or renamed.
  They could be one task.
- Synthesis: RR-docs-02 and RR-docs-05 need the same compile test.
- `timewarp-nuru`: the release guide copies its behaviour (RR-docs-13).

## Coverage

| Files | Status |
|-------|--------|
| `readme.md`, `AGENTS.md`, `CLAUDE.md`, `glossary.md`, `SKILL.md`, the three samples and their props file | read in full |
| `documentation/overview.md`, `user/`, `developer/reference/`, `developer/how-to-guides/`, `developer/guides/` | read in full |
| `timewarp-ecosystem-architecture.md`, `json-rpc-support-design.md`, the decision record index, records 0002, 0003, 0004, and 0007 | read in full |
| Release notes beta.4 and beta.9, both posts, `analysis/migration-guide.md`, `.agent/step-by-step-workflow.md` | read in full |
| `cliwrap-exit-code-tests/`: readme and `01-basic-comparison.cs` | read in full; one more file in part |
| Records 0001, 0005, 0006, 0008, 0009, 0010; `architectural-layers.md`; `progressive-enhancement-pattern.md`; `overview.md` | read in part |
| The rest of `analysis/` and `.agent/workspace/` | openings of 11 files; the rest by link and name check only |
| The other release notes and `cliwrap-exit-code-tests/` files | not read |
| `assets/` | references checked; the images were not opened |

34 files were read in full, within the budget of 40.

Status: complete
