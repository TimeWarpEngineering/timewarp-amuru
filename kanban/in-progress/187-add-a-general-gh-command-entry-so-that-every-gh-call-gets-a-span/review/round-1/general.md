# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 6cf42d690fb2b56dfd13697b6d9246e051ba821f..495f93ad161f47c042e1ac93747cd44178d64727
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: source/timewarp-amuru-tools/gh-commands/gh.pr.cs:14

Opportunity. The RR-ghfzf-14 leftover in the five gh group classes was replaced by something larger, not deleted. Trigger (produced): GhPrCommand, GhRunCommand, GhAuthCommand, GhIssueCommand and GhReleaseCommand each had one Verb field that always held the same word. Each now has two to four instance fields that always hold the same words, a static shared instance and a private constructor. Impact: more code for the same fixed fact, and no source comment says why the strings are instance fields. The CA1822 reason is only in work.md, so the next editor is likely to turn them into constants and break the build. Fix: keep one field per class, `private readonly string Verb = "pr";`, with a parameterless internal constructor. Restore `$"{Verb} view"` in the methods and `Gh.Pr() => new()`, and delete the Shared* instances and the per-command fields. Reading Verb is instance access, so CA1822 should stay quiet. Add one Design bullet saying the field is an instance field because CA1822 rejects methods that use only constants. Do the same in gh.run.cs, gh.auth.cs, gh.issue.cs and gh.release.cs. Recurrence: the Design bullet; the existing gh.arguments.cs tests cover the argument lists.

### M2 — Severity: suggestion — Status: open

- Location: readme.md:353

Opportunity, documentation drift. The root readme's GitHub CLI Spans section does not match the code after this change. Trigger (produced): a reader who needs `gh run view` or `gh pr list` finds only the typed builders in the table at readme.md:353-360, so they fall back to `Shell.Builder("gh")` and get no span, which is the problem this task fixes. readme.md:364 also says `gh.repo` is present when `WithRepo` is set, but it now holds only the final owner/repo and is omitted when the value cannot be reduced to that. Only gh.md was updated. Fix: add a `Gh.Command("run", "view")` row or sentence for commands without a typed builder, saying that only fixed command words go in `Command` and that flags and values go through `WithArgument`. Correct the `gh.repo` description on line 364 to match gh.md. Recurrence: none needed beyond this edit; task 203 already plans to compile the documentation examples.

## Reviewer notes

Reviewed the full source and test diff, the surrounding gh builder and telemetry code, the public API file, the analyzer table test, the readme and gh.md, and the RR-ghfzf-07, 12 and 14 notes from task 173.

Correctness: `Gh.Command` rejects empty input, flags, numbers, spaces, slashes and underscores, so gh tokens and URLs cannot enter the span name. The new sealed builder inherits all four span-wrapped execution methods and adds no arguments of its own. `RepositorySlug` was traced by reading for user-info URLs, query and fragment tokens, scheme-less host/owner/repo values, SSH remotes and malformed authorities. In each case it gives a clean owner/repo pair or no tag. The value passed to gh is unchanged. Tagging only the last two segments is one of the two fixes the task allows.

Tests: the new cases cover the general entry, rejected words and a URL holding a token. The table test exempts `Gh.Command` with a stated reason, as it does for `DotNet.Builder`. The span filter was narrowed to direct children, also with a stated reason. I do not consider either a weakened check.

Public API: both new members are listed in the Unshipped file.

Constraint: `gh.elapsed_ms` was kept and the reason recorded.

Record: the implementer recorded the build, the telemetry and table tests, and the audit. The telemetry tests touch all five refactored groups. A run of gh.arguments.cs is not recorded; the command strings were checked by reading only.

Conclusion: no bugs. Two suggestions are open: simplify the group classes (M1) and bring the root readme up to date (M2).
