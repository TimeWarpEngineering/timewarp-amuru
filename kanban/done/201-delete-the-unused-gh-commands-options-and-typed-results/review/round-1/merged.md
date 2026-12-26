# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 6031a3c602fcd84ea7cf2df3e9049fc3f27830fa..6912c0b174286271d142ff15b3266f479c51b1d0
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 2 | 0 | 0 |
| nit | 1 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: source/timewarp-amuru-tools/gh-commands/gh.run.list.cs:64

Opportunity. RR-ghfzf-06 is not closed, although the task's Constraints say this change closes it. The task assumed the defect was only in deleted methods, but RR-ghfzf-06 also names gh.run.list.cs and ListRunsAsync, which is correctly kept because nuru calls it. ListRunsAsync still calls UseJsonFields, which clears the builder's JsonFields and JqExpression. Trigger: call ListRunsAsync() on a builder that has WithJson/WithJq, then call CaptureAsync() or ToArguments() on the same builder; the caller's fields and jq expression are gone. That runtime trigger is constructed: nuru's CiRunLookup uses a fresh builder once. The finding is open because the task explicitly includes closing RR-ghfzf-06, and its accepted disposition waives the fix only if the typed methods are deleted. Impact: executing a command changes what the next run sends, and the review record would mark a live defect as closed. Fix: build the typed argument list without changing the builder's fields (for example a local JSON-field override used only for that execution), then remove UseJsonFields, which has no other caller. Update the Design region to match. Recurrence: a test in gh.typed-results.cs that ToArguments() is the same before and after ListRunsAsync().

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: source/timewarp-amuru-tools/gh-commands/gh.cs:6

Opportunity. The new Design rule says every public member needs a caller in the org, but nine verb-specific gh options that survive have none. They are GhApiBuilder.WithField and WithHeader, GhAuthTokenBuilder.WithUser, GhIssueListBuilder.WithState and WithSearch, GhPrCreateBuilder.WithLabel, GhPrMergeBuilder.WithBody, GhRunDownloadBuilder.WithPattern, and GhRunListBuilder.WithUser. Evidence: a ripgrep over the org's master and main checkouts, plus this repo's tools, samples and source, found no gh call to any of them; only tests/ in this repo uses them. The option list in RR-ghfzf-10 is introduced with 'include', so it is not complete, and task 173 decision 2 applies the rule to every public member. Impact: the entry file states a rule its own surface breaks, and task 193 would spend work on options nobody calls. Fix: search again, then delete these options with their test lines and add *REMOVED* lines to PublicAPI.Unshipped.txt; WithArgument still reaches each flag. If any should stay, record which and why in the Design region. The shared base plumbing (WithTimeout, WithZeroExitCodeValidation and similar) is not part of this finding. Recurrence: no check enforces the caller rule today; the Design region is the only place it is stated.

### M3 — Severity: nit — Status: open

- Axis: general
- Location: source/timewarp-amuru-tools/gh-commands/gh.release.cs:2

Opportunity. The edited Purpose line is garbled: 'Entry point for `gh release` builder for create.' Trigger: anyone reading the file's Purpose region. Impact: readability only. Fix: write 'Entry point for the `gh release create` builder. Task 152.' Recurrence: none needed; this is a one-off wording slip.

## Reviewer summary

Round 1 reviewed commit 6912c0b1 against the task spec, the implementer's restatement, and the task 173 decisions and findings.

The listed deletions are complete. `Pr().Checks`, `Release().List`, `ViewPullRequestAsync`, `GetStatusAsync`, their public types, every option RR-ghfzf-10 names, and the two analyzer rows are gone. My search of the org's master and main checkouts found no caller left broken. Nuru's shared release lookup does call `ListRunsAsync`, so keeping it is right. All 103 new `*REMOVED*` lines match the Shipped file. The restatement matches the task, so there is no misread to record.

Three findings are open:
- M1: `ListRunsAsync` stays, so half of RR-ghfzf-06 is still in the code, although the task says this change closes it.
- M2: nine gh options that survive also have no org caller, which contradicts the Design rule this change adds to `gh.cs`.
- M3: the Purpose line in `gh.release.cs` is garbled.

I ran no build, tests or audit. The implementer's record lists a clean build, five passing test files covering the change, and a passing audit. It does not list a full `./bin/dev test` run, so CI has to cover that.

## Reviewer detail

fix pass needed for open findings M1, M2, M3
