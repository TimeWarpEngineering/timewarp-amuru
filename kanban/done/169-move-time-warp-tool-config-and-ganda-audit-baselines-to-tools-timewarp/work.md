# Work: 169 Move TimeWarp tool config and Ganda audit baselines to .tools/timewarp

## Goal (implementer restatement)

- Move this repository's TimeWarp tool config and Ganda audit baselines from `.timewarp/` to `.tools/timewarp/`, following the TimeWarp tooling path migration specification, revision 2 (timewarp-flow blob `cfcfe8af0b830cce7e33a44af5bdc19ac3c87198`).
- Follow its Procedure in the claimed worktree: save the pinned procedure script (`tools-timewarp-path-migration.sh`) outside the checkout, run pre-checks P1 to P9, `ttp plan`, `ttp apply`, `ttp refs` and `ttp triggers` with only the edits its Allowed updates table permits, one commit, then post-checks Q1 to Q9 on it. Record Q10 (host) and Q11 (after merge) by kind.
- Move only the six mapped files, with unchanged bytes and mode. Change no key, value, or baseline entry.
- Leave Git hooks, `core.hooksPath`, every other `.timewarp/` file, the flat pilot paths, and every path ADR-0015 keeps where they are.
- On a `divergent`, `unreadable`, or `flat-pilot` row, a `paths-ignore` filter that `ttp triggers` stops on, a failed pre-check, or a stopping match under Allowed updates, change nothing and end Blocked, naming each path.
- When every row is `missing` or `migrated`, record `No product change: already current under repo change spec tools-timewarp-paths`.
- No package bump and no release.
- Under `## Results`, write a `### Migration evidence` section: the plan lines, then one line per check id with its kind (ran, source review, host, after merge) and its result.
- Done when, on the merged default branch, `.timewarp/dev.jsonc`, `.timewarp/ganda.jsonc`, `.timewarp/suppression-baseline.json`, `.timewarp/line-cap-baseline.json`, `.timewarp/source-comments-baseline.json` and `.timewarp/region-annotations-baseline.json` are all missing.
- Recheck first: test those conditions again before changing anything.

## Review

- Round 1: Blocked — open M1
- Fix pass 1: M1 fixed. Q5 probes ran in the claimed worktree from the root and source/; see the Q5 line under Migration evidence.
- Round 2: Done
## Notes

- Recheck (2026-12-21): `.timewarp/dev.jsonc`, `.timewarp/suppression-baseline.json` and `.timewarp/line-cap-baseline.json` are present; the other three are missing. The change is needed.

## Results

Moved this repository's TimeWarp tool config and Ganda audit baselines from `.timewarp/` to their ADR-0015 canonical paths under `.tools/timewarp/`, following the TimeWarp tooling path migration specification revision 2 (timewarp-flow blob `cfcfe8af`, procedure script blob `0e503cd4`). `ttp apply` moved three tracked files as 100% renames with unchanged bytes and mode: `.timewarp/dev.jsonc` to `.tools/timewarp/dev-cli/dev.jsonc`, and `.timewarp/suppression-baseline.json` and `.timewarp/line-cap-baseline.json` to `.tools/timewarp/ganda/audit/`. The other three mapped files were never tracked. The same commit updates the four comments and prose lines that named a moved path: `.editorconfig` (comment above the TWA0038 entries, outside `[ganda.audit]`), the `workflow.yml` comment, `documentation/developer/guides/releasing.md`, and the Design comment in `tools/dev-cli/endpoints/workflow-command.cs`. No key, value, or baseline entry changed. There are no Git hook changes, no package bump, and no release. The workflow has no paths filters, so no filter edit was needed. DevCli and Ganda read the canonical files: pull request classification and the audit ratchets behave the same before and after the move.

### How to validate

- Smoke: `ls .timewarp .tools/timewarp/dev-cli .tools/timewarp/ganda/audit`. Expect: `.timewarp/` no longer exists (it held only the three moved files). `dev.jsonc` is under `dev-cli/`, and both baselines are under `ganda/audit/`.
- Smoke: `git diff -M --stat origin/master...HEAD`. Expect: three renames at 100% plus one-line comment and prose edits in `.editorconfig`, `workflow.yml`, `releasing.md` and `workflow-command.cs`, besides the kanban files.
- Smoke: `ganda repo audit --verbose`. Expect: pass, `analyzer-suppressions` 104 with none above the baseline, `source-file-line-cap` PASS.
- Expect on the PR: CI `workflow.yml` runs a full build, because a renamed `.timewarp/dev.jsonc` is a build path.

Gates (run on the migration commit tree):

- `./bin/dev build`: exit 0, 0 warnings, 0 errors.
- Test files: none. The change edits no test file, and the one production edit is a comment in `tools/dev-cli/endpoints/workflow-command.cs`. No test file covers `WorkflowCommand` (grep of `tests/` and `tools/` found none outside dev-cli itself). CI runs the full suite.
- `ganda repo audit --fix`: exit 0, 45 passed, 0 failed, 0 warnings. Its only fix (vscode-window-icon) wrote an ignored local file, so the tree stayed clean and there was nothing to commit.
- Fix pass 1 (M1): changes `work.md` only. No build or test file applies; `ganda repo audit --fix` on the fix tree: exit 0, 45 passed, 0 failed, 0 warnings, nothing changed.
- `dev self-install` was not run. The `tools/dev-cli/` change is a comment only.

### Migration evidence

```text
Spec: tools-timewarp-paths revision 2, sha256 1f9d7f453f3db99d3a0913feef6f1dd1ca35f7bbe73192802b8f5ae5082f5161
Plan:
plan .timewarp/dev.jsonc -> .tools/timewarp/dev-cli/dev.jsonc: legacy-only => move
plan .timewarp/ganda.jsonc -> .tools/timewarp/ganda/ganda.jsonc: missing => none
plan .timewarp/suppression-baseline.json -> .tools/timewarp/ganda/audit/suppression-baseline.json: legacy-only => move
plan .timewarp/line-cap-baseline.json -> .tools/timewarp/ganda/audit/line-cap-baseline.json: legacy-only => move
plan .timewarp/source-comments-baseline.json -> .tools/timewarp/ganda/audit/source-comments-baseline.json: missing => none
plan .timewarp/region-annotations-baseline.json -> .tools/timewarp/ganda/audit/region-annotations-baseline.json: missing => none
Apply: result: moved 3, removed 0 identical legacy copies
Checks:
- P1 ran: ganda 1.0.0-beta.40+22ec1a3cceac32d267826486346bf9ffc28bad68; merge-base --is-ancestor 23859d8d exit 0
- P2 ran: Directory.Packages.props:20 TimeWarp.Nuru.DevCli Version="4.0.0-beta.26"; no #:package or VersionOverride pin in tools/dev-cli
- P3 ran: origin/HEAD c4829038 tracks 100644 c66ead03 .timewarp/dev.jsonc, 100644 3a6145df .timewarp/line-cap-baseline.json, 100644 88c45127 .timewarp/suppression-baseline.json; nothing under .tools
- P4 n/a: ganda.jsonc is not tracked
- P5 ran: scratch detached worktree at 3fa7f09, root and source/: readme.md pull_request build ("Build path changed: readme.md", so dev.jsonc buildPaths was read; the default rule skips readme.md), samples/json-rpc/probe.md build, kanban/probe.md skip, kanban/probe.md push build; no conflict warning, no "could not be read"
- P6 ran: ganda repo audit --verbose exit 0, 43 passed 0 failed 1 warning (vscode-window-icon); analyzer-suppressions 104 none above baseline; source-file-line-cap PASS; source-comments SKIP (off, no include); region-annotations PASS
- P7 ran: ttp refs: .editorconfig:336 comment; .github/workflows/workflow.yml:18 comment; documentation/developer/guides/releasing.md:61 prose; documentation/release-notes/3.0.0-beta.4.md:40 release note; tools/dev-cli/endpoints/workflow-command.cs:20 code comment
- P8 ran: ttp triggers exit 0; workflow.yml push and pull_request run for every legacy path (no-filter)
- P9 source review: .editorconfig:336 comment, above [ganda.audit] at line 354 (replace); workflow.yml:18 comment (replace); releasing.md:61 prose (replace); workflow-command.cs:20 comment (replace); release-notes/3.0.0-beta.4.md (no edit, history); .gitignore /.timewarp/signals/ (not a mapped path, no edit); no paths filters so no needs .tools/** line; no ganda.jsonc so no worktree.onCreate
- Q1 ran: ttp check: check: pass (three canonical files keep mode 100644 and blobs c66ead03, 88c45127, 3a6145df from origin/HEAD)
- Q2 ran: git diff -M --stat origin/HEAD...HEAD: three renames at 100%; one-line edits in .editorconfig, workflow.yml, releasing.md, workflow-command.cs; kanban task.md and work.md otherwise
- Q3 n/a: ganda.jsonc is not tracked
- Q4 ran: same probes from the migration commit 5f99997, root and source/: readme build, samples build, kanban skip, kanban push build; equal to P5, no conflict warning
- Q5 ran: claimed worktree (linked, checkout 397ca50, which holds the migration tree plus kanban commits), probes based on migration commit 5f99997, from the root and source/, with DEV a copy of bin/dev outside the checkout and bin/ backed up first: readme.md pull_request build ("Build path changed: readme.md"), samples/json-rpc/probe.md pull_request build, kanban/probe.md pull_request skip ("only declared non-build paths"), kanban/probe.md push build, each the same from root and source/; equal to Q4 and P5; no conflict warning ("exist and differ") and no "could not be read". Probe commits 830fe512, ef9fb30e, 4946d755, 148a2d53 were built with git commit-tree off 5f99997 and a temporary index, never checked out or on the task branch. The pipeline step after the decision removed bin/dev.dbg and two .xml files from bin/; bin/ was restored from the backup and git status stayed clean. No Q3 clone: ganda.jsonc is not tracked
- Q6 ran: ganda repo audit --verbose exit 0, 44 passed 0 failed 1 warning; analyzer-suppressions 104 none above baseline, line-cap PASS, source-comments SKIP, region-annotations PASS: equal to P6. The extra pass is dev-audit, which went from SKIP to PASS now that the branch changes paths. Probe 1: `#pragma warning disable CA1822` appended to command-result.cs: analyzer-suppressions FAIL naming .tools/timewarp/ganda/audit/suppression-baseline.json. Probe 2: workflow-command.cs grown to 816 lines: source-file-line-cap FAIL "816 lines, baseline 815", the canonical baseline's count; the message names no file. Both probes reverted, git status clean
- Q7 ran: base 3fa7f09 to apply-only commit 18204622: pull_request build ("Build path changed: .timewarp/dev.jsonc"), push build; migration commit to a probe changing only .tools/timewarp/ganda/audit/suppression-baseline.json: pull_request build ("Build path changed: .tools/timewarp/ganda/audit/suppression-baseline.json")
- Q8 ran: ttp triggers exit 0; workflow.yml push and pull_request run for every canonical path; legacy decisions equal P8
- Q9 n/a: no ganda.jsonc, so no worktree.onCreate
- Q10 host: see the walk's audit and attest step and the pull request checks
- Q11 after merge: Flow 273
```

### Review disposition

Round 1 (general, effort 1) requires a fix pass. M1 is the only open bug. There are no suggestions, nits, fixed findings, or accepted exceptions. The recorded Q4 probes cover the scratch worktree. Q5 still needs the same classification decisions from the claimed worktree root and a nested directory. Fix pass 1 ran them in the claimed worktree: M1 fixed. See `review/review-framework.md`, `review/round-1/merged.md` and `review/round-1/verdict.json`.

Round 2 (general, effort 1) closed M1. The four probe commits each change the expected path relative to `5f99997`. The recorded decisions from the claim root and `source/` match P5 and Q4 without discovery warnings. Final disposition is clean across two rounds, with one fixed bug, zero open or wontfix findings, and no suggestions or nits. See `review/review-framework.md`, `review/round-2/merged.md` and `review/round-2/verdict.json`.

## Session

- Round 2 review by Codex (general, effort 1) with read-only search by gpt-6-luna. Reviewed the delta from `128ef2e` to `311e606dafa3b91dd74d253817431fc0296f0d72` against revision 2 and the recorded validation.

- Round 1 review by Codex (general, effort 1) with read-only reference search by gpt-6-luna. Reviewed `128ef2e9d720a0fcf57fcb2e4c731f7b481742ca` against revision 2 and the recorded gates.

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 073335f8-54bb-497e-b9a7-ee805249afa5, max-turns 500, Done — 2026-12-21T08:29:25Z
- Review oracle: review by reviewer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 80), artifacts verdict.json — 2026-12-21T08:30:58Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 661ad286-2dfe-4ca6-af3e-78e6bc0a8ea1, max-turns 500, Done — 2026-12-21T08:32:13Z
