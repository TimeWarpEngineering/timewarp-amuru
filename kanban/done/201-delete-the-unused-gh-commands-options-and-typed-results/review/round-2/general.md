# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 6912c0b174286271d142ff15b3266f479c51b1d0..adfbdfc290f345c5e1f931c0b87dc5d0a6b04bce
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: source/timewarp-amuru-tools/gh-commands/gh.command-builder.cs:243

Opportunity. ListRunsAsync cleared the caller's WithJson fields and WithJq expression, so RR-ghfzf-06 was not closed. Fixed: CaptureWithJsonAsync makes a shallow copy, gives the copy its own JSON field list and a null jq expression, and captures from the copy. The caller's builder is not written to. UseJsonFields is deleted and both Design regions describe the new behavior. Recurrence: gh.typed-results.cs asserts that ToArguments() is the same before and after ListRunsAsync().

### M2 — Severity: suggestion — Status: fixed

- Location: source/timewarp-amuru-tools/gh-commands/gh.cs:6

Opportunity. Nine gh options without an org caller contradicted the new Design rule. Fixed: GhApiBuilder.WithField and WithHeader, GhAuthTokenBuilder.WithUser, GhIssueListBuilder.WithState and WithSearch, GhPrCreateBuilder.WithLabel, GhPrMergeBuilder.WithBody, GhRunDownloadBuilder.WithPattern and GhRunListBuilder.WithUser are deleted with their fields and test lines. Each has a *REMOVED* line that matches PublicAPI.Shipped.txt. A repeat search of the org's master and main checkouts found no gh call to any of them.

### M3 — Severity: nit — Status: fixed

- Location: source/timewarp-amuru-tools/gh-commands/gh.release.cs:2

Opportunity. The Purpose line was garbled. Fixed: it now reads 'Entry point for the `gh release create` builder. Task 152.'

## Reviewer notes

Reviewed the fix delta 6912c0b1..adfbdfc2: 12 product, API baseline and test files, plus the updated work.md record.

Typed capture: the shallow copy shares the extra-argument and verb lists with the original, but capture only reads them. The JSON list is replaced on the copy, not changed in place. Command options, repo, limit and verb filters carry over, and the span still opens through the same execution path. The existing mock still pins the exact arguments sent to gh, and the new assertion covers the caller's builder.

Deletions: the nine options are gone with their backing fields and argument lines, and the order of the remaining flags is unchanged. The remaining same-named calls in the org are on other builders: PR creation in heroicons, issue commands in ganda, a route builder in nuru, and fzf. No docs or skill text in this repo mentions a removed option.

Public API: every *REMOVED* line in PublicAPI.Unshipped.txt exists in PublicAPI.Shipped.txt, with no duplicates.

Tests: the removed assertions cover only deleted API, so no check was weakened.

Restatement: it matches the task. The implementer recorded under Spec corrections that RR-ghfzf-06 also applied to the kept ListRunsAsync, so there is no misread to record.

Recorded gates: the build, the two affected test files and the audit are recorded as passing on the fix pass. A full suite run is not recorded and is left to CI.

Conclusion: M1, M2 and M3 are fixed, with no new findings.
