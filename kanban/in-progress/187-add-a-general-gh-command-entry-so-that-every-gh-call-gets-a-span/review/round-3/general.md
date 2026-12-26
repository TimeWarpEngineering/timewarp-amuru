# Review round 3 — general

Written by the host from review/round-3/verdict.json.

- Scope reviewed: dde0c4dc02d852695a01539839f6fb9893be6bbc..12f6cc5f1afa2b7b753a81277841d163b9e5d5eb
- Round: 3
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: source/timewarp-amuru-tools/gh-commands/gh.pr.cs:18

Opportunity. The leftover Verb field in the five gh group classes had been replaced by more fixed strings, a shared instance and a private constructor per class, with no reason given in the source. Fixed in 7abe9710 and unchanged by the merge: gh.pr.cs, gh.run.cs, gh.auth.cs, gh.issue.cs and gh.release.cs each have one `private readonly string Verb` with its fixed word, a parameterless internal constructor, and a Design bullet giving the CA1822 reason.

### M2 — Severity: suggestion — Status: fixed

- Location: readme.md:359

Opportunity, documentation drift. The root readme did not mention Gh.Command, and its gh.repo description was out of date. Fixed in 7abe9710 and still present after the merge, which also edited other parts of readme.md: line 359 shows `Gh.Command("run", "view")` for commands without a typed builder and sends flags and values through WithArgument. Line 361 says gh.repo holds only the final owner/repo and is omitted when the pair cannot be identified.

## Reviewer notes

Reviewed the delta since round 2 (cab59388..12f6cc5f): the merge of master at 46b620da and the kanban records around it.

Merge: the combined diff is empty, so no conflict was resolved by hand. The task's patch outside the kanban folder has the same patch id against the old merge base and against the merged master. readme.md is the only file both sides changed, and both sets of edits are present.

Interaction with master: the gh builders use Shell.Run, CommandOptions and the CommandResult execution methods. Master kept the signatures of CaptureAsync and RunAndCaptureAsync. The members it removed from CliConfiguration and CommandOutput have no remaining use in source, tests, tools, samples, skills or the readme.

Line cap: the merge followed a source-file-line-cap refusal. The merged readme.md is 506 lines against its baseline of 509, and master dropped the baseline entries for the documents it deleted. No cap was raised.

Task code: I reread Gh.Command, GhCommandBuilder and RepositorySlug on the merged tree. Command still rejects flags, numbers and tokens with underscores, and gh.repo still carries only a clean owner/repo pair.

Record: the build, test and audit results in work.md predate the merge. The host verify node passed afterwards, and CI covers the merged tree, so this is not a finding.

Conclusion: M1 and M2 remain fixed, with no new findings.
