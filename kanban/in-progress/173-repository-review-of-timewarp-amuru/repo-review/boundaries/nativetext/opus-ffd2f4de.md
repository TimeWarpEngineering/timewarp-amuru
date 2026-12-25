# Boundary review: nativetext

- Reviewer: claude-opus-5-6 / ffd2f4de-cf2e-4174-b2c5-28fc5121a8fb
- Snapshot: `5fd887f`, read in the source checkout
- Scope: the `nativetext` row in `scope.md` (`native/text/`)
- Method: code reading, a search for callers, and targeted runs outside the repository. No build, test, or audit was run
  in the repository.

Paths starting with `native/` are under `source/timewarp-amuru/`. "Org callers" means the `master` checkouts under
`/home/steve/worktrees/github.com/TimeWarpEngineering/` on this machine, searched on 2026-12-23. Those repositories are
evidence only and were not reviewed.

This is the same model as the earlier boundary reviewers, in a separate session. The findings index and the `nativefs`
review were read before this unit, so agreement with those reviews is not independent.

## Targeted runs

Each run checked a bug suspected from the code. All of them used scratch folders in `/tmp`.

- **Tail runs:** the `tail` that agents use, `~/.timewarp/agent-bin/tail`, was compared with `/usr/bin/tail` (GNU
  coreutils 9.12). `timewarp-ganda` builds that binary and pins Amuru 3.0.0-beta.15. `git diff v3.0.0-beta.15 5fd887f` is
  empty for `native/text/`. The Amuru version inside the installed binary itself was not confirmed.
- **Search and replace runs:** a scratch program against the published 3.0.0-beta.18 package. `native/text/` has not
  changed since that release either.

"Measured" in a finding means one of these runs showed it.

## Who uses this code

- **Tail:** `timewarp-ganda/source/timewarp-ganda/endpoints/tail/tail-command.cs` calls `TailParser.Parse` and
  `Direct.Tail`. It is published as the first `tail` on the PATH of agents that ganda launches.
- **Search and replace:** `timewarp-ganda/source/timewarp-ganda-audit/operations/runfile-operations.cs` calls
  `Direct.SelectString` and `Direct.ReplaceInFiles`, always with one file path. It sets `Multiline` and
  `MaxReplacements`, and no other option.
- **No org caller:** the `Commands` methods, the folder, glob, reader, and stream overloads, `DryRun`, `Backup`,
  `SimpleMatch`, `StreamDirectory`, and the `Grep`, `Sed`, and `Tail` aliases in `bash.cs`.

To see which tail forms agents type, 1,499 transcripts from the last 14 days were searched, without this session. They
hold 20,920 matches for `tail -…`. None shows `tail` reading a `<(…)` input or a `/proc` or `/sys` file, and none shows
`tail -f` piped into `head`, `grep`, `sed`, or `awk`. So every Violation below is marked `constructed`: the defect is real,
and most were measured, but no current org use was found that reaches it.

## Summary

| ID | Kind | Title |
|----|------|-------|
| RR-nativetext-01 | Violation | `Tail` fails on a pipe given as a file, and prints nothing for `/proc` files (constructed) |
| RR-nativetext-02 | Violation | A folder replace follows file links, so it edits a file twice or edits files outside the folder (constructed) |
| RR-nativetext-03 | Violation | A replacement that contains `\r\n` corrupts a CRLF file (constructed) |
| RR-nativetext-04 | Violation | `tail -f` keeps running after its reader exits (constructed) |
| RR-nativetext-05 | Violation | A locked file is reported as "Is a directory" when its path contains that word (constructed) |
| RR-nativetext-06 | Violation | `SelectString` line numbers are wrong after a lone carriage return (constructed) |
| RR-nativetext-07 | Violation | The saved-stream note claims a cut that did not happen (constructed) |
| RR-nativetext-08 | Violation | `StreamDirectory` changes the mode of the caller's folder and deletes its `tail-*` files (constructed) |
| RR-nativetext-09 | Violation | The dry-run preview is not a valid diff without a final newline, and shows the whole file above about 500 lines (constructed) |
| RR-nativetext-10 | Violation | A private file's new contents are briefly readable by other users (constructed) |
| RR-nativetext-11 | Opportunity | Delete the search and replace surface that no org repository calls |
| RR-nativetext-12 | Opportunity | Scan pipes by block instead of byte by byte |
| RR-nativetext-13 | Opportunity | Make help, version, and usage errors separate parse results |
| RR-nativetext-14 | Opportunity | Offer a literal replacement |
| RR-nativetext-15 | Opportunity | Share one pipe stream between the Tail tests |

## Findings

### RR-nativetext-01

**Violation, constructed.** `Tail` fails on a pipe given as a file, and prints nothing for `/proc` files.

- **Location:** `native/text/tail-engine.cs:258`; `native/text/tail-slice.cs:149-156`; `native/text/tail-slice.cs:246-255`
- **Intent:** task 158 asks for the same stdout and exit code as the system `tail`.
- **Trigger and evidence (measured):**

  | Command | System `tail` | This `tail` |
  |---------|---------------|-------------|
  | `tail -n 2 <(seq 5)`, also `-n +3` and `/dev/stdin` on a pipe | the lines, exit 0 | "Stream does not support seeking.", exit 1 |
  | `tail -n 2 /proc/meminfo`, also `-c 20` | the lines, exit 0 | nothing, exit 0 |
  | `tail -n 1 /sys/kernel/mm/transparent_hugepage/enabled` | the line, exit 0 | "The file ended while tail was reading it.", exit 1 |

- **Cause:**
  - `ReadFile` reads `Length` on every file. A pipe has none, and the `NotSupportedException` is not in the catch list, so it
    leaves the engine and later operands are not read.
  - `/proc` files report length 0, and the slice takes that as an empty file. `/sys` files report 4,096 bytes and hold fewer.
- **Impact:** the `/proc` case is the worst one. An agent sees empty output with exit code 0 and concludes there is no data.
- **Fix:** read forward, as for stdin, when the file cannot be seeked or its reported length is one block or less. Do not add
  a file that cannot be seeked to the follow list.
- **Recurrence:** add the three commands to `commands.tail.compare.cs`. It compares with the system `tail`, but its only
  file operands today are regular files, a missing file, and a folder.

### RR-nativetext-02

**Violation, constructed.** A folder replace follows file links, so it edits a file twice or edits files outside the folder.

- **Location:** `native/text/text-files.cs:222-250`; `native/text/text-files.cs:258-267`; `native/text/text-replace.cs:136-146`
- **Trigger (constructed, no org caller passes a folder):** `ReplaceInFiles("foo", "foobar", folder)`.
- **Evidence (measured):**
  - The folder held `target.txt` and a link to it. Both were visited, and the file ended as `foobarbar`.
  - A link to a file in another folder was followed, and that outside file was changed. Exit code 0 in both cases.
  - A link whose target is missing makes `Direct.SelectString` throw `FileNotFoundException` and stop the search.
    `Commands.SelectString` finds the match but exits 2.
- **Cause:** the walk skips linked folders but returns linked files. The Design's rule that a link is followed was written for
  a path the caller names.
- **Impact:** a tree edit can change files the caller did not name. `grep -r` skips links it meets during the walk.
- **Fix:** skip links to files during a walk. Keep following a link that the caller passes as the path.
- **Recurrence:** a folder test with a link inside the tree, a link out of it, and a broken link. The existing link test
  passes the link itself.

### RR-nativetext-03

**Violation, constructed.** A replacement that contains `\r\n` corrupts a CRLF file.

- **Location:** `native/text/text-replace.cs:84-97`; `native/text/text-encoding.cs:47-56`
- **Trigger (constructed):** a replacement built with `Environment.NewLine` on Windows, applied to a CRLF file. The two ganda
  callers replace within one line.
- **Evidence (measured):** replacing `a` with `x\r\ny` in `a\r\nb\r\n` wrote `x\r\r\ny\r\nb\r\n`. The file text is changed
  to `\n` before the match, but the replacement is not. Every `\n` then becomes `\r\n`, including the one that already had
  a `\r`.
- **Impact:** a stray `\r` in the file. In an LF file, the same replacement leaves one CRLF line.
- **Fix:** change `\r\n` to `\n` in the replacement before the match.
- **Recurrence:** a test beside `CrlfFile_Should_WriteInsertedNewlinesAsCrlf`, which only inserts `\n`.

### RR-nativetext-04

**Violation, constructed.** `tail -f` keeps running after its reader exits.

- **Location:** `native/text/tail-engine.cs:296-320`
- **Trigger (constructed):** `tail -f log | head -n 1`.
- **Evidence:**
  - **Measured:** after `head` had exited and three more lines were written to the log, the system `tail` was gone and this
    one was still running.
  - **In this library:** the `catch (IOException)` in `Poll` covers the write to the output as well as the read of the file. A
    failed write is dropped, and the loop tries again forever.
  - **In ganda:** it passes `Console.OpenStandardOutput()`. As far as I know, that stream hides a closed pipe on Unix, so the
    library fix alone may not end the process.
- **Impact:** the process and its open file stay until something kills them, and a shell that waits for the pipeline hangs.
- **Fix:** keep the catch around the file read only, and let a failed write end the follow. ganda then needs an output stream
  that reports a closed pipe.
- **Recurrence:** a follow test whose output stream throws on write, which must return.

### RR-nativetext-05

**Violation, constructed.** A locked file is reported as "Is a directory" when its path contains that word.

- **Location:** `native/text/tail-engine.cs:408-416`
- **Trigger (constructed):** `tail` on `directory-logs/a.log` while another process holds an exclusive `flock` on it. A .NET
  program that opens its log with `FileShare.None` should have the same effect.
- **Evidence (measured):** the result was `tail: error reading 'directory-logs/a.log': Is a directory`, exit 1. The system
  `tail` printed the line. `OpenError` searches the exception message for "denied" and "directory", and the message contains
  the path.
- **Impact:** a wrong reason. Separately, .NET refuses to read a locked file, which `tail` never does on Unix.
- **Fix:** delete both text checks. `Directory.Exists` and `UnauthorizedAccessException` already cover those cases. For the
  lock, the ganda `tail` can turn off .NET's file locking (`System.IO.DisableFileLocking`).
- **Recurrence:** ban `Exception.Message.Contains` with an analyzer rule, or test with a path that contains both words.

### RR-nativetext-06

**Violation, constructed.** `SelectString` line numbers are wrong after a lone carriage return.

- **Location:** `native/text/text-search.cs:47`; `native/text/text-search.cs:114`
- **Trigger (constructed):** searching a log with progress output, which rewrites one line using `\r`.
- **Evidence (measured):** in `a\rb\nfoo\n`, `foo` is reported on line 3. `grep -n` counts `\n` only, so it is line 2.
  `ReadLine` also ends a line at a lone `\r`. `ReplaceInFiles` treats that `\r` as an ordinary character, so the two commands
  disagree about lines, and a pattern across the `\r` matches in only one of them.
- **Impact:** the reported line is not the one an editor or `grep` shows. ganda prints these numbers in audit messages, for
  source files.
- **Fix:** split on `\n` and drop one `\r` before it, with the file's `NewlineStyle` for files that use `\r` alone.
- **Recurrence:** one test that runs both commands on the same mixed file.

### RR-nativetext-07

**Violation, constructed.** The saved-stream note claims a cut that did not happen.

- **Location:** `native/text/tail-engine.cs:198-211`
- **Intent:** task 158: "If nothing was cut, delete the file and write nothing."
- **Trigger (constructed):** a pipe over 64 MiB with no more lines than requested.
- **Evidence (measured):** one 70 MB line through `tail -n 10` printed all 70 MB, then
  `tail: showed last 10 of 1 lines; full output: … (stopped at 64 MiB)`. The file it names is shorter than the output.
- **Impact:** the reader is sent to an incomplete copy of output they already have.
- **Fix:** delete the `!tailCaptureStream.Capped` condition, so an uncut stream always drops its file.
- **Recurrence:** a cap test where no line is cut. `SaveCap_Should_StopAndSaySo` covers only the cut case.

### RR-nativetext-08

**Violation, constructed.** `StreamDirectory` changes the mode of the caller's folder and deletes its `tail-*` files.

- **Location:** `native/text/tail-store.cs:46-50`; `native/text/tail-store.cs:137-152`
- **Trigger (constructed, only tests set this option):** `StreamDirectory` set to a folder that already exists.
- **Evidence (measured):** a folder with mode 755 and a two-day-old `tail-notes.txt` became mode 700, and the file was
  deleted. The Design describes both steps for the per-user folder.
- **Impact:** other users lose access to the folder, and a file that Tail did not write is lost.
- **Fix:** set the mode only on a folder this call creates, and delete only names that match Tail's own full pattern. If only
  tests need the option, make it internal.
- **Recurrence:** a test with an existing folder and an old file named `tail-notes.txt`.

### RR-nativetext-09

**Violation, constructed.** The dry-run preview is not a valid diff without a final newline, and shows the whole file above
about 500 lines.

- **Location:** `native/text/text-diff.cs:120-123`; `native/text/text-diff.cs:177-180`
- **Trigger (constructed, no org caller uses `DryRun`):** a dry run on a file with no final newline, or on a longer file.
- **Evidence (measured):**
  - Changing `foo` to `bar` with no final newline gives `-foo`, `+bar`, and one "No newline" marker. The format needs one marker
    after each of the two lines. Read literally, this says the old file did end with a newline.
  - One changed line in a 600-line file gives 1,203 preview lines: all old lines, then all new ones. The limit is 250,000
    line pairs. The Design accepts this fallback and calls it "still a valid unified diff".
- **Impact:** the preview cannot be applied as a patch in the first case, and hides the change in the second.
- **Fix:** delete the preview with RR-nativetext-11. If it stays, write the marker after each affected line, and remove the
  common first and last lines before comparing.
- **Recurrence:** a test that applies the preview with `git apply` and compares the result with the real edit.

### RR-nativetext-10

**Violation, constructed.** A private file's new contents are briefly readable by other users.

- **Location:** `native/text/text-replace.cs:165-166`; `native/text/text-replace.cs:187-188`
- **Trigger (constructed):** a replace in a file with mode 600, in a folder other users can enter.
- **Evidence (read in the code):** the temp file is written in full with the default mode, usually 644, and gets the original's
  mode only afterwards. If the process dies between the two steps, the readable copy stays. The Tail files in this folder are
  created with mode 600 from the start.
- **Impact:** a short exposure of private text on a shared machine.
- **Fix:** create the temp file with the original's mode, through `FileStreamOptions.UnixCreateMode`.
- **Recurrence:** one shared helper that creates private files, used by the replace, the store, and the spill.

### RR-nativetext-11

**Opportunity.** Delete the search and replace surface that no org repository calls.

- **Location:** `native/text/commands.select-string.cs`; `native/text/commands.replace-in-files.cs`; `native/text/text-diff.cs`;
  `native/text/text-files.cs:83-131`; `native/text/text-files.cs:202-251`; `native/aliases/bash.cs:105-143`
- **Evidence:**
  - Task 021 was justified by 31 ganda files that hand-roll an edit. One of them uses these commands today.
  - That file needs only the one-path `Direct` calls (see **Who uses this code**).
  - The files and line ranges above are about 800 lines. The matching tests are about 690 lines.
  - RR-nativetext-02 and 09 sit entirely in unused surface.
- **Keep:** `Direct.SelectString` and `Direct.ReplaceInFiles` for one path, `TailParser`, and `Direct.Tail`. `Commands.Tail` has
  no org caller either, but most Tail tests run through it.
- **Fix:** delete the rest, or name the ganda work that will use it and fix 02 and 09.
- **Decision needed:** task 127 decided to keep this namespace, so this is a product choice for Steven. It is the same
  question as RR-nativefs-10 and should be decided with it.
- **For RR-nativefs-10 and RR-nativefs-14:** this review confirms that the text aliases in `bash.cs` have no org caller. The
  second directory walk serves only the `Commands` methods, so it goes with them.
- **Recurrence:** none needed after a deletion.

### RR-nativetext-12

**Opportunity.** Scan pipes by block instead of byte by byte.

- **Location:** `native/text/tail-slice.cs:176-196`; `native/text/tail-slice.cs:290-330`; `native/text/tail-slice.cs:346-419`
- **Evidence (measured, one run each):** the last 5 lines of a 214 MB pipe took 2.0 s, against 0.28 s for the system `tail`.
  `-c 1M`, which saves no copy, took 0.59 s against 0.17 s.
- **Cause (from the code):** every byte goes through `MemoryStream.WriteByte`, and every line is allocated, including the
  24,999,995 that are thrown away. The share of the 64 MiB save in the first number was not separated. Repeating the run with
  `SaveStream = false` would show it.
- **Impact:** small for typical agent output. It matters for large logs, and the upstream command waits for `tail`.
- **Fix:** keep recent blocks, count delimiters with `Span.Count`, and find the cut when the stream ends. `CountLines` and
  `CopyAllCounting` are the same loop, so one of them can go.
- **Recurrence:** a benchmark for a large pipe, if the repository adds one.

### RR-nativetext-13

**Opportunity.** Make help, version, and usage errors separate parse results.

- **Location:** `native/text/tail-options.cs:35-37`; `native/text/tail-parse-result.cs:7`; `native/text/tail-output.cs:14-42`;
  `native/text/tail-engine.cs:45-48`; `native/text/commands.tail.cs:60-69`
- **Evidence:** `Help` and `Version` are bools on the options that describe a slice. They are copied through `TailOutput`,
  checked again in the engine, and mean "ignore everything else". A failed parse still returns default `Options` that would
  run. ganda has to test `Error`, `Help`, and `Version` together before it may use the options.
- **Fix:** return a closed set of results: `Run(options, operands)`, `Help`, `Version`, and `UsageError(text)`. Remove both bools
  from `TailOptions` and `TailOutput`. The repository already targets .NET 11, which has closed types.
- **Recurrence:** the compiler asks for a branch per result, and options exist only when there is something to run.

### RR-nativetext-14

**Opportunity.** Offer a literal replacement.

- **Location:** `native/text/text-replace.cs:94`; `native/text/text-patterns.cs:106`
- **Evidence:**
  - `SimpleMatch` makes the pattern literal but still expands `$` in the replacement. **Measured:** replacing `price` with
    `$0.50 $$` gave `price.50 $`.
  - ganda replaces one known line with another. It must call `Regex.Escape` for the pattern and its own
    `EscapeRegexReplacement` for the replacement, because MSBuild variables look like `$(Name)`.
- **Fix:** with `SimpleMatch`, insert the replacement as written. A capture group cannot exist there, so no useful case is lost.
- **Recurrence:** the literal option then needs no escaping on either side. A test with `$0` and `$$` covers it.

### RR-nativetext-15

**Opportunity.** Share one pipe stream between the Tail tests.

- **Location:** `tests/timewarp-amuru/single-file-tests/native/text/` `commands.tail.cs`, `commands.tail.compare.cs`,
  `commands.tail.follow.cs`, `commands.tail.save.cs`, `commands.tail.save.full-store.cs`
- **Evidence:** the same private `PipeStream` class, about 45 lines, is in all five files.
- **Fix:** move it to the shared test infrastructure.
- **Recurrence:** none needed.

## Rules checked

- **Byte-exact slices:** the compare tests cover each accepted form on seekable and non-seekable input. No difference was
  found beyond RR-nativetext-01 and the first evidence gap.
- **A failed save never changes the output or the exit code** (task 158 M1): holds in the code, and a full-disk test covers it.
- **Privacy of saved streams:** the folder is created with mode 700 and each file with mode 600. If another user already owns
  the per-user folder, setting its mode should fail, and nothing is saved.
- **No lossy rewrite** (task 021): invalid text and binary files are left alone, with tests.
- **An unchanged file is not rewritten:** holds, with a test. The exception is a file with mixed newlines and an identity
  replacement: it is rewritten to one newline style. The Design accepts one style after a change.
- **`MaxMatches` counts lines, and context windows are per file:** hold, with tests.
- **Count suffixes and overflow:** hold, with tests.

## Evidence gaps

- **Which `tail` is the reference?** Task 158 names GNU, but its comparison ran against uutils 0.10.0. They can differ. With
  `tail -n 1 folder file`, GNU 9.12 prints a header for the folder before the error, and this `tail` does not. The compare test
  has no such case. The rule would live in the Design of `commands.tail.compare.cs`.
- **How should `SelectString` treat invalid UTF-8?** It reads bad bytes as U+FFFD without a word, while `ReplaceInFiles` refuses
  the file. No Design, test, or task says which is meant for search. The rule would live in the Design of `text-search.cs`.

## Leads for other boundaries and repositories

Not findings, and no ids.

- `docs`: `documentation/developer/reference/native-text-commands.md` calls Tail "a byte-for-byte `tail`". Check it after a
  decision on RR-nativetext-01 and RR-nativetext-11.
- `timewarp-ganda`: `tail < file` saves a copy of a file that already exists (measured). The Design avoids that for a seekable
  stdin, but ganda passes the console stream, which cannot be seeked.

## Coverage

| Files | Status |
|-------|--------|
| `native/text/`, all 29 files | examined, read in full |
| `tests/timewarp-amuru/single-file-tests/native/text/`, all 11 files | examined, read in full |
| `native/aliases/bash.cs`; `native/file-system/file-system-walk.cs` | the parts this boundary uses |
| Kitchens of tasks 021 and 158 | task 158 text and both dispositions read for intent; task 021 from its `ganda why` summary |

40 files were read in full, which is the budget.

Status: complete
