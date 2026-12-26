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
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Blocked — 2026-12-26T07:01:35Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T07:08:49Z
- Implement oracle: implement-fix-3 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T07:13:52Z
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T07:20:06Z

## Results

Removed the unused Native file commands, Bash aliases, folder and glob traversal, and dry-run previews. The two Direct text methods now accept one file each and reject directories without visiting children. Tail and PathResolver remain unchanged. The public API ledger marks 157 shipped entries for removal. Updated the reference and removed obsolete tests and test imports.

Nuru task [648](https://github.com/TimeWarpEngineering/timewarp-nuru/tree/master/kanban/to-do/648-remove-the-unused-amuru-native-file-system-import-from-runfiles) tracks removing the unused `TimeWarp.Amuru.Native.FileSystem` import in `runfiles/Directory.Build.props:15` before upgrading Amuru. Otherwise `aot-benchmark.cs` and `generate-internals-visible-to.cs` will fail with CS0234.

Round 2 M3 removed the obsolete 533-line TWA0038 override for the 462-line ReplaceInFiles test. The analyzer and audit now both apply the default 500-line limit.

Review disposition: clean after three rounds, with a general reviewer each time. M1 (bug), M2 (suggestion) and M3 (nit) are fixed. No finding is open or wontfix. See `review/review-framework.md` and `review/round-3/merged.md`.

### How to validate

- Smoke by running the commands below. Expect the single-file tests to pass, including rejection of a directory with a matching child file and preservation of that child's contents.
- Round 1 M2 smoke check covered the shared test imports with all eight Native text runfiles. Expect 135 passing cases. The walk reserves the aggregate suite for PR CI.
- `./bin/dev build` passed with zero warnings and errors after the round 2 fix.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/native/text/direct.select-string.cs` passed 11/11 after removing stale global imports.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/native/text/direct.replace-in-files.cs` passed 20/20 again with the default line limit in round 2.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/native/text/commands.tail.compare.cs` passed 10/10.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/native/text/commands.tail.cs` passed 23/23.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/native/text/commands.tail.follow.cs` passed 7/7.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/native/text/commands.tail.save.cs` passed 13/13.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/native/text/commands.tail.save.full-store.cs` passed 1/1.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/native/text/tail-parser.parse.cs` passed 50/50.
- `ganda repo audit --fix` passed all 45 checks with no warnings after the round 2 fix.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Blocked — open M3
- Round 3: Done
