# Check the arguments of every DotNet builder against the pinned SDK

## Description

The tests compare command text and never ask the SDK, so they confirmed arguments that `dotnet` rejects.

## Depends on

- 193

## Checklist

- [x] **RR-dotnet-12:** Test the arguments of every builder that is left against the pinned SDK. For commands `dotnet` parses itself, set every option plus one that does not exist, and expect only the invented one to be refused. For commands that go to MSBuild, run them on a project file with empty targets and expect exit 0.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T22 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T22 in `repo-review/recommendations.md`, and RR-dotnet-12 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
