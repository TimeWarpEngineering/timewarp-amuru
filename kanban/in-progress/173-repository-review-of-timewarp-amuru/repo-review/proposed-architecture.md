# Proposed architecture

- Writer: claude-opus-5-6 / 8f23301f-0631-46f1-a63f-6d9086f49c64
- Snapshot: `5fd887f`
- The observed diagram and the edge numbers are in [architecture.md](architecture.md). Task numbers are in [recommendations.md](recommendations.md).

The project structure is sound: there are no cycles, and no stated rule is broken. The proposal changes one package edge, and moves two
responsibilities to `TimeWarp.Nuru.DevCli`. Everything else is less code inside the same projects.

## Proposed

```mermaid
graph TD
  subgraph shipped["Shipped packages"]
    Tools["TimeWarp.Amuru.Tools"]
    Core["TimeWarp.Amuru"]
  end
  Analyzers["timewarp-amuru-analyzers<br/>(packed inside TimeWarp.Amuru)"]
  Tests["tests"]
  DevCli["tools/dev-cli"]
  Ramani["TimeWarp.Ramani"]
  Terminal["TimeWarp.Terminal"]
  NuruDevCli["TimeWarp.Nuru.DevCli<br/>+ release pipeline"]
  Ganda["timewarp-ganda"]

  Tools -->|E1| Core
  Core -.->|"E2 analyzer, packed"| Analyzers
  Core -->|E3| Ramani
  Core -->|E4| Terminal
  Tools ==>|"E5 now declared (T3)"| Terminal
  Tests -->|"E6, E7"| shipped
  DevCli -->|"E12, E13"| shipped
  DevCli -->|"E16, now also runs the release (T34, T35)"| NuruDevCli
  Ganda ==>|"new: version check (T16)"| NuruDevCli
```

Edges that do not change and add nothing here are left out: E8 to E11, E14, E15, and E17.

## Changes to the edges

| Edge | Today | Proposed | Task | Finding |
|------|-------|----------|------|---------|
| E5, Tools to `TimeWarp.Terminal` | Used in a public signature, not declared | A `PackageReference` in the Tools csproj | T3 | RR-gitrepo-04 |
| ganda to `TimeWarp.Nuru.DevCli` for the version check | ganda uses `RepoCheckVersionService` from Tools | ganda uses the DevCli check, and the service is deleted here | T16, T17 | RR-gitrepo-11 |
| E16, dev CLI to `TimeWarp.Nuru.DevCli` | The release pipeline is a local copy | DevCli owns the pipeline | T34, T35 | RR-build-06 |

How ganda references the DevCli check was not examined. T16 settles that.

## Changes inside the projects

| Area | Proposed | Task |
|------|----------|------|
| Tools builders | Execution methods, timeout, and standard input are written once, in a shared base class if the test in T19 confirms it | T19 |
| Tools entry points | `DotNet`, `Gh`, and `Fzf` each have a general way to pass any argument, so typed members are needed only for commands in use | T12, T13, T14 |
| Core launch paths | One cancellation rule for all three. One function decides which executable a name means | T4, T25 |
| JSON-RPC | Each frame is parsed once, and the client owns its own requests | T24, T25 |
| Repository services | `RepoCleanService` and `NuGetPackageService` stay in Tools. `RepoCheckVersionService` goes | T3, T17, T18 |

## What depends on the owner

| Question | If you choose the change | If you keep what is there |
|----------|----------------------|-------|
| Q1 | `native/` shrinks to `Tail`, `PathResolver`, and one-file search and replace | `native/` keeps its shape, and T28 fixes the defects |
| Q2 | Tools ships only members with a caller in the org, plus the general entries. The rule goes into the Design regions | Today's gh surface stays, and T29 fixes it |
| Q4 | The Ramani machine moves from the tests into `core/`. E3 already exists, so no edge is added | The completion rules stay in the two runners, and T30 fixes them there |

## Checks for the rules

| Rule | Check | State |
|------|-------|-------|
| A public type from another package needs a declared reference | `PackageConformance.Check` test | proposed, part of T3 |
| A path written in a file exists with the same letter case | `ganda repo audit` check | proposed, T32 |
| A published DLL is a Release build | verify step in `TimeWarp.Nuru.DevCli` | proposed, T33 |
| Builder arguments are accepted by the pinned SDK | smoke test | proposed, T22 |
| Examples in the documents compile | test with the analyzer on | proposed, T31 |

Rules I1 to I3 in [architecture.md](architecture.md#intended-constraints) hold today, so a check for them is not a task. The test from T3
could cover them later.

Status: complete
