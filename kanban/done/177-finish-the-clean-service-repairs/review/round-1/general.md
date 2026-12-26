# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 32f277615c5e99e315fb6f84d560a9d6883d4503..f36fd16bb8c91a40375993772ea6a5199540b8d8
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: source/timewarp-amuru-tools/repo/guarded-deletion.cs:57

Violation. A listed folder that is already gone now aborts the whole clean. TryDeletePathAsync calls IsReparsePoint(path) before its try block, and IsReparsePoint ends in File.GetAttributes, which throws DirectoryNotFoundException or FileNotFoundException for a missing path. DeleteDirectoriesAsync has no catch, so the exception leaves CleanAsync. Before this change the directory loop reached Directory.Delete inside a try, and the missing folder was only a warning. Trigger (produced): another build or clean removes a folder between the listing and the delete. A second, deterministic trigger is a bin folder nested under an obj folder: CleanAsync builds both lists first, the obj pass deletes the parent, and the bin pass then throws. A search of this machine's worktrees found no such nested folder today. Impact: the remaining bin folders, the root bin and the local feed are not cleaned, and dev clean fails. Check: a throwaway runfile calling File.GetAttributes on a missing path, run to confirm the exception type, printed System.IO.DirectoryNotFoundException. Fix: move the reparse and tracked-path checks inside the existing try so the IOException and UnauthorizedAccessException handlers cover them. Recurrence: a RepoCleanService test with an untracked project/obj/x/bin folder that expects CleanAsync to finish and still clean a later candidate.

### M2 — Severity: suggestion — Status: open

- Location: kanban/in-progress/177-finish-the-clean-service-repairs/work.md:26

Opportunity. The recorded results do not cover the aggregate test run. Results lists three single-file test runs and no ./bin/dev test. Trigger (produced): tests/timewarp-amuru/multi-file-runners compiles every file under single-file-tests into one Release program with JARIBU_MULTI. This change adds a new test file there, plus two #:include lines that pull guarded-deletion.cs and local-feed-cleaner.cs into that program. Impact: a compile or ordering problem that exists only in the aggregate would first appear in CI. Fix: run ./bin/dev test after the M1 fix and record the command and its result under How to validate. Recurrence: none needed beyond the recorded gate, because CI runs the same suite.

### M3 — Severity: nit — Status: open

- Location: tests/timewarp-amuru/single-file-tests/repo-services/package-conformance.cs:9

Opportunity. The name PackageConformance.Check now means two things. In TimeWarp.Ramani.Packages it is a public API that checks observed edges against a package model. Here it is a hand-written test class and method that compares public signatures with the csproj. Trigger (produced): the task and the task 173 review ask for a PackageConformance.Check test, and tw-review-standards uses that name for the Ramani API. Impact: a reader cannot tell whether the Ramani check was meant and skipped. The hand-written check does meet the acceptance text, so do not replace it. Fix: add one or two sentences to the Design region saying that this is not Ramani's PackageConformance.Check, and why: that API judges edges against a declared package model, while this test finds public types from undeclared packages. Recurrence: the Design region is the lasting record.

## Reviewer notes

Reviewed the full diff of f36fd16 against its merge base, the surrounding service, dev CLI and test wiring, the task, its restatement, and the task 173 decisions, disposition and boundary findings.

RR-gitrepo-02 is met: the obj test now runs in a temporary repository. RR-gitrepo-04 is met: the Tools csproj declares TimeWarp.Terminal. RR-gitrepo-12 is met: the method is gone from the class and interface, the public API file records both removals, and the dev CLI has its own LocalFeedCleaner, which also refuses a linked artifacts folder. RR-gitrepo-14 is met in structure: there is one delete method and one git ls-files -z call per CleanAsync, and a failed read stops deletion. The tracked set holds every ancestor of each tracked file and is built from the same root as the candidates, so the lookup agrees with the old per-path git call. It ignores letter case, which can only make it keep more.

Routing directories through the shared method lost the old handling of a missing folder (M1).

The conformance test reads public and protected signatures from Roslyn metadata and matches them to NuGet compile assets. By reading, it covers base types, interfaces, generics, constraints, nested types and accessors. The recorded negative run shows that it fails when the Terminal reference is removed. Its name collides with a Ramani API (M3).

The analyzer test edit is formatting only, and no check was weakened. The recorded gates cover the build, the changed single files and the audit, but not the aggregate suite (M2).
