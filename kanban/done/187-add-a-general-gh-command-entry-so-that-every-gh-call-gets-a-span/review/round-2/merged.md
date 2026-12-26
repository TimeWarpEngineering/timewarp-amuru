# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 495f93ad161f47c042e1ac93747cd44178d64727..cab59388e891a819532e4b59217a12d571876c92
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
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: source/timewarp-amuru-tools/gh-commands/gh.pr.cs:18

Opportunity. The leftover Verb field in the five gh group classes had been replaced by more fixed strings, a shared instance and a private constructor per class, with no reason given in the source. Fixed in 7abe9710: gh.pr.cs, gh.run.cs, gh.auth.cs, gh.issue.cs and gh.release.cs each have one `private readonly string Verb` with its fixed word and a parameterless internal constructor. The Shared* instances and per-command fields are deleted, with no references left. A Design bullet in each file gives the CA1822 reason. The command words match the versions before this task.

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: readme.md:362

Opportunity, documentation drift. The root readme did not mention Gh.Command, and its gh.repo description was out of date. Fixed in 7abe9710: line 362 shows `Gh.Command("run", "view")` for commands without a typed builder, limits it to fixed command words, and sends flags and values through WithArgument. Line 364 says gh.repo holds only the final owner/repo and is omitted when the pair cannot be identified, which matches GhTelemetry.RepositorySlug and gh.md.

## Reviewer summary

Round 2 reviewed the fix pass at cab59388. Both round 1 suggestions are fixed, I found nothing new, and the disposition is clean.

- M1 (fixed): each of the five gh group classes now has one fixed `Verb` field and an empty internal constructor. The shared instances and per-command strings are gone. A Design note in each file explains why the field is an instance field.
- M2 (fixed): the root readme now shows `Gh.Command("run", "view")` for commands without a typed builder and says to pass flags and values through `WithArgument`. Its `gh.repo` description now matches the code.

I compared the command words in all five classes with the versions before this task, and they are the same. The goal restatement matches the task, so there is no misread to record.

I ran no build, tests or audit. For the fix pass, `work.md` records a clean build, 18 passing `gh.arguments.cs` tests and an audit with all 45 checks passing. The telemetry and analyzer table tests were recorded before the fix pass and not rerun after it. The fix does not touch the code they check beyond the unchanged command words, and CI should cover them.

The branch is behind local master, but a trial merge showed no conflicts. `gh.elapsed_ms` stays because the implementer could not reach the saved SigNoz queries, which the task allows. I added the round 2 disposition to the Results in `work.md` and left it unstaged for the host.
