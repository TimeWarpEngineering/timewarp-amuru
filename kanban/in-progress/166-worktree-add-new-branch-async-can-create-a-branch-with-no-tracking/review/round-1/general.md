# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 30729b1b5326e791564604f11f7182fdef6a26ba..2b02e65db18223a7f65882978906b16a1007117e
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: source/timewarp-amuru-tools/git-commands/git.worktree-add-new-branch.cs:15

Opportunity. The five-argument WorktreeAddNewBranchAsync overload is a compatibility layer kept only for the old signature; the Design line says it 'preserves the shipped signature'. Trigger (produced): it is public API in this change, and only a call passing a cancellation token as the fifth positional argument needs it. A search of the local org worktrees found no such caller. ganda master uses its own Shell.Builder workaround, and the older ganda feature-groom-2026-12-17 checkout passes cancellationToken by name, which compiles against the six-argument method. The only positional call is the StartPoint_WithCommitSha test, which this change edited to use it. The work.md note says RS0026 and RS0027 lead to this shape, but one method with optional parameters triggers neither rule, and RS0026 is set to none in source/.editorconfig. Impact: two public signatures for one operation, with an extra forwarding method and API line to maintain. Fix: delete the five-argument overload and its Design line; delete its line from PublicAPI.Unshipped.txt, keeping the *REMOVED* line and the noTrack line; restore the test call to `startPoint: "abc1234"`; correct the RS0026/RS0027 note in work.md. Recurrence: none needed beyond the public API files, which already make each added overload visible in review.

## Reviewer notes

Reviewed the helper, the analyzer table, the public API file, both test files, the git fixture, the recorded Results, and callers in the local org worktrees. Argument order is correct: `worktree add [--no-track] -b <branch> <path> [<start>]`, the same order ganda's workaround uses. The default path emits the same arguments as before. By reading the overload rules, existing named and positional calls still resolve without ambiguity. The two new analyzer rows match exactly the shapes the helper can run, and the analyzer test covers both. The tracking test sets branch.autoSetupMerge=true, creates branches from origin/main, and checks that branch.tracked.merge is refs/heads/main and that branch.untracked.merge is missing (exit code 1). No check was weakened. The goal restatement matches the task. The recorded gates cover the change, and I did not re-run them. One suggestion: delete the five-argument compatibility overload (M1).
