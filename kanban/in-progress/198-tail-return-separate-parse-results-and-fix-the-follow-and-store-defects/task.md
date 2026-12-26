# Tail: return separate parse results and fix the follow and store defects

## Description

`Tail` fails on a pipe given as a file, keeps following after its reader has gone, and can delete files in a folder the caller supplied.

## Checklist

- [x] **RR-nativetext-13:** Make help, version, and usage errors separate parse results. Return a closed set of results: `Run(options, operands)`, `Help`, `Version`, and `UsageError(text)`. Remove both bools from `TailOptions` and `TailOutput`. The repository already targets .NET 11, which has closed types.
- [x] **RR-nativetext-12:** Copy spans into the byte window, keep recent blocks for the line window, and share one counting loop (`tail-slice.cs:346-419` holds two). The gain is a guess: measure both pipe paths before and after.
- [x] **RR-nativetext-15:** Share one pipe stream between the Tail tests. Move it to the shared test infrastructure.
- [x] **RR-nativetext-01:** `Tail` fails on a pipe given as a file, and prints nothing for `/proc` files. Read forward, as for stdin, when the file cannot be seeked or its reported length is one block or less. Do not add a file that cannot be seeked to the follow list.
- [x] **RR-nativetext-04:** `tail -f` keeps running after its reader exits. Keep the catch around the file read only, and let a failed write end the follow. ganda then needs an output stream that reports a closed pipe.
- [x] **RR-nativetext-05:** A locked file is reported as "Is a directory" when its path contains that word. Delete both text checks. `Directory.Exists` and `UnauthorizedAccessException` already cover those cases. For the lock, the ganda `tail` can turn off .NET's file locking (`System.IO.DisableFileLocking`).
- [x] **RR-nativetext-07:** The saved-stream note claims a cut that did not happen. Delete the `!tailCaptureStream.Capped` condition, so an uncut stream always drops its file.
- [x] **RR-nativetext-08:** `StreamDirectory` changes the mode of the caller's folder and deletes its `tail-*` files. Set the mode only on a folder this call creates, and delete only names that match Tail's own full pattern. If only tests need the option, make it internal.
- [x] **RR-x-04:** Limit the bytes held for a line window, and use the spill file above that. Today `tail -n 1` on a long stream without a newline keeps the whole line in memory (`source/timewarp-amuru/native/text/tail-slice.cs:224`).

## Constraints

- RR-nativetext-04 also needs a change in ganda's output stream. Describe it in `work.md` and do not edit ganda here.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T26 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T26 in `repo-review/recommendations.md`, and RR-nativetext-13, RR-nativetext-12, RR-nativetext-15, RR-nativetext-01, RR-nativetext-04, RR-nativetext-05, RR-nativetext-07, RR-nativetext-08, RR-x-04 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
