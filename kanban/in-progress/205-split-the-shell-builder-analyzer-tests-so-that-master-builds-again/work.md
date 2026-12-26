## Session
- Resumed on 2026-12-26. Merged origin/master at be3c54a7 into the task branch and kept its GhSubVerbLaterInTheLine wording. The Git cases already matched master.
- Fix pass 3 merged origin/master at 9cc4dd266 into the task branch and applied its single-line CSharpCompilation.Create call in the shared helper. Both standalone files stayed unchanged.

- Implementation on 2026-12-26 in the task 205 claim.
- Fix pass 2 resolved the conflict with master at 8ac4309 by keeping its shorter Design comments beside the corresponding tests. Both standalone runs and the build passed again.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T06:02:09Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session e1eee56a-e596-4a96-9ead-2798b816d356, max-turns 120, artifacts verdict.json — 2026-12-26T06:04:22Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T06:07:22Z
- Conflict: ci found origin/master (121717630) conflicting in tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs; implement merges that commit and resolves (try 1 of 2) — 2026-12-26T06:05:25Z
- Implement oracle: implement-fix-3 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T06:14:49Z
- Conflict: ci found origin/master (9cc4dd266) conflicting in tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs; implement merges that commit and resolves (try 2 of 2) — 2026-12-26T06:11:41Z
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T06:20:15Z

## Goal (implementer restatement)

- Split the shell builder analyzer tests so that master builds again
- Move the tests of the git helpers (`GitWithHelper_…`, `GitHelperShapes_…`, `GitOtherOperations_…`, `GitNearHelperShapes_…`, `GitIncompleteArguments_…`) into a test file of their own beside it, with its own Purpose region
- Share the test helpers both files need. Do not copy them
- The same tests run as before, by name and number
- Done when `dev test` passes and neither file is close to the limit
- Move only. Do not change what a test checks, raise the limit or add a baseline entry.
- Other cards wait for this, so make no other edits.

- Fetch and merge origin/master first. Keep the split of this card and carry over what master changed in the tests that moved.
- Check that the same tests exist by name and number as on origin/master. Commit and push. Earlier review findings are fixed. Make no other edits.

## Results

Moved the five Git helper tests into their own runfile. Both runfiles share one partial Diagnostics_Given_ class, one registration and the same Roslyn helpers. The files now have 274, 156 and 98 lines, below the 500-line limit. All 24 test names and bodies match origin/master at be3c54a7.

### How to validate

Smoke the two standalone files in sequence. Expect 19 general tests and 5 Git tests to pass. CI runs the full aggregate suite with the shared registration.

- `./bin/dev build` passed with no warnings or errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs` passed 19/19.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.git.cs` passed 5/5.
- `shell-builder-analyzer.shared.cs` has no standalone entry point. Both runs compiled it and CI includes it in the aggregate.
- `ganda repo audit --fix` passed with 44 checks passing, zero failures and one advisory about task 195 in another live walk.

### Review disposition

- Round 1, effort 2, roster `general`, reviewed at b5a09940d694f2f867b705a9a367ccd6933e566d.
- Findings: 0 bug, 0 suggestion, 0 nit. Disposition: `clean`.
- One targeted check: a scratch runfile outside the repository compiled one shared file through the glob and two `#:include` lines, as the aggregate runner does. It built, and the module initializer ran once.
- The review did not run the aggregate suite. The pull request CI is its first full run with the split.
- Round 2, roster `general`, reviewed the master merge (571a98b) at 191092bc1e1ca4e102ef784d3f5211b15b218978. Findings: 0 bug, 0 suggestion, 0 nit. Disposition: `clean`. No targeted command was run.
- Round 2 compared the three files with master's single file at 8ac4309: the same 24 test names and test code, with master's shorter Design comments kept. Pull request CI was still pending.
- Round 3, roster `general`, reviewed the second master merge (6eee2fe) at 6cc32c02da6a5153f465caec338e751816d83fd0. Findings: 0 bug, 0 suggestion, 0 nit. Disposition: `clean`. No targeted command was run.
- Round 3 compared the three files with master's single file at 9cc4dd2: the same 24 test names and test code. The merge changed one call in the shared helper to master's single-line form.
- Pull request CI run 51907214269 passed on 350c2fd, before this merge. Its aggregate suite passed 1125 tests, 24 of them in `Diagnostics_Given_`. CI on 6eee2fe was still pending.
- Merge conflict seen in round 3: origin/master at f427e86 (task 196) reworded the `GhSubVerbLaterInTheLine` Design comment in `shell-builder-analyzer.cs`. Resolved by 4bf6019, which keeps the split and master's wording.
- Round 4, roster `general`, reviewed the third master merge (4bf6019) at 86d49429e93e259cea00be1875c13ccc91cacb15. Findings: 0 bug, 0 suggestion, 0 nit. Disposition: `clean`. No build or test command was run.
- Round 4 compared each test method with master's single file at a3ebd4d: the same 24 names (19 general, 5 Git) and identical bodies. GitHub reports pull request 180 as mergeable. CI run 51908420010 on 4bf6019 was still pending.
- Files: `review/review-framework.md`, `review/round-1/`, `review/round-2/`, `review/round-3/`, `review/round-4/`.

## Review

- Round 1: Done
- Round 2: Done
- Round 3: Done
- Round 4: Done
## Parked

2026-12-26 at ci: The task branch still conflicts with origin/master (daab05b0f) in tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs, and the ci-fix budget is spent. Merge origin/master into the branch, resolve, and run ganda task work again.

No failing command output.
