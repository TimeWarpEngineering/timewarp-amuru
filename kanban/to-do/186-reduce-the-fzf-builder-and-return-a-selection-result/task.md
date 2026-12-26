# Reduce the fzf builder and return a selection result

## Description

Our repositories use 8 of the fzf builder's 74 methods. A missing fzf, a cancelled selection and no match all return an empty string, so ganda's install hint can never show.

## Depends on

- 178

## Checklist

- [ ] **RR-ghfzf-11:** Add `WithArgument` and `WithArguments` first. Then delete `FromCommand`, `FromFiles`, `FromStdin` and the option methods without a caller. Keep `SelectWithFzf`, `WithPreview` and `WithHeader`. Move the builder into one file.
- [ ] **RR-ghfzf-09:** Return a selection result from fzf, not a string. Give `FzfBuilder.SelectAsync` its own result: the selected items, or nothing matched, or cancelled, or failed with the error text. This does not need the core change in RR-core-04, but the missing-program case does need the start error to get through.
- [ ] **RR-ghfzf-14:** Correct the Design note at `fzf.cs:16-17`, which states a limit the code disproves, and delete the fzf leftovers the finding lists.

## Constraints

- Closes RR-ghfzf-02, RR-ghfzf-03 and RR-ghfzf-04, which are in the deleted methods.
- The three call sites in ganda change when ganda takes the new package. List them in `work.md`.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T13 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T13 in `repo-review/recommendations.md`, and RR-ghfzf-11, RR-ghfzf-09, RR-ghfzf-14 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
