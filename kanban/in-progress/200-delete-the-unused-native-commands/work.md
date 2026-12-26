## Goal (implementer restatement)

No repository of ours calls the native file commands, folder search, dry-run preview or aliases. Four of their bugs can lose or change data. Steven decided to delete them.

- Depends on task 183.
- **RR-nativefs-10:** Delete the native file commands, the folder and glob search, the dry-run preview and the aliases, with their tests and public API lines. If `SelectString` and `ReplaceInFiles` take one file and drop `Include` and `Exclude`, then `file-system-walk.cs`, `glob-matcher.cs`, `find-criteria.cs`, `direct.find-item.cs` and most of `text-files.cs` go too.
- Keep `Tail`, `PathResolver`, and the one-path `Direct.SelectString` and `Direct.ReplaceInFiles`. Ganda uses them.
- This closes RR-nativefs-01 to RR-nativefs-09, RR-nativefs-11 to RR-nativefs-15, RR-nativetext-02, RR-nativetext-09, RR-nativetext-11 and RR-x-03, and replaces that part of task 127.

## Session

- 2026-12-26, Codex implementer, uncapped. Read task 173 decisions, T28, disposition and boundary findings.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T06:55:31Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session af370aff-bc61-4d19-a6b0-418c21e90d58, max-turns 200, artifacts verdict.json — 2026-12-26T06:57:50Z

## Results

Removed the unused Native file commands, Bash aliases, folder and glob traversal, and dry-run previews. The two Direct text methods now accept one file each and reject directories without visiting children. Tail and PathResolver remain unchanged. The public API ledger marks 157 shipped entries for removal. Updated the reference and removed obsolete tests and test imports.

### How to validate

- Smoke by running the commands below. Expect the single-file tests to pass, including rejection of a directory with a matching child file and preservation of that child's contents.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/native/text/direct.select-string.cs` passed 11/11 after removing stale global imports.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/native/text/direct.replace-in-files.cs` passed 20/20 after the same fix.
- `ganda repo audit --fix` passed all 45 checks with zero warnings after removing the stale line-cap exception for the shortened replacement test.

## Review

- Round 1: Blocked — open M1, M2
