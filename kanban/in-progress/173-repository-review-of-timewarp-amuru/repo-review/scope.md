# Repository review scope

- Trigger: ganda repo review (comprehensive), 2026-12-23
- Repository: TimeWarpEngineering/timewarp-amuru
- Source checkout: /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-amuru/master (branch master)
- Host task: 173 (kanban/to-do/173-repository-review-of-timewarp-amuru)

## Snapshot identity

- Reviewed revision: 5fd887f85b889557e2c6fc5fd425983f94200024
- Local change identity: e69de29bb2d1d6434b8b29ae775ad8c2e48c5391
- Excluded host folder: kanban/to-do/173-repository-review-of-timewarp-amuru
- Host checkout (not the reviewed snapshot): /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-amuru/task-173-repository-review-of-timewarp-amuru at cff65b976892a82feb3c27cd8426111be351d052

Identity and changed paths are the Flow 253 identity and per-path commands, run in the source
checkout with `<sha>` = the reviewed revision and `<host>` = the excluded host folder.

## Changed paths

- none

## Snapshot notes

- The source checkout was at `cff65b9` with an empty `git status` when inventory ran.
  `git diff --stat 5fd887f HEAD` there lists one file, this host's `task.md`, so the reviewed
  code is the code at `5fd887f`. No finding rests on uncommitted files.
- Read code only in the source checkout. The host worktree holds the review files.

## Boundaries

Risk order: public API and correctness-critical code first. The slug is the `<boundary>` part of
a finding id (`RR-core-01`). File counts are tracked files, 2026-12-23. Paths under
`source/timewarp-amuru/` are written `core:`, and under `source/timewarp-amuru-tools/` `tools:`.

| # | Slug | Paths owned | Files | Lines | Tests to read as evidence |
|---|------|-------------|------:|------:|---------------------------|
| 1 | `core` | `core:` `core/`, `interfaces/`, `testing/`, and the root `*.cs` files (`cli-configuration`, `script-context`, `app-context-extensions`, `global-usings`, `type-stem-identifier-attribute`) | 22 | 3392 | `core/`, `configuration/`, `script-support/`, `tests/timewarp-amuru/command-completion/` |
| 2 | `jsonrpc` | `core:` `json-rpc/` | 15 | 1798 | `json-rpc/` |
| 3 | `gitrepo` | `tools:` `git-commands/`, `nu-get/`, `repo/`, root `*.cs` | 29 | 2302 | `git-commands/`, `repo-services/` |
| 4 | `build` | `source/timewarp-amuru-analyzers/`, `tools/`, `.github/`, `.githooks/`, `.tools/`, `msbuild/`, every `*.csproj`, `*.props`, `*.targets`, `*.slnx`, `global.json`, `nuget.config`, `BannedSymbols.txt`, `.editorconfig` files, test infrastructure (`tests/timewarp-amuru/*.cs`, `multi-file-runners/`) | ~50 | ~4400 | `analyzers/` |
| 5 | `nativefs` | `core:` `native/file-system/`, `native/aliases/`, `native/path-resolver.cs` | 30 | 2151 | `native/file-system/`, `native/path-resolver.cs` |
| 6 | `nativetext` | `core:` `native/text/` | 29 | 4156 | `native/text/` |
| 7 | `dotnet` | `tools:` `dot-net-commands/` | 38 | 9925 | `dot-net-commands/` |
| 8 | `ghfzf` | `tools:` `gh-commands/`, `fzf-command/` | 34 | 2620 | `gh-commands/`, `fzf-command/` |
| 9 | `docs` | `readme.md`, `overview.md`, `AGENTS.md`, `CLAUDE.md`, `glossary.md`, `documentation/`, `analysis/`, `.agent/`, `skills/`, `samples/`, `cliwrap-exit-code-tests/`, `assets/` | ~100 | ~16000 | none |

Notes for the reviewers:

- Test paths are under `tests/timewarp-amuru/single-file-tests/` unless written in full. Tests are
  evidence for the boundary they cover and count against the file budget. A test file not read is
  `sampled` or `skipped` in `coverage.md`.
- `public-api/PublicAPI.Shipped.txt` of a package is shared reading for the boundaries of that
  package. Each reviewer reads the lines for its own types.
- `build` is over the file budget. Read the analyzer, `workflow-command.cs`, the manifests, and
  `workflow.yml` first; the six hooks are near copies, so one or two are enough to sample.
- `docs` is over the budget. It checks drift against the code, so it runs last. Read the shipped and
  current documents first (`readme.md`, `AGENTS.md`, `CLAUDE.md`, `skills/`, `documentation/user/`,
  `documentation/developer/`, `samples/`), then sample the historical ones.
- `kanban/` is outside the review. A kitchen is history that `ganda why` cites, not code.

## Budgets

| Budget | Limit | Reason |
|--------|------:|--------|
| Boundary reviews | 9 | One per row above. The launcher seeded 6. `native/` and the Tools package do not fit the 40-file cap as single boundaries |
| Files per boundary reviewer | 40 | As seeded |
| Challenge rounds | 2 | As seeded, and the reference's cap |
| Debate iterations each | 3 | As seeded |
| Launcher units per run | 24 | As seeded. Plan: 1 inventory, 9 boundaries, 1 synthesis, 2 or more challenge, 1 disposition, 1 recommendations |

Status: complete
