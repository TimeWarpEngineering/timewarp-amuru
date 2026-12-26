# Add a general Gh.Command entry so that every gh call gets a span

## Description

A `gh` verb without its own builder cannot go through `Gh`, so it gets no span. A repository URL that holds a token is written to the span as given.

## Depends on

- 184

## Checklist

- [x] **RR-ghfzf-12:** Add a general `Gh` entry so every gh call gets a span. Add `Gh.Command("run", "view")`, which returns a `GhCommandBuilder` with the same execution methods. The span takes its name from those fixed words, and everything else goes through `WithArgument` and stays untagged. This matches `DotNet.Builder()` and is much smaller than one class per command.
- [x] **RR-ghfzf-07:** A repository URL that contains a token is written to the span. Tag only the last two path segments, or refuse a URL in `WithRepo`. Refusing is simpler and also answers part of RR-ghfzf-01.
- [x] **RR-ghfzf-14:** Delete the gh leftovers the finding lists.

## Constraints

- Before removing `gh.elapsed_ms`, check that no saved SigNoz query reads it. If that cannot be checked, keep it and say so.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T14 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T14 in `repo-review/recommendations.md`, and RR-ghfzf-12, RR-ghfzf-07, RR-ghfzf-14 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
