# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 6031a3c602fcd84ea7cf2df3e9049fc3f27830fa..6912c0b174286271d142ff15b3266f479c51b1d0
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: source/timewarp-amuru-tools/gh-commands/gh.run.list.cs:64

Opportunity. RR-ghfzf-06 is not closed, although the task's Constraints say this change closes it. The task assumed the defect was only in deleted methods, but RR-ghfzf-06 also names gh.run.list.cs and ListRunsAsync, which is correctly kept because nuru calls it. ListRunsAsync still calls UseJsonFields, which clears the builder's JsonFields and JqExpression. Trigger: call ListRunsAsync() on a builder that has WithJson/WithJq, then call CaptureAsync() or ToArguments() on the same builder; the caller's fields and jq expression are gone. That runtime trigger is constructed: nuru's CiRunLookup uses a fresh builder once. The finding is open because the task explicitly includes closing RR-ghfzf-06, and its accepted disposition waives the fix only if the typed methods are deleted. Impact: executing a command changes what the next run sends, and the review record would mark a live defect as closed. Fix: build the typed argument list without changing the builder's fields (for example a local JSON-field override used only for that execution), then remove UseJsonFields, which has no other caller. Update the Design region to match. Recurrence: a test in gh.typed-results.cs that ToArguments() is the same before and after ListRunsAsync().

### M2 — Severity: suggestion — Status: open

- Location: source/timewarp-amuru-tools/gh-commands/gh.cs:6

Opportunity. The new Design rule says every public member needs a caller in the org, but nine verb-specific gh options that survive have none. They are GhApiBuilder.WithField and WithHeader, GhAuthTokenBuilder.WithUser, GhIssueListBuilder.WithState and WithSearch, GhPrCreateBuilder.WithLabel, GhPrMergeBuilder.WithBody, GhRunDownloadBuilder.WithPattern, and GhRunListBuilder.WithUser. Evidence: a ripgrep over the org's master and main checkouts, plus this repo's tools, samples and source, found no gh call to any of them; only tests/ in this repo uses them. The option list in RR-ghfzf-10 is introduced with 'include', so it is not complete, and task 173 decision 2 applies the rule to every public member. Impact: the entry file states a rule its own surface breaks, and task 193 would spend work on options nobody calls. Fix: search again, then delete these options with their test lines and add *REMOVED* lines to PublicAPI.Unshipped.txt; WithArgument still reaches each flag. If any should stay, record which and why in the Design region. The shared base plumbing (WithTimeout, WithZeroExitCodeValidation and similar) is not part of this finding. Recurrence: no check enforces the caller rule today; the Design region is the only place it is stated.

### M3 — Severity: nit — Status: open

- Location: source/timewarp-amuru-tools/gh-commands/gh.release.cs:2

Opportunity. The edited Purpose line is garbled: 'Entry point for `gh release` builder for create.' Trigger: anyone reading the file's Purpose region. Impact: readability only. Fix: write 'Entry point for the `gh release create` builder. Task 152.' Recurrence: none needed; this is a one-off wording slip.

## Reviewer notes

Reviewed the full diff from the master merge base to 6912c0b1: the gh builders, typed results, JSON context, analyzer table, public API baseline, readme.md, gh.md, the four entry-file Design regions, and the changed tests.

Correctness: the argument order of the remaining flags is unchanged. GhPrMergeBuilder now has one strategy flag, so a bool replaces the string safely. The JSON context keeps the only type still deserialized. No reference to a deleted member remains outside the kanban history, the API baseline, and the 3.0.0-beta.9 release note, which is history.

Callers: searched the org's master and main checkouts for every removed method, option and type. The only name match was an unrelated MSBuild WithTarget in timewarp-build-tasks. ListRunsAsync is called by nuru's CiRunLookup, which the release gates and release guards use, so keeping it follows the task.

Public API: all 103 added *REMOVED* lines exist in PublicAPI.Shipped.txt, with no duplicates, and no line for a deleted type was missed.

Tests: the removed assertions cover only deleted API. The telemetry tests moved to Gh.Command and WithArguments and keep their span and token-privacy checks. The analyzer test now asserts that pr checks and release list are not reported. No check was weakened.

Design rule: all four entry files state it, and each names a general entry that exists.

Restatement: it matches the task, so no misread was recorded.

Recorded gates: the build, five targeted test files and the audit are recorded as passing and cover the change; a full suite run is not recorded.

Conclusion: the listed deletions are sound. The remaining gaps are the unresolved half of RR-ghfzf-06 (M1), nine uncalled options that contradict the new rule (M2), and one wording nit (M3).
