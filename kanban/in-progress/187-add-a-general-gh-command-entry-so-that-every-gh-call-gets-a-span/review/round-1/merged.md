# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 6cf42d690fb2b56dfd13697b6d9246e051ba821f..495f93ad161f47c042e1ac93747cd44178d64727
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
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: source/timewarp-amuru-tools/gh-commands/gh.pr.cs:14

Opportunity. The RR-ghfzf-14 leftover in the five gh group classes was replaced by something larger, not deleted. Trigger (produced): GhPrCommand, GhRunCommand, GhAuthCommand, GhIssueCommand and GhReleaseCommand each had one Verb field that always held the same word. Each now has two to four instance fields that always hold the same words, a static shared instance and a private constructor. Impact: more code for the same fixed fact, and no source comment says why the strings are instance fields. The CA1822 reason is only in work.md, so the next editor is likely to turn them into constants and break the build. Fix: keep one field per class, `private readonly string Verb = "pr";`, with a parameterless internal constructor. Restore `$"{Verb} view"` in the methods and `Gh.Pr() => new()`, and delete the Shared* instances and the per-command fields. Reading Verb is instance access, so CA1822 should stay quiet. Add one Design bullet saying the field is an instance field because CA1822 rejects methods that use only constants. Do the same in gh.run.cs, gh.auth.cs, gh.issue.cs and gh.release.cs. Recurrence: the Design bullet; the existing gh.arguments.cs tests cover the argument lists.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: readme.md:353

Opportunity, documentation drift. The root readme's GitHub CLI Spans section does not match the code after this change. Trigger (produced): a reader who needs `gh run view` or `gh pr list` finds only the typed builders in the table at readme.md:353-360, so they fall back to `Shell.Builder("gh")` and get no span, which is the problem this task fixes. readme.md:364 also says `gh.repo` is present when `WithRepo` is set, but it now holds only the final owner/repo and is omitted when the value cannot be reduced to that. Only gh.md was updated. Fix: add a `Gh.Command("run", "view")` row or sentence for commands without a typed builder, saying that only fixed command words go in `Command` and that flags and values go through `WithArgument`. Correct the `gh.repo` description on line 364 to match gh.md. Recurrence: none needed beyond this edit; task 203 already plans to compile the documentation examples.

## Reviewer summary

Round 1 reviewed 495f93ad against task 187 and the T14 review notes in task 173. I found no bugs and left two suggestions open.

The core change is right. `Gh.Command(...)` accepts only lowercase command words, so flags, numbers, URLs and gh tokens are rejected before they can reach the span name. Everything passed through `WithArgument` stays untagged. `gh.repo` now carries only a clean final owner/repo pair, and is omitted when the value cannot be reduced to one. `gh.elapsed_ms` was kept because the implementer could not reach the saved SigNoz queries, which the task allows. The goal restatement matches the task, so there is no misread to record.

Open suggestions:
- M1: the leftover `Verb` field in the five gh group classes was not deleted. It was replaced by more fixed string fields plus a shared instance and private constructor per class, and the source does not say why.
- M2: the root readme does not mention `Gh.Command`, and its description of `gh.repo` is out of date.

I ran no build, tests or audit; I read the code and the recorded results. The record shows a clean build, 14 telemetry tests, 7 table tests and a passing audit. It does not list a run of `gh.arguments.cs`, which checks the argument lists of the refactored groups. I checked those command strings by reading, and CI should cover them.

The branch is behind local master, but a trial merge showed no conflicts. I added a review note to the Results in `work.md` and left it unstaged.

## Reviewer detail

fix pass needed for open findings M1, M2
