## Goal (implementer restatement)

Let a failed dev build or test finish its reporting
- **RR-build-02:** A failed `dev build` or `dev test` exits before its telemetry and its failure banner. Set `Environment.ExitCode = 1` and return, as `verify-samples-command.cs` and `workflow-command.cs` do.
- **RR-build-03:** Delete the four sections at `.editorconfig:306-327`. Correcting their case would relax rules the code already meets. Delete the RS0026 entry in `source/.editorconfig` too, or make it cover the files it is meant for.
- **RR-build-04:** Stream child output instead of printing it at the end. Use `RunAsync`, which streams to the terminal and returns the exit code. The release steps already use it. `ProcessHelpers` then has no caller and can be deleted.
- **RR-build-05:** Delete the AMURU0001 exception for DevCli files, which no longer need it. Delete the target and its comment.
- **RR-build-08:** Delete the leftover settings and code the finding lists, move the three analyzer rules to the shipped file, and use one namespace.
- Add `Environment.Exit` to `BannedSymbols.txt`.

## Session

2026-12-26. Checked task 173 decisions, T7, disposition and build findings against the claim after task 174.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T05:39:21Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session f516e5c5-41b5-435d-8f16-ce62a11e665f, max-turns 120, artifacts verdict.json — 2026-12-26T05:40:59Z

## Results

Build and test failures now return control to the workflow so it can print the failed step and flush telemetry before exiting with status 1. Build, test and sample verification stream child output. The CLI uses one namespace, and the build now bans Environment.Exit. Removed unused settings and the DevCli analyzer exception, and moved the three released analyzer rules into the shipped ledger.

### How to validate

- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs` passed all 24 tests. The test route has no files parameter.
- Smoke — Ran `./bin/dev workflow --mode pr` in a temporary fixture with a solution, sample and test runner. Put a dotnet stub first on PATH that prints a marker, sleeps one second, writes stderr and exits 7 for build on one run and run on the other. Pointed OTLP HTTP/protobuf at a local receiver.
- Expect — Both runs streamed the marker one second before stderr, printed Pipeline FAILED for the correct step, exported traces and metrics and exited 1. Standalone build also exited 1 on child status 7. No dedicated handler tests were found.
- `ganda repo audit --fix` passed 44 checks with zero failures and one informational warning for live task 179. Revalidated CLI installation, build, analyzer tests and both failure scenarios with the updated package pins.

### Review disposition

- Round 1, effort 2, roster `general` (reviewer-claude, claude-opus-5-6), reviewed c94214a86c7b9cd94f2ef121bf4754461751a326.
- Findings: 0 bug, 0 suggestion, 0 nit. Disposition: `clean`. The goal restatement matches the task.
- The recorded gates do not include a full `dev test` run. Pull request CI runs the whole suite through `dev workflow` before merge.
- Files: `review/review-framework.md`, `review/round-1/`.

## Review

- Round 1: Done
