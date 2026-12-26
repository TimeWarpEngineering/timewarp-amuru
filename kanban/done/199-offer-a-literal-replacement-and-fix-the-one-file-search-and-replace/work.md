## Goal (implementer restatement)

Offer a literal replacement and fix the one-file search and replace
- **RR-nativetext-14:** Offer a literal replacement. With `SimpleMatch`, insert the replacement as written. A capture group cannot exist there, so no useful case is lost.
- **RR-nativetext-03:** A replacement that contains `\r\n` corrupts a CRLF file. Change `\r\n` to `\n` in the replacement before the match.
- **RR-nativetext-06:** `SelectString` line numbers are wrong after a lone carriage return. Split on `\n` and drop one `\r` before it, with the file's `NewlineStyle` for files that use `\r` alone.
- **RR-nativetext-10:** A private file's new contents are briefly readable by other users. Create the temp file with the original's mode, through `FileStreamOptions.UnixCreateMode`.

## Session

2026-12-26. Checked task 173 decisions, T27, disposition and boundary findings against the one-file APIs retained by task 200.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T07:31:34Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 06e557eb-5e3a-449e-b3b4-97328b48a1b3, max-turns 120, artifacts verdict.json — 2026-12-26T07:33:16Z

## Results

Direct.ReplaceInFiles now treats both arguments as literal text with SimpleMatch and normalizes CRLF replacements before applying the file's newline style. On Unix it creates the temporary file with the target mode and restores permissions filtered by the umask before moving it. Direct.SelectString keeps lone carriage returns inside LF and CRLF lines and recognizes CR-only files. It scans decoded chunks until the first LF or EOF, then rewinds for matching.

### How to validate

- Smoke with a CRLF file containing `price` and replace it with `$0.50 $$` followed by CRLF and another line using SimpleMatch. Expect literal dollar signs, one CR per LF, and the original Unix permissions. The mode test checks the final file. Inspect UnixCreateMode before the stream opens to verify creation permissions.
- Smoke by searching for `foo` in `a\rb\nfoo\n`. Expect line 2. In `a\r\rfoo\r` expect line 3.
- `./bin/dev build` passed with zero warnings and errors after correcting TWA0023 names.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/native/text/direct.replace-in-files.cs` passed 22/22 after correcting the UnixFileMode constant name.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/native/text/direct.select-string.cs` passed 12/12.
- `ganda repo audit --fix` passed 44 checks with no failures and one warning about the separate live task 191.

### Review disposition

- Rounds: 1. Effort 2, roster `general` (claude-opus-5-6). Reviewed commit 977211c1.
- Findings: 0 bug, 0 suggestion, 0 nit. Disposition: `clean`.
- The review read the diff and this record. It ran no build, test or audit.
- `PrivateFile_Should_KeepItsUnixMode` checks only the final mode, which the old code also kept. That the temporary file is created with the target mode was confirmed by reading `CommitAsync`.
- Trail: `review/review-framework.md`, `review/round-1/`.

## Review

- Round 1: Done
