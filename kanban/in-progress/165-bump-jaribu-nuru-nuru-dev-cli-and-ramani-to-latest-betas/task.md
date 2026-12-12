# Bump Jaribu, Nuru, Nuru.DevCli, and Ramani to latest betas

## Description

`ganda nuget outdated` on master (2026-12-12) reports four packages behind, all beta patch
updates:

| Package | Current | Latest | Used by |
|---|---|---|---|
| TimeWarp.Jaribu | 1.0.0-beta.20 | 1.0.0-beta.22 | dev-only: `tests/timewarp-amuru/Directory.Build.props` |
| TimeWarp.Nuru | 4.0.0-beta.21 | 4.0.0-beta.22 | dev-only: `tools/dev-cli/Directory.Build.props` |
| TimeWarp.Nuru.DevCli | 4.0.0-beta.21 | 4.0.0-beta.22 | dev-only: `tools/dev-cli/Directory.Build.props` |
| TimeWarp.Ramani | 1.0.0-beta.29 | 1.0.0-beta.30 | library: `source/timewarp-amuru/timewarp-amuru.csproj` |

Ramani is a library dependency of the shipped Amuru package, so it reaches consumers. The
other three affect only the tests and the dev CLI. Update all four, fix whatever the new
versions break, and bump the Amuru version so the result can be released.

If newer versions have shipped by the time this is worked, take the newest ones
`ganda nuget outdated` offers. Take any other package it then lists as outdated as well.

## Requirements

- `ganda nuget outdated` reports nothing outdated when the task is done.
- `source/Directory.Build.props` `<Version>` goes from `3.0.0-beta.14` to `3.0.0-beta.15`.
  `v3.0.0-beta.14` is already released, so the version check needs the bump.
- Build has 0 warnings and 0 errors, and the full test suite passes.
- Do not cut the release. That waits for an explicit ask.

## Checklist

- [ ] Update TimeWarp.Jaribu, TimeWarp.Nuru, TimeWarp.Nuru.DevCli, and TimeWarp.Ramani to the newest versions `ganda nuget outdated --no-cache` offers
- [ ] Fix compile errors, obsolete-API warnings, and behavior changes from the updates
- [ ] Bump `<Version>` in `source/Directory.Build.props` to `3.0.0-beta.15`
- [ ] `./bin/dev build` clean
- [ ] Tests pass
- [ ] `./bin/dev verify-samples` passes
- [ ] `ganda nuget outdated` reports nothing outdated

## Session

- Created: dfb71e8d-9d74-4169-b55d-fe232a9f610d (2026-12-12)

## Notes

- Nuru and Nuru.DevCli move together; the dev CLI is built from them, so rebuild `bin/dev`
  after the bump and confirm it still runs.
- Say in `## Results` what, if anything, the Ramani update changed for Amuru consumers.
