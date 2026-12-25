# Coverage

Inventory rows only. Each boundary unit replaces its own `unverified` row with what it read.

| Area | Boundary | Status | Reason |
|------|----------|--------|--------|
| Manifests (`*.csproj`, `*.props`, `*.targets`, `*.slnx`, `global.json`, `nuget.config`, `BannedSymbols.txt`) | `build` | examined | read in full and reviewed; `timewarp-amuru.slnx` read by inventory only |
| `source/timewarp-amuru/` core, interfaces, testing, root files | `core` | examined | all 22 files read in full |
| `tests/timewarp-amuru/command-completion/` | `core` | examined | all 5 files read in full |
| `tests/timewarp-amuru/single-file-tests/` `core/`, `configuration/`, `script-support/` | `core` | sampled | 4 of 36 test files read in full, 10 in excerpts; the rest by test name only or skipped (budget) |
| `source/timewarp-amuru/json-rpc/` | `jsonrpc` | examined | all 15 files read in full |
| `tests/timewarp-amuru/single-file-tests/json-rpc/` | `jsonrpc` | examined | all 7 files read in full |
| `source/timewarp-amuru-tools/` git, nu-get, repo, root files | `gitrepo` | examined | all 29 `.cs` files read in full |
| `tests/timewarp-amuru/single-file-tests/` `git-commands/`, `repo-services/` | `gitrepo` | sampled | 9 of 23 files read in full, 1 in part; the rest by test name only (budget) |
| Analyzer, dev CLI, CI, hooks, `.tools/`, test infrastructure, `single-file-tests/analyzers/` | `build` | examined | all files read in full |
| `.editorconfig` files | `build` | sampled | `source/` and `tests/` files read in full; root file: severities, section headers, and the last 70 lines, not the style options |
| `source/timewarp-amuru/native/` file-system, aliases, path resolver | `nativefs` | examined | all 30 files read in full |
| `tests/timewarp-amuru/single-file-tests/native/` `file-system/`, `path-resolver.cs` | `nativefs` | sampled | 10 of 24 files read in full; the rest by test name only (budget) |
| `source/timewarp-amuru/native/text/` | `nativetext` | examined | all 29 files read in full |
| `tests/timewarp-amuru/single-file-tests/native/text/` | `nativetext` | examined | all 11 files read in full |
| `source/timewarp-amuru-tools/dot-net-commands/` | `dotnet` | examined | all 38 files read; the identical execution methods of `dot-net.workload.cs` were filtered out |
| `tests/timewarp-amuru/single-file-tests/dot-net-commands/` | `dotnet` | sampled | 4 of 27 files read in full, 8 by test name and expected command; 15 not read (budget) |
| `source/timewarp-amuru-tools/` gh, fzf | `ghfzf` | examined | all 34 files read in full |
| `tests/timewarp-amuru/single-file-tests/` `gh-commands/`, `fzf-command/` | `ghfzf` | sampled | 7 of 18 files read in full (all 3 gh files), 3 without their headers; 8 fzf files not read (budget) |
| `readme.md`, `AGENTS.md`, `CLAUDE.md`, `glossary.md`, `skills/`, `samples/`, `documentation/overview.md`, `documentation/user/`, `documentation/developer/` guides, how-to guides, and reference | `docs` | examined | all read in full |
| `documentation/conceptual/`, `documentation/release-notes/`, `documentation/posts/`, `progressive-enhancement-pattern.md`, `overview.md` | `docs` | sampled | 11 of 28 files read in full, 9 in part; 7 release notes and `adr-template.md` checked only for links and names |
| `analysis/`, `.agent/`, `cliwrap-exit-code-tests/` | `docs` | sampled | 4 files read in full; openings of 13 more; the rest by link and name check or not read (historical) |
| `assets/` | `docs` | sampled | references checked; images not opened |
| `kanban/` | none | skipped | outside the review (`scope.md`) |

## Challenge round 1

Round 1 re-read the cited lines for every open finding. Area statuses are unchanged. Sampled stays sampled. "No org caller" stays limited to the checkouts on this machine. Some `dotnet` and `gh` claims were checked against the local SDK and `gh`.
