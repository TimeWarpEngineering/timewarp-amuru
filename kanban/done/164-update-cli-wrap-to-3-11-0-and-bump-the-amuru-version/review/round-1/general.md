# Round 1 — general
**Date:** 2026-12-10
**Scope reviewed:** branch `task/164-update-cli-wrap-to-3-11-0-and-bump-the-amuru` vs `master` (commits 34da93a, 01d4e8e, 9d14036)

## Summary

The change pins CliWrap at 3.12.0 in `Directory.Packages.props`, raises `<Version>` in
`source/Directory.Build.props` from `3.0.0-beta.13` to `3.0.0-beta.14`, and updates the
CliWrap version named in the `command-result.cs` Design comment and in
`documentation/developer/reference/command-execution.md`. The doc also gains one sentence on
CliWrap 3.12's `KillOnParentExit` and parent-exit cancellation. No call site changed. Risk is low.

Against the original task: the card asks for the newest stable CliWrap 3.x that
`ganda nuget outdated` offers. That is 3.12.0, so moving past the 3.11.0 in the title is what
the card asks for. The `## Goal (implementer restatement)` matches the card: pin, version bump,
clean build, CliWrap execution tests, verify-samples, nothing outdated, no release. No misread.

Checks made by reading:

- No stale `3.10.5` remains in source or developer docs. The one left is in
  `documentation/release-notes/3.0.0-beta.1.md`, which is historical and correct as written.
- `CommandEvent` became a closed class in CliWrap 3.12. Amuru only consumes it
  (`command-result.cs:542-1038`, `command-result.timeout.cs:61-164`) through `is` type tests
  and by constructing the existing `StandardOutputCommandEvent` / `StandardErrorCommandEvent`
  subclasses. Nothing derives from it, and no switch relies on exhaustiveness. No break.
- No CliWrap type appears in Amuru's public surface (`IAsyncEnumerable<string>` and Amuru
  result types are returned), which matches the `## Results` claim that the PublicAPI files
  are unchanged.
- The release-notes folder skips several betas (8, 10–13), so the missing beta.14 note is not
  a convention gap. The release itself is out of scope.

Recorded gates: `## Results` / `### How to validate` record a clean `./bin/dev build`
(0 warnings, 0 errors), 13 CliWrap-path runfiles passing individually, `verify-samples`,
`check-version`, and `ganda nuget outdated --no-cache` up to date. The full suite is left to
CI with a stated reason. That covers a dependency bump with no code change.

No commands beyond read-only inspection (`git diff`, `git log`, grep) were run.

## Issues

None.

Observation (not a finding): CliWrap 3.12 now kills children when the parent exits on .NET 11.
A consumer that used Amuru to start a process meant to outlive its parent would see that
change. The implementer recorded it in `## Results` and the developer reference, which is the
right place for the next release note to pick it up.
