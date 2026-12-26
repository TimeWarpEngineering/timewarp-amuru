# Offer a literal replacement and fix the one-file search and replace

## Description

`$` in a literal replacement is still read as a substitution, a replacement that holds `\r\n` damages a CRLF file, and a private file's new contents are briefly readable by others.

## Depends on

- 200

## Checklist

- [ ] **RR-nativetext-14:** Offer a literal replacement. With `SimpleMatch`, insert the replacement as written. A capture group cannot exist there, so no useful case is lost.
- [ ] **RR-nativetext-03:** A replacement that contains `\r\n` corrupts a CRLF file. Change `\r\n` to `\n` in the replacement before the match.
- [ ] **RR-nativetext-06:** `SelectString` line numbers are wrong after a lone carriage return. Split on `\n` and drop one `\r` before it, with the file's `NewlineStyle` for files that use `\r` alone.
- [ ] **RR-nativetext-10:** A private file's new contents are briefly readable by other users. Create the temp file with the original's mode, through `FileStreamOptions.UnixCreateMode`.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T27 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T27 in `repo-review/recommendations.md`, and RR-nativetext-14, RR-nativetext-03, RR-nativetext-06, RR-nativetext-10 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
