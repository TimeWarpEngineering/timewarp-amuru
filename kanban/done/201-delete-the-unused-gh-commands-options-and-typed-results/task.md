# Delete the unused gh commands, options and typed results

## Description

The rule is now that every public member of the Tools package has a caller in the org. Several gh commands, options and typed results have none.

## Depends on

- 185
- 186
- 187
- 188
- TimeWarpEngineering/timewarp-nuru#647

## Checklist

- [x] **RR-ghfzf-10:** Delete `Pr().Checks`, `Release().List`, the typed results `ViewPullRequestAsync` and `GetStatusAsync` with their public types, and the options without a caller that the finding lists, with their tests and analyzer rows. `WithArgument` still reaches every flag.
- [x] **RR-x-01:** State the rule in the Design regions of the four entry files (`DotNet`, `Gh`, `Fzf`, `Git`): a public member has a caller in the org, and everything else goes through the general entry.
- [x] `ListRunsAsync`: keep it only if the shared release pipeline of timewarp-nuru calls it. Otherwise delete it and its types too.

## Constraints

- Closes RR-ghfzf-05 and RR-ghfzf-06, which are in the deleted methods.
- Search the org checkouts for callers again before deleting.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T29 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T29 in `repo-review/recommendations.md`, and RR-ghfzf-10, RR-x-01 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
