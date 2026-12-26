# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 495f93ad161f47c042e1ac93747cd44178d64727..cab59388e891a819532e4b59217a12d571876c92
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: source/timewarp-amuru-tools/gh-commands/gh.pr.cs:18

Opportunity. The leftover Verb field in the five gh group classes had been replaced by more fixed strings, a shared instance and a private constructor per class, with no reason given in the source. Fixed in 7abe9710: gh.pr.cs, gh.run.cs, gh.auth.cs, gh.issue.cs and gh.release.cs each have one `private readonly string Verb` with its fixed word and a parameterless internal constructor. The Shared* instances and per-command fields are deleted, with no references left. A Design bullet in each file gives the CA1822 reason. The command words match the versions before this task.

### M2 — Severity: suggestion — Status: fixed

- Location: readme.md:362

Opportunity, documentation drift. The root readme did not mention Gh.Command, and its gh.repo description was out of date. Fixed in 7abe9710: line 362 shows `Gh.Command("run", "view")` for commands without a typed builder, limits it to fixed command words, and sends flags and values through WithArgument. Line 364 says gh.repo holds only the final owner/repo and is omitted when the pair cannot be identified, which matches GhTelemetry.RepositorySlug and gh.md.

## Reviewer notes

Reviewed the delta since round 1 (495f93ad..cab59388): the five gh group classes, the root readme and the updated work.md record. I also reread the gh builder and telemetry code that the readme text describes, and the RR-ghfzf-14 finding from task 173.

Correctness: every command string built from Verb matches the one used before this task, for all five groups and all selector, tag and run-id overloads. The constructors stay internal, so the public API does not change. A search found no remaining reference to the deleted shared instances.

Documentation: the two edited readme paragraphs agree with Gh.Command's word check and with RepositorySlug.

RR-ghfzf-14: the gh items are settled. The Verb leftover is reduced to one fixed field per class, and gh.elapsed_ms is kept with the reason recorded. The fzf items in that finding are outside this task, which asks only for the gh leftovers.

Record: work.md lists a clean build, 18 passing gh.arguments.cs tests and a passing audit after the fix. That closes the gap noted in round 1, where no gh.arguments.cs run was recorded. The telemetry and table tests were not rerun after the fix, and nothing they check has changed.

Conclusion: M1 and M2 are fixed, with no new findings.
