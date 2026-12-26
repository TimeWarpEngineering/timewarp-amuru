# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: c82ef870ea46965e1ab841a3039f0f6985a85573..98037ef76f52a2c1b08d25805b7a168b8881cf5a
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: source/timewarp-amuru-tools/repo/repo-clean-service.cs:178

Opportunity, constructed. An output folder kept because it contains a protected folder is kept without a message, while the tracked-file guard prints a 'Skipped (...)' line. Trigger (constructed): a bin or obj folder that contains node_modules or a nested repository; a find over the TimeWarpEngineering worktrees on this machine returned none. Impact: stale build output stays and the user is not told why. The same silent skip is in CleanRootBinDirectoryAsync. Fix: write 'Skipped (contains node_modules or a git repository): <dir>' to the error output in both places. Recurrence: assert that line in CleanAsync_ShouldPreservePackagesGitRefsAndNestedRepositories. Wontfix rationale: constructed trigger, recorded once; does not block.

### M2 — Severity: nit — Status: wontfix

- Location: source/timewarp-amuru-tools/repo/repo-clean-service.cs:178

Violation, constructed. ContainsProtectedDirectory runs with IgnoreInaccessible = false inside the try block that wraps the whole sibling loop in FindDirectories. If it throws, the remaining siblings of that folder are neither collected nor searched. Before this change the search did not look inside a matched folder, so only that one delete failed. Trigger (constructed): a folder inside bin or obj that the current user cannot read; no org repo or machine is known to have one. Impact: other build output beside it is not cleaned, with one 'Error searching under' warning. Nothing is wrongly deleted. Found by reading the code, not by running it. Fix: catch the failure per folder, warn, keep that folder, and continue with the next sibling. Recurrence: a test with an unreadable folder under one project's bin and a second project beside it. Wontfix rationale: constructed trigger, recorded once; does not block.

## Reviewer notes

Reviewed the full diff of repo-clean-service.cs and its test, the IRepoCleanService contract, the callers in tools/dev-cli (clean and workflow commands), the GitRepositoryFixture helper, the task spec, the goal restatement and the recorded results.

Correctness: FindDirectories skips node_modules, .git and any child folder with a .git folder or file. The repository root is never tested, so a clean run from a linked worktree still works. ContainsProtectedDirectory closes the gap where recursive deletion of an outer bin or obj would remove a protected folder inside it. It sets AttributesToSkip to ReparsePoint only, so the hidden .git folder is still seen and links are not followed. The root bin path, which is cleaned separately, has the same guards and now also refuses a linked root bin.

Tests: the regression test covers each checklist case (package bin, branch bin/x, nested repository with a tracked bin file) plus a linked worktree under the root bin and an embedded node_modules. It asserts that exactly one ordinary bin and one obj are deleted. No existing assertion was weakened.

Design region: updated with the new rule, as required. Scope: the root bin and recursive-delete guards go beyond FindDirectories but are needed to meet the stated goal. The restatement matches the task. The recorded results cover the build, the affected test file and the audit; they do not record a full test-suite run.

Conclusion: no open findings. Two nits with constructed triggers are recorded as wontfix.
