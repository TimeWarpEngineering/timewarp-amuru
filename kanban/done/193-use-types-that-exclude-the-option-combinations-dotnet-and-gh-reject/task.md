# Use types that exclude the option combinations dotnet and gh reject

## Description

The builders accept combinations of options that `dotnet` and `gh` refuse. A blank `--match-head-commit` is dropped, which removes a safety check without an error.

## Depends on

- 192
- 201

## Checklist

- [x] **RR-dotnet-13:** Use types that rule out what the SDK rejects: a `ToolLocation` value (`Global`, `Local`, `Path(…)`), `Locals().Clear(…)` and `.List(…)` that return the runnable command, one run target that is a project or a file, and enums for verbosity and logger mode. Delete `WithExport()`.
- [x] **RR-ghfzf-13:** Take run ids and pull request numbers as numbers. Change `Download` to take a `long`. Add an `int` overload to `View` and `Merge`, and keep the text one for branches and URLs.
- [x] **RR-ghfzf-01:** A blank option value is dropped, so a filter or a safety check disappears. Null means "not set". Throw `ArgumentException` in the `With…` method for a blank repository, commit, branch, or selector, as `Gh.Api` and `Release().Create` already do for their arguments. Pass an empty body, title, or notes through.
- [x] **RR-ghfzf-08:** For gh, put dependent options on the option they need: `WithPaginate(slurp: true)`, `WithWatch(interval, failFast)`, `WithJson(fields, jq)`. Skip any that task 201 deleted.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T21 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T21 in `repo-review/recommendations.md`, and RR-dotnet-13, RR-ghfzf-13, RR-ghfzf-01, RR-ghfzf-08 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
