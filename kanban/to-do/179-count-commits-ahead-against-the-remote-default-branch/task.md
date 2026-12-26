# Count commits ahead against the remote default branch

## Description

"Commits ahead of the default branch" counts against the local copy of that branch. The number is wrong when that copy is behind, and the call fails when there is none.

## Checklist

- [ ] **RR-gitrepo-03:** "Commits ahead of the default branch" counts against the local copy of that branch. Count against `origin/<name>` in `GetCommitsAheadOfDefaultBranchAsync`. Other ganda code already compares with `origin/{defaultBranch}` (`attest-kitchen-scope.cs:66`, `branch-build-diff.cs:47`).

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T5 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T5 in `repo-review/recommendations.md`, and RR-gitrepo-03 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
