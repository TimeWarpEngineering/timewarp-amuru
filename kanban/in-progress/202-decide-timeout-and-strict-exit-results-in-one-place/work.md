## Goal (implementer restatement)

Decide timeout and strict-exit results in one place
Two code paths decide how a command ends, and they can disagree about a timeout or a strict exit code. A tested state machine for this exists, but only in the tests.
- **RR-core-11:** Benchmark `CaptureAsync` on `true` with the completion machine driving it and without. Record both numbers.
- If the machine costs no measurable time per command, move it into `core/`, add the abandoned-stream signal and the drain deadline it lacks, let both runners feed it, and delete the flags and catch filters it replaces. That closes RR-core-05, RR-core-06 and RR-core-14.
- If it does cost time, leave it in the tests and fix the three on their own. RR-core-05: read `command.Validation` in `ThrowIfStrictNonZero`. RR-core-06: decide in the catch with a local flag. RR-core-14: carry the limit and the grace period as one value.
- Record the numbers and the choice in `work.md` and in the Design region.
- Steven's decision: benchmark first, then decide on the result.

## Session

2026-12-26 — Read the decisions, T30 and RR-core-11 in task 173 and checked both runners against the review.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T07:56:05Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session f8ce4a40-05ce-4c1b-b326-9ef77cbe0644, max-turns 80, artifacts verdict.json — 2026-12-26T07:59:26Z

## Benchmark and choice

Before editing core, I used a temporary Release runfile on Linux with .NET SDK 11.0.101. Both paths reused a built `Shell.Builder("true").Build()` and awaited sequential `CaptureAsync()` calls. The machine path started a fresh test machine and context with a host token before each capture, sent `ChildExited` with the real code, used the machine's recorded output and canceled and disposed the host. Both paths checked exit zero. This measured the existing machine around the real capture, including its output bookkeeping, without replacing core first.

The first 20 pairs of 300 calls showed wide variation between batches. To reduce drift I alternated which path went first in pairs of five calls per path, discarded 101 warmup pairs and measured 1,900 pairs (9,500 commands per path). Stopwatch means were 1,015.95 µs per command without the machine and 1,049.22 µs with it. The mean increase was 33.27 µs (paired standard error 13.47 µs). The median paired increase was 13.35 µs, with the machine slower in 1,050 pairs. The cost was measurable, so the machine stays in tests and the no-cost checklist branch does not apply.

## Results

A pipeline now uses the final command's validation when recovering an exit during grace. TTY runs record a timeout only when the grace deadline cancels the wait, so a later timer tick cannot overwrite a successful wait. The timeout limit and grace travel together from the options snapshot through pipeline selection and execution. The shortest limit wins and equal limits use the shorter grace.

Review round 1 (effort 1, general) left two suggestions open: M2 corrects the pipeline validation sentence in the command execution reference, and M3 records the sibling timeout test files. It recorded one nit as wontfix: M1, a TTY run with zero grace can report 130 instead of 124. No org repo uses that setup. The final disposition waits for the next round.

### How to validate

- Smoke — run the timeout modes file below on a host that delivers SIGINT.
- Expect — a strict upstream stage with a default final stage returns exit 7 during grace. A strict final stage throws for 7. TTY keeps a graceful exit code and reports 124 for a forced kill.
- `./bin/dev build` passed with zero warnings and errors after resolving a name collision and type-stem diagnostics.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.with-timeout.modes.cs` passed all 15 tests.
- `ganda repo audit --fix` passed all 45 checks with zero warnings.

## Review

- Round 1: Blocked — open M2, M3
