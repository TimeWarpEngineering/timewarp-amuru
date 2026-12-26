# Split the shell builder analyzer tests so that master builds again

## Description

Master CI is red. Tasks 166 and 184 each added tests to `tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs`. Each was under the limit on its own, and together they make 503 lines. The limit is 500 (TWA0038), so the test build fails for every branch that has both.

## Checklist

- [x] Move the tests of the git helpers (`GitWithHelper_…`, `GitHelperShapes_…`, `GitOtherOperations_…`, `GitNearHelperShapes_…`, `GitIncompleteArguments_…`) into a test file of their own beside it, with its own Purpose region
- [x] Share the test helpers both files need. Do not copy them
- [x] The same tests run as before, by name and number
- [x] Done when `dev test` passes and neither file is close to the limit

## Constraints

- Move only. Do not change what a test checks, raise the limit or add a baseline entry.
- Other cards wait for this, so make no other edits.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Resume note

2026-12-26

```text
Master is green again because tasks 177 and 196 shortened comments in shell-builder-analyzer.cs, so this branch conflicts there. Fetch and merge origin/master first. Keep the split of this card and carry over what master changed in the tests that moved. Check that the same tests exist by name and number as on origin/master. Commit and push. Earlier review findings are fixed. Make no other edits.
```
