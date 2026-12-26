# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 32f277615c5e99e315fb6f84d560a9d6883d4503..f36fd16bb8c91a40375993772ea6a5199540b8d8
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 1 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: source/timewarp-amuru-tools/repo/guarded-deletion.cs:57

Violation. A listed folder that is already gone now aborts the whole clean. TryDeletePathAsync calls IsReparsePoint(path) before its try block, and IsReparsePoint ends in File.GetAttributes, which throws DirectoryNotFoundException or FileNotFoundException for a missing path. DeleteDirectoriesAsync has no catch, so the exception leaves CleanAsync. Before this change the directory loop reached Directory.Delete inside a try, and the missing folder was only a warning. Trigger (produced): another build or clean removes a folder between the listing and the delete. A second, deterministic trigger is a bin folder nested under an obj folder: CleanAsync builds both lists first, the obj pass deletes the parent, and the bin pass then throws. A search of this machine's worktrees found no such nested folder today. Impact: the remaining bin folders, the root bin and the local feed are not cleaned, and dev clean fails. Check: a throwaway runfile calling File.GetAttributes on a missing path, run to confirm the exception type, printed System.IO.DirectoryNotFoundException. Fix: move the reparse and tracked-path checks inside the existing try so the IOException and UnauthorizedAccessException handlers cover them. Recurrence: a RepoCleanService test with an untracked project/obj/x/bin folder that expects CleanAsync to finish and still clean a later candidate.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: kanban/in-progress/177-finish-the-clean-service-repairs/work.md:26

Opportunity. The recorded results do not cover the aggregate test run. Results lists three single-file test runs and no ./bin/dev test. Trigger (produced): tests/timewarp-amuru/multi-file-runners compiles every file under single-file-tests into one Release program with JARIBU_MULTI. This change adds a new test file there, plus two #:include lines that pull guarded-deletion.cs and local-feed-cleaner.cs into that program. Impact: a compile or ordering problem that exists only in the aggregate would first appear in CI. Fix: run ./bin/dev test after the M1 fix and record the command and its result under How to validate. Recurrence: none needed beyond the recorded gate, because CI runs the same suite.

### M3 — Severity: nit — Status: open

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/repo-services/package-conformance.cs:9

Opportunity. The name PackageConformance.Check now means two things. In TimeWarp.Ramani.Packages it is a public API that checks observed edges against a package model. Here it is a hand-written test class and method that compares public signatures with the csproj. Trigger (produced): the task and the task 173 review ask for a PackageConformance.Check test, and tw-review-standards uses that name for the Ramani API. Impact: a reader cannot tell whether the Ramani check was meant and skipped. The hand-written check does meet the acceptance text, so do not replace it. Fix: add one or two sentences to the Design region saying that this is not Ramani's PackageConformance.Check, and why: that API judges edges against a declared package model, while this test finds public types from undeclared packages. Recurrence: the Design region is the lasting record.

## Reviewer summary

Round 1 reviewed f36fd16 against task 177 and the T3 decisions in task 173. The restatement copies the task, so there is no misread. All five checklist items are present in the code, and no C# code in the other org master checkouts calls the removed CleanLocalFeedAsync.

Three findings are open. M1 (bug): the shared delete method reads path attributes outside its try block, so a folder that disappears after listing now aborts the whole clean. The old directory loop printed a warning and continued. M2 (suggestion): the record has no run of the aggregate test suite, although this change alters what that suite compiles. M3 (nit): the new conformance test has the same name as a different Ramani API, and nothing says so.

I ran no build, test suite or audit. For M1 I ran one small throwaway probe outside the repository, which confirmed that File.GetAttributes throws DirectoryNotFoundException on a missing path. I did not reproduce the failure through RepoCleanService itself. I added a short Review note to Results in work.md; no product file was changed.

## Reviewer detail

fix pass needed for open findings M1, M2, M3
