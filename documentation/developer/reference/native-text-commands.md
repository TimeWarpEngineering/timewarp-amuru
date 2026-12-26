# Native text commands

In `TimeWarp.Amuru.Native.Text`, `Direct.SelectString(pattern, path)` and `Direct.ReplaceInFiles(pattern, replacement, path)` each take one file. You can pass options and a cancellation token to either method. A missing path or directory raises `FileNotFoundException` during enumeration. `Commands.Tail` returns `TailOutput` and `Direct.Tail` writes to the caller's streams.

## SelectString

The pattern is a regular expression unless `SelectStringOptions.SimpleMatch` is set. Matching is line by line, so `^` and `$` mean the line. Options cover case, invert, context before and after, and a per-file limit on matching lines (`MaxMatches`, like `grep -m`). Line numbers start at one. Each `\n` ends a line and consumes one preceding `\r` if present. A lone `\r` belongs to the line unless the entire file has no `\n`, in which case `\r` ends a line.

`Direct.SelectString` returns `IAsyncEnumerable<TextMatch>` (`Path`, `LineNumber`, `Line`, `Match`, `ContextBefore`, `ContextAfter`). It reads one line at a time. An inverted hit still carries a `Match`, and that match is unsuccessful. A line with two hits yields two results. `MaxMatches` counts lines, so both hits on a counted line are returned.

A file whose first 8000 bytes contain a NUL byte, and that has no UTF-16/32 BOM, is treated as binary and skipped with no results. This includes UTF-16 and UTF-32 files without a BOM. Unlike grep, no "Binary file matches" line is written.

## ReplaceInFiles

Regex replacements expand `$1` and `${name}`. With `ReplaceInFilesOptions.SimpleMatch`, both the pattern and replacement are literal, so `$0.50 $$` stays exactly as written. Other options cover `.bak` backup, a per-file replacement limit, case, and `RegexOptions.Multiline` / `Singleline`.

The newline style is CRLF when the first `\n` follows a `\r`, otherwise LF. A file with no `\n` at all that contains `\r` uses CR. The file is matched after `\r\n` is folded to `\n` (or, for a CR file, `\r` to `\n`), then written back in the detected style. A lone `\r` in an LF or CRLF file stays a literal character, so a pattern can match it. When the text changes, the whole file is written in the detected style, so a file with mixed newlines comes out uniform. A byte-order mark is kept. A file with no BOM is written as UTF-8 without one. A trailing newline is kept when the file had one. CRLF and LF sequences in the replacement are written in the detected style.

Decoding is strict. A file that is not valid text in its detected encoding (for example Latin-1 bytes in a file with no BOM) is never rewritten: `Direct.ReplaceInFiles` throws `InvalidDataException` with the path in the message. A replacement that leaves text the encoding cannot write, such as half of a surrogate pair, fails the same way with `replacement produced invalid utf-8 text`. A UTF-8 or no-BOM file that contains a NUL byte is binary and is skipped: zero replacements, `Changed` false, no write. A UTF-16 or UTF-32 file without a BOM contains NUL bytes, so it is also treated as binary and skipped silently. Add a BOM to such a file to have it edited or searched.

`Direct.ReplaceInFiles` returns one `ReplaceResult` per file, including files that did not change: `Path`, `ReplacementCount`, `Changed`, `BackupPath`. `Changed` is false when the replacement leaves the text identical, so the file is not rewritten and its mtime stays. A backup is `path.bak`, and only when the text changes.

The write is atomic: a temp file in the same directory, then a move over the original. The temp file is removed if the move fails. A symlink is followed to its final target, like `sed --follow-symlinks`: the target is rewritten (temp file in the target's directory) and the link stays a link. With `Backup`, the `.bak` goes beside the link path that was passed in (`link.bak`), not beside the target, and it is a regular file holding the target's old contents. A hard link is split, because the move replaces the directory entry. The temporary file is created with the target’s Unix mode. Only the Unix mode is copied to the new file; owner, ACLs, and extended attributes are not.

## Tail

`Tail` is a byte-for-byte `tail`. It does not call the system binary. The same slice is produced on Linux, macOS, and Windows. `TailParser.Parse` returns a closed `TailParseResult`. Match the cases in `TimeWarp.Amuru.Native.Text.TailParsing`. Only `Run` carries `TailOptions` and `Operands`. A `UsageError` carries the diagnostic in `Text`. An in-process caller builds `TailOptions` directly and skips the parser. `Commands.Tail` and `Direct.Tail` do not open the process standard input. Pass the stream when an operand reads stdin.

`TailOptions.Measure` is a `TailMeasure`: a unit (lines or bytes), a count, and whether the count starts at the beginning. The default is the last 10 lines. `Headers` is `Auto` (a header only when there is more than one operand), `Never` (`-q`), or `Always` (`-v`). `ZeroTerminated` uses NUL as the line delimiter (`-z`). `Follow` polls files (`-f`). `SaveStream` defaults to on.

### Argument forms

The parser accepts:

- `-N`, `-n N`, `-nN`, `--lines N`, `--lines=N` for the last N lines. A bare `-N` or `+N` is digits only
- no arguments, which reads stdin and keeps the last 10 lines
- `-n +N`, `--lines=+N`, and a bare `+N` to start at line N (1-based). `+0` starts at the first line. A `+` token that is not a count, such as `+1a`, is a file name
- `-c N`, `-cN`, `--bytes N`, `--bytes=N`, and `-c +N` for bytes. A leading `-` on the number means from the end
- size suffixes: `b` is 512, `K` / `KiB` is 1024, `KB` is 1000, and the same pattern for M, G, T, P, E, Z, and Y. A count that overflows saturates
- `-q` / `--quiet` / `--silent`, `-v` / `--verbose`, `-z` / `--zero-terminated`
- `-f` / `--follow` / `--follow=descriptor`
- bundled short flags, such as `-fn 20` and `-qn 5`
- file operands before or after options. `-` is stdin. `--` ends options
- a repeated option keeps the last value

`--help` and `--version` return `Help` and `Version` respectively and stop the parse. Tail does not print help or a version string.

An unknown option is an error that lists the supported forms. `-F`, `--follow=name`, `--pid`, and `-s` / `--sleep-interval` are errors that name the missing behavior. Nothing falls through to another `tail`.

### Slice

The slice is bytes. A final line with no newline counts as a line. Binary input is copied unchanged. A seekable stream is sliced from its current position through its end. For a last-N request over more than 8192 reported bytes, Tail seeks from the end of that range and does not read the range whole. A from-start request reads forward from the current position and does not buffer the skipped prefix.

Several operands print headers of the form `==> name <==`. A blank line separates a header from the previous operand. Stdin is named `standard input`. `-q` suppresses headers. `-v` prints them even for one operand. With no flag, headers appear only when there is more than one operand.

A missing file writes `tail: cannot open '<path>' for reading: No such file or directory` and continues. Permission denied and a directory use the same shape an agent expects from GNU tail. The exit code is 1 when any operand fails, and 0 otherwise.

`TailOutput.Stdout` and `Stderr` are the exact bytes. `StdoutText` is the UTF-8 view of those bytes.

### Saved stdin

When stdin cannot be seeked (a pipe), the request is the last N lines, `SaveStream` is on, and follow is off, Tail copies the pipe into `<temp>/tw-agent-streams/<user>/` while it builds the slice. The file name carries a UTC stamp, the process id, and a random suffix. On Unix, when this process creates the shared parent `<temp>/tw-agent-streams`, that directory is mode `01777` so each user can create a folder under it. Tail creates the per-user folder with mode `0700` and leaves existing folder permissions unchanged. The saved file has mode `0600`. Creating the folder, setting those modes, writing the cleanup stamp, and writing the copy are best effort. When one of them fails, Tail still prints the slice, deletes a partial copy, and writes no note. Closing the copy is part of that path: a flush during close does not become an error and does not skip later operands.

If lines were dropped, stderr gains one line:

```text
tail: showed last N of M lines; full output: <path>
```

stdout stays the slice alone, so a capture of stdout does not include the note. If nothing was dropped, the file is deleted and stderr is unchanged. The copy stops at `SaveLimit` (64 MiB unless the caller sets another positive limit) and the note then ends with `(stopped at 64 MiB)`. Only files matching the full saved-stream name in that folder last written more than 24 hours ago are deleted, and that check runs at most once an hour.

### Follow

`-f` prints the initial slice, then polls each regular file until the cancellation token fires or an output write fails. A failed write during polling propagates `IOException` to the caller of `Direct.Tail`. Bytes appended after the slice are written. When headers are on and those bytes come from a different file than the previous output, Tail writes that file's header first. When a file shrinks, stderr gets `tail: <path>: file truncated` and the new contents are written from the start. The poll interval is `FollowInterval` (one second unless the caller changes it). The command line cannot set it. A pipe is read until it closes and is not polled. Follow of a file requires a cancellation token. Rotation (`-F`), `--pid`, and `-s` are rejected by the parser.
