## Session

- Implementation on 2026-12-26 in the task 205 claim.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T06:02:09Z

## Goal (implementer restatement)

- Split the shell builder analyzer tests so that master builds again
- Move the tests of the git helpers (`GitWithHelper_…`, `GitHelperShapes_…`, `GitOtherOperations_…`, `GitNearHelperShapes_…`, `GitIncompleteArguments_…`) into a test file of their own beside it, with its own Purpose region
- Share the test helpers both files need. Do not copy them
- The same tests run as before, by name and number
- Done when `dev test` passes and neither file is close to the limit
- Move only. Do not change what a test checks, raise the limit or add a baseline entry.
- Other cards wait for this, so make no other edits.

## Results

Moved the five Git helper tests into their own runfile. Both runfiles share one partial Diagnostics_Given_ class, one registration and the same Roslyn helpers. The files now have 280, 158 and 102 lines, below the 500-line limit. A source comparison confirmed all 24 test names and bodies are unchanged.

### How to validate

Smoke the two standalone files in sequence. Expect 19 general tests and 5 Git tests to pass. CI runs the full aggregate suite with the shared registration.

- `./bin/dev build` passed with no warnings or errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs` passed 19/19.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.git.cs` passed 5/5.
- `shell-builder-analyzer.shared.cs` has no standalone entry point. Both runs compiled it and CI includes it in the aggregate.
- `ganda repo audit --fix` passed 44 checks with zero failures and one warning about the live task 196 kitchen.
