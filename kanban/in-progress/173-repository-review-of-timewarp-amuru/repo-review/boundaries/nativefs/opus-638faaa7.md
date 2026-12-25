# Boundary review: nativefs

- Reviewer: claude-opus-5-6 / 638faaa7-552b-4fd1-90f9-49bc12253ba3
- Snapshot: `5fd887f`, read in the source checkout
- Scope: the `nativefs` row in `scope.md` (`native/file-system/`, `native/aliases/`, `native/path-resolver.cs`)
- Method: code reading, a search for callers, and one scratch run. No build, test, or audit was run in the repository.

The scratch run checked one suspected bug, RR-nativefs-02, because it depends on what .NET does with a move the
system refuses. It ran in a temporary folder against the published 3.0.0-beta.18 package. `git diff v3.0.0-beta.18`
is empty for `native/file-system/`, so that package has the same code.

Paths starting with `native/` are under `source/timewarp-amuru/`. "Org callers" means the `master` checkouts under
`/home/steve/worktrees/github.com/TimeWarpEngineering/` on this machine, searched on 2026-12-23. Those repositories
are evidence only and were not reviewed.

This is the same model as the earlier boundary reviewers, in a separate session. The findings index and the `build`
review were read before this unit, so agreement with those reviews is not independent.

## Who uses this code

- **File commands and Bash aliases: no org caller.** No org repository outside this one calls `Commands`, `Direct`, or
  `Bash` for a file operation. `timewarp-nuru/runfiles/Directory.Build.props:15` imports the namespace, but no call to
  its `Commands` or `Direct` members was found.
- **`FindItem`, `FindCriteria`, the directory walk, and the glob matcher:** used inside this package by `native/text/`.
- **`PathResolver`:** used by `timewarp-architecture` (three places) and `timewarp-nuru` (two places).

Because nothing calls the file commands today, every Violation below is marked `constructed`. The defects are in the
code. What is missing is a caller that reaches them. RR-nativefs-10 asks whether to keep the commands at all, and it
should be decided before anyone fixes the others.

## Summary

| ID | Kind | Title |
|----|------|-------|
| RR-nativefs-01 | Violation | A recursive copy with a wildcard flattens the tree and can overwrite files (constructed) |
| RR-nativefs-02 | Violation | Moving or copying a folder into itself fills the source with nested copies (constructed) |
| RR-nativefs-03 | Violation | A folder move to another disk deletes the links it did not copy (constructed) |
| RR-nativefs-04 | Violation | Force remove changes the mode of hard-linked files outside the tree (constructed) |
| RR-nativefs-05 | Violation | A wildcard in a folder name finds nothing and reports success (constructed) |
| RR-nativefs-06 | Violation | `Commands` errors can name a path that is not the problem (constructed) |
| RR-nativefs-07 | Violation | `C:\*.txt` searches the current directory instead of the drive root (constructed) |
| RR-nativefs-08 | Violation | A rename that changes only letter case does nothing on Windows (constructed) |
| RR-nativefs-09 | Violation | `Touch` can empty a file that another process just wrote (constructed) |
| RR-nativefs-10 | Opportunity | Delete the file commands and aliases that no org repository calls |
| RR-nativefs-11 | Opportunity | Keep one name for each operation |
| RR-nativefs-12 | Opportunity | Make the `Direct` listings synchronous and write each one once |
| RR-nativefs-13 | Opportunity | Send every command through the shared error mapper |
| RR-nativefs-14 | Opportunity | Use one directory walk that reports an unreadable folder and continues |
| RR-nativefs-15 | Opportunity | Describe an item's type with `ItemType`, not three bools |

## Findings

### RR-nativefs-01

**Violation, constructed.** A recursive copy with a wildcard flattens the tree and can overwrite files.

- **Location:** `native/file-system/direct/direct.copy-item.cs:73-108`
- **Trigger (constructed, no org caller):** `Direct.CopyItem("src/*", "dest", recursive: true)`, the counterpart of
  `cp -r src/* dest`.
- **Evidence:** `recursive` is used for two things. It makes the wildcard match at every depth, and it allows folders to
  be copied. So for `src/a/x.txt`:
  1. `src/a` matches and is copied whole, to `dest/a/x.txt`.
  2. `src/a/x.txt` also matches, and is copied to `dest/x.txt`, because the target uses only the file name.
- **Impact:** the destination gets extra copies of every nested file.
  - Without `overwrite`, two files with the same name stop the copy part way with "already exists".
  - With `overwrite`, the last one wins. A nested `readme.md` can replace the top-level one, with no error.
  - `src/*.txt` with `recursive` also picks up nested files that `cp -r` would not.
  - A matched link is followed and copied, although the Design says links are not followed or copied.
- **Fix:** match at every depth only when the pattern contains `**`. Skip matched links, as `CopyDirectory` does.
  For `**`, copy files only and keep each file's path relative to the search root.
- **Recurrence:** a test that copies `src/*` recursively and compares the whole destination tree. The only wildcard copy
  test is one flat folder without `recursive` (`commands.copy-item.cs`, `Glob_Should_CopyMatchingFiles`).

### RR-nativefs-02

**Violation, constructed.** Moving or copying a folder into itself fills the source with nested copies.

- **Location:** `native/file-system/direct/direct.copy-item.cs:112-140`;
  `native/file-system/direct/direct.move-item.cs:95-103`
- **Trigger (constructed, no org caller):** `MoveItem("a", "a/b")`, `MoveItem("a", "a/")`, or
  `CopyItem("a", "a/b", recursive: true)`.
- **Evidence:**
  - `CopyDirectory` creates the destination first and then lists the source, so it finds the folder it just created
    and copies that too, without end.
  - `MoveItem` gets there because it treats any `IOException` from the system move as "different disk" and starts a
    copy.
  - **Measured:** `Direct.MoveItem(a, a/b)` on a folder with one small file ended in `PathTooLongException` and left
    2,033 files under the source.
- **Impact:** every file in the folder is copied about two thousand times. A large folder fills the disk first. `cp` and
  `mv` refuse this request.
- **Fix:** before any copy or move, refuse a destination that is the source or lies below it.
- **Recurrence:** one test each for copy and move that checks for the error and an unchanged source.

### RR-nativefs-03

**Violation, constructed.** A folder move to another disk deletes the links it did not copy.

- **Location:** `native/file-system/direct/direct.move-item.cs:95-103`; `native/file-system/direct/direct.copy-item.cs:122-137`
- **Trigger (constructed, no org caller):** moving a folder that contains symbolic links from `/tmp` to `/home`. The disk
  layout is real: on this machine `/tmp` is `tmpfs` and `/home` is `btrfs`.
- **Evidence:**
  - Across disks the system move fails, so the code copies the folder and then deletes the source.
  - The copy skips every link, and the recursive delete then removes them. No error is reported.
  - The Design records that links are skipped, and warns about partial copies. It does not say that links are lost.
  - Task 112 already treated the same outcome as data loss: its round 1 M4 fixed skipped dotfiles for this reason.
- **Related:** the same fallback runs for any `IOException`, including a missing parent folder. A folder move then creates
  the parent and copies, while a file move with a missing parent throws (`:66-70`).
- **Impact:** a folder with links, such as `node_modules/.bin`, arrives incomplete and the original is gone.
- **Fix:** recreate links in the fallback copy, using `LinkTarget`. Check for the missing parent before the move. Delete
  the fallback in `MoveFile` (`:76-80`), because `File.Move` already works across disks.
- **Recurrence:** a test that calls the fallback copy directly on a folder with a file link and a folder link. That needs
  no second disk.

### RR-nativefs-04

**Violation, constructed.** Force remove changes the mode of hard-linked files outside the tree.

- **Location:** `native/file-system/direct/direct.remove-item.cs:22-26`, `:63-74`
- **Trigger (constructed, no org caller):** on Linux, `RemoveItem(clone, recursive: true, force: true)` on a local
  `git clone`. Git hard-links object files in a local clone, and they are read-only (198 of 200 sampled in this
  repository's store have mode 444).
- **Evidence:** the code makes each read-only file writable before deleting it. A hard link shares its mode with every
  other name of the same file, so the file in the original repository becomes writable. The Design says force must not
  reach files outside the tree, and tests check that for symbolic links only.
- **Not measured:** the same step should also make `force` fail on a file owned by another user, where a plain remove
  succeeds. .NET would report such a file as read-only, and changing its mode is not permitted. A run against a
  root-owned file in a user-owned folder would settle it.
- **Impact:** protection is removed from files the caller did not name.
- **Fix:** clear the read-only flag on files only on Windows. On Unix, deleting a file needs write access to its folder,
  not to the file. Keep the folder part of the walk.
- **Recurrence:** a Unix test that removes one hard link with `force` and checks the mode of the other.

### RR-nativefs-05

**Violation, constructed.** A wildcard in a folder name finds nothing and reports success.

- **Location:** `native/file-system/direct/direct.get-child-item.cs:32`;
  `native/file-system/commands/commands.get-child-item.cs:26`; `native/file-system/direct/direct.copy-item.cs:73`
- **Trigger (constructed, no org caller):** `Commands.GetChildItem("src/*/readme.md")`.
- **Evidence:** the path splits into root `src` and pattern `*/readme.md`. The walk goes below the first level only when
  the pattern contains `**`, so it never reaches an entry with two path parts. The matcher itself supports such
  patterns, as its Design says.
- **Impact:** the listing is empty with exit code 0, so a script concludes that no file exists. `CopyItem` reports "Path not
  found".
- **Fix:** walk as many levels as the pattern has parts, or without a limit for `**`.
- **Recurrence:** a listing test with a wildcard in a middle folder.

### RR-nativefs-06

**Violation, constructed.** `Commands` errors can name a path that is not the problem.

- **Location:** `native/file-system/commands/commands.shared.cs:51-65`;
  `native/file-system/commands/commands.move-item.cs:15`; `native/file-system/commands/commands.copy-item.cs:20`
- **Trigger (constructed, no org caller):** `Commands.MoveItem("a.txt", "missing/a.txt")` when `a.txt` exists.
- **Evidence:** `Fail` receives only the source path and replaces the exception text with a fixed phrase. The result is
  `MoveItem: a.txt: No such file or directory`, although the missing path is `missing`. The exception named the right
  path. The same happens when the destination is not writable, and when `FindItem` meets an unreadable subfolder: the
  message names the search root.
- **Impact:** the message sends the reader to the wrong file.
- **Fix:** report the exception's own message. The `Direct` methods already put the path in it.
- **Recurrence:** a test that moves a file to a missing folder and checks that the error names that folder.

### RR-nativefs-07

**Violation, constructed.** `C:\*.txt` searches the current directory instead of the drive root.

- **Location:** `native/file-system/glob-matcher.cs:39-44`
- **Trigger (constructed):** on Windows, a wildcard directly under a drive root.
- **Evidence:** the split gives the root `C:` without a slash. Windows reads `C:` as "the current directory on drive C",
  and `Path.GetFullPath` follows that rule. The code handles the Unix root `/` but not this case.
- **Impact:** a listing or copy works on the wrong folder without an error.
- **Fix:** keep the slash when the root is a drive letter and a colon.
- **Recurrence:** a test of `SplitGlobPath("C:/*.txt")`. It is a text function, so the test runs on any system. The
  glob matcher has no direct tests.

### RR-nativefs-08

**Violation, constructed.** A rename that changes only letter case does nothing on Windows.

- **Location:** `native/file-system/direct/direct.move-item.cs:29-34`
- **Trigger (constructed):** `MoveItem("Readme.md", "readme.md")` on Windows.
- **Evidence:** the two paths are compared without case, found equal, and the method returns. `File.Move` can do this
  rename.
- **Impact:** the caller is told that the rename worked. The kebab-case file name rule makes this rename a likely one.
- **Fix:** compare with exact case. For a folder, skip the "destination is an existing folder" step when source and
  destination differ only in case.
- **Recurrence:** a Windows-only test, which needs a Windows CI job to run.

### RR-nativefs-09

**Violation, constructed.** `Touch` can empty a file that another process just wrote.

- **Location:** `native/file-system/direct/direct.new-item.cs:56-62`
- **Trigger (constructed, no org caller):** another process creates the file between the `File.Exists` check and
  `File.WriteAllBytes`.
- **Evidence:** `WriteAllBytes` replaces whatever is there. `touch` never changes content.
- **Impact:** the other process loses its data. The time window is very short.
- **Fix:** open the file with `FileMode.OpenOrCreate`, close it, and set the time. This also removes the branch.
- **Recurrence:** the single open call leaves no gap between check and write.

### RR-nativefs-10

**Opportunity.** Delete the file commands and aliases that no org repository calls.

- **Location:** `native/file-system/commands/`; `native/file-system/direct/`; `native/file-system/item-property.cs`;
  `native/aliases/bash.cs`
- **Evidence:**
  - No org caller was found (see **Who uses this code**).
  - The commands, `Direct` methods, and aliases are about 1,450 source lines and about 2,300 test lines.
  - Nine Violations sit in this code. Four of them can lose or change data.
  - .NET already has most of these operations: `File.Move`, `File.Copy`, `Directory.CreateDirectory`, `File.Exists`,
    `Directory.Delete`. The parts it lacks are where the defects are.
- **Keep:** `PathResolver`, which two org repositories use, and `FindItem`, `FindCriteria`, the walk, and the glob
  matcher, which `native/text/` uses.
- **Fix:** delete the rest, or name the org script that will use it and fix 01 to 09. Of the violations, only 07 touches
  kept code (`glob-matcher.cs`), and `SplitGlobPath` goes too, because only the deleted commands use it.
- **Against an earlier decision:** task 127 (2026-10-07) decided to "keep Native scoped to file-system (112) and text
  (021)". The same task archived four other native command groups because they had no callers, and asked for "the concrete
  consumer that needs it" before any comes back. The file commands do not meet that test today.
- **Decision needed:** whether to reverse that part of task 127 is a product choice for Steven. The code cannot settle it.
- **Boundary note:** `bash.cs` also holds the `Grep`, `Sed`, and `Tail` aliases for `native/text/`. They have no org caller
  either, but `nativetext` should confirm before the file goes.
- **Recurrence:** none needed after a deletion.

### RR-nativefs-11

**Opportunity.** Keep one name for each operation.

- **Location:** `native/aliases/bash.cs`; the alias members in `native/file-system/commands/` and
  `native/file-system/direct/`
- **Applies if** RR-nativefs-10 keeps the commands.
- **Evidence:** copying a file has six public names: `Commands.CopyItem`, `Commands.Cp`, `Direct.CopyItem`, `Direct.Cp`,
  `Bash.Cp`, and `Bash.CpDirect`. The copies have already drifted: `Commands.Ls` takes `recursive`, `pattern`, and
  `exclude`, while `Bash.Ls` takes only a path. `Bash.CatDirect` and `Direct.Cat` drop the cancellation token.
- **Fix:** delete the short names from `Commands` and `Direct`, and keep `Bash` as the one place for aliases.
- **Recurrence:** the public API file shows any new alias in review.

### RR-nativefs-12

**Opportunity.** Make the `Direct` listings synchronous and write each one once.

- **Location:** `native/file-system/direct/direct.get-child-item.cs:21-45`; `native/file-system/direct/direct.find-item.cs:15-37`;
  `native/file-system/commands/commands.get-child-item.cs:24-40`; `native/file-system/commands/commands.find-item.cs:18-31`
- **Evidence:** the walk underneath is synchronous. The `Direct` methods only wrap it and call `Task.Yield()` after each
  entry, which schedules the rest of the loop again for every file. The `Commands` methods cannot call an async listing
  without blocking, so each repeats the same loop.
- **Impact:** two copies of each listing. The cost of one scheduling step per file is a hypothesis; timing `FindItem`
  against a plain loop on a large folder would settle it.
- **Fix:** return `IEnumerable<FileSystemInfo>` from `Direct` and let `Commands` call it. Callers stop when they want, so
  the token can go as well. `native/text/text-files.cs:258` needs a matching change.
- **Recurrence:** none needed.

### RR-nativefs-13

**Opportunity.** Send every command through the shared error mapper.

- **Location:** `native/file-system/commands/commands.get-content.cs:21-54`;
  `native/file-system/commands/commands.remove-item.cs:21-69`; `native/file-system/commands/commands.set-location.cs:23-55`
- **Evidence:** `Invoke` in `commands.shared.cs` was added so that all commands share one mapping. These three still have
  their own catch blocks. One has drifted: `GetContent` on a file in a missing folder prints .NET's long message, where
  every other command prints "No such file or directory".
- **Fix:** replace the three bodies with a call to `Invoke`. About 90 lines and three warning suppressions go away. Make
  the RR-nativefs-06 fix in the same place.
- **Recurrence:** with one mapper, a new command has nothing to copy.

### RR-nativefs-14

**Opportunity.** Use one directory walk that reports an unreadable folder and continues.

- **Location:** `native/file-system/file-system-walk.cs:193-219`; `native/file-system/file-system-walk.cs:79-82`, `:108-110`,
  `:237-239`; `native/text/text-files.cs:201-248`, `:280-289`
- **Evidence:**
  - This walk throws at the first folder it cannot read, or that disappears while it runs. `Commands.FindItem` then
    returns no output at all, even for the files it had already found.
  - `native/text/` needed a walk that continues, so it has a second one that yields the error as an item.
  - The rule "a pattern without a slash or `**` matches the file name only" is written four times across the two files.
- **Impact:** two walks to keep in step. One unreadable folder hides every result, where `find` prints what it can and
  reports the rest.
- **Fix:** keep one walk that yields either an entry or an error with its path. `Direct` throws on the error item, and
  `Commands` writes it to stderr with exit code 1. Move the name-only rule into `GlobMatcher`.
- **Recurrence:** one walk and one rule leave nothing to drift.
- **Boundary note:** the second walk belongs to `nativetext`. Only lines 190 to 290 of that file were read here.

### RR-nativefs-15

**Opportunity.** Describe an item's type with `ItemType`, not three bools.

- **Location:** `native/file-system/item-property.cs:29-35`; `native/file-system/direct/direct.get-item-property.cs:54-57`
- **Applies if** RR-nativefs-10 keeps the commands.
- **Evidence:** `Exists` is always true, because a missing path throws. `IsFile` and `IsDirectory` are always opposites, and
  the package already has an `ItemType` enum. `IsReparsePoint` repeats a bit of `Attributes`.
- **Fix:** replace the first three with one required `ItemType` property, and delete `IsReparsePoint`.
- **Recurrence:** the enum cannot hold "both" or "neither".

## Rules checked

- **Force remove does not follow symbolic links** (Design, task 104): holds for the root, folders, and files, with tests
  for each. Hard links are RR-nativefs-04.
- **A recursive copy includes hidden files:** holds. The shared listing options skip nothing, and a test covers dotfiles.
- **A folder move never replaces an existing folder** (task 112 M2): holds, with a test.
- **`TestPath` rejects an unknown item type** (task 112 M1): holds, with a test.
- **`PathResolver` returns only executable files on Unix:** holds, with a test. An empty `PATH` entry is skipped, so the
  current directory is never searched by accident. No finding.
- **`Bash` aliases call the member they name:** each one was compared with its target. No finding beyond RR-nativefs-11.

## Evidence gaps

- **Should `exclude` skip a folder's contents?** `GetChildItem(recursive: true, exclude: "bin")` hides the `bin` entry and
  still lists everything inside it. No Design, test, or task says which is meant. The rule would live in the Design of
  `file-system-walk.cs`.
- **Is a broken link a path that exists?** The Design of `commands.test-path.cs` says it matches `test -e`, which answers
  no. As far as I know, `File.Exists` answers yes on Unix. That was not run. One test with a broken link would settle it.

## Leads for other boundaries

Not findings, and no ids.

- `nativetext`: the second directory walk and the repeated name-only rule (RR-nativefs-14).
- `docs`: `documentation/conceptual/architectural-layers.md` and
  `documentation/developer/progressive-enhancement-pattern.md` describe this namespace. Check them after a decision on
  RR-nativefs-10.

## Coverage

| Files | Status |
|-------|--------|
| `native/file-system/`, `native/aliases/`, `native/path-resolver.cs`, all 30 files | examined, read in full |
| Tests: `path-resolver.cs`; `file-system/` `bash-aliases`, `commands.copy-item`, `commands.move-item`, `commands.get-child-item`, `commands.find-item`, `direct.copy-item`, `direct.move-item`, `direct.get-child-item`, `direct.remove-item` | examined, read in full |
| The other 14 test files in `file-system/` | sampled, test names only (budget) |
| `native/text/text-files.cs` | lines 190 to 290, as a consumer |
| Kitchens of tasks 104 and 112 | read for intent |

40 files were read in full, which is the budget.

Status: complete
