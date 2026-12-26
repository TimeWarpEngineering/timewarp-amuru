# Name DotNet.Builder() in the analyzer messages when no typed builder exists

## Description

When no typed builder exists for a `dotnet` verb, the analyzer suggests a call that does not work and never names `DotNet.Builder()`.

## Checklist

- [x] **RR-build-07:** Name `DotNet.Builder()` in the analyzer messages when no typed builder exists. In both messages, say "use `DotNet.Builder()` until a typed builder exists". Treat a first argument that ends in `.dll` as the known gap `exec`.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T11 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T11 in `repo-review/recommendations.md`, and RR-build-07 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
