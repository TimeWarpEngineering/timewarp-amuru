# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 6912c0b174286271d142ff15b3266f479c51b1d0..adfbdfc290f345c5e1f931c0b87dc5d0a6b04bce
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 2 | 0 |
| nit | 0 | 1 | 0 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: source/timewarp-amuru-tools/gh-commands/gh.command-builder.cs:243

Opportunity. ListRunsAsync cleared the caller's WithJson fields and WithJq expression, so RR-ghfzf-06 was not closed. Fixed: CaptureWithJsonAsync makes a shallow copy, gives the copy its own JSON field list and a null jq expression, and captures from the copy. The caller's builder is not written to. UseJsonFields is deleted and both Design regions describe the new behavior. Recurrence: gh.typed-results.cs asserts that ToArguments() is the same before and after ListRunsAsync().

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: source/timewarp-amuru-tools/gh-commands/gh.cs:6

Opportunity. Nine gh options without an org caller contradicted the new Design rule. Fixed: GhApiBuilder.WithField and WithHeader, GhAuthTokenBuilder.WithUser, GhIssueListBuilder.WithState and WithSearch, GhPrCreateBuilder.WithLabel, GhPrMergeBuilder.WithBody, GhRunDownloadBuilder.WithPattern and GhRunListBuilder.WithUser are deleted with their fields and test lines. Each has a *REMOVED* line that matches PublicAPI.Shipped.txt. A repeat search of the org's master and main checkouts found no gh call to any of them.

### M3 — Severity: nit — Status: fixed

- Axis: general
- Location: source/timewarp-amuru-tools/gh-commands/gh.release.cs:2

Opportunity. The Purpose line was garbled. Fixed: it now reads 'Entry point for the `gh release create` builder. Task 152.'

## Reviewer summary

Round 2 reviewed the fix pass (6912c0b1..adfbdfc2). All three earlier findings are fixed, there are no new ones, and the disposition is clean.

- M1: `ListRunsAsync` now runs on a shallow copy of the builder with its own JSON field list and no jq expression, so the caller's settings survive. `UseJsonFields` is gone, and a new test assertion checks that `ToArguments()` is the same before and after the call.
- M2: the nine gh options without a caller are deleted, along with their test lines. Each has a `*REMOVED*` line that matches the Shipped file. My repeat search of the org's master and main checkouts found no gh call to any of them.
- M3: the Purpose line in `gh.release.cs` now reads correctly.

I ran no build, tests or audit. The implementer's record shows that the build, the arguments and typed-results tests, and the audit passed after the fix. The telemetry and analyzer tests are recorded as passing but not marked as rerun. The fix did not touch those tests or the analyzer. No full `./bin/dev test` run is recorded, so CI has to cover that.

I added the review disposition to `## Results` in `work.md` and left it unstaged for the host.
