# Update CliWrap to 3.11.0 and bump the Amuru version

## Description

`ganda nuget outdated` on master (2026-12-10) reports one package behind: CliWrap
3.10.5 -> 3.11.0, a minor update. CliWrap is a library dependency of
`source/timewarp-amuru/timewarp-amuru.csproj`, so it reaches consumers. Update it in
`Directory.Packages.props`, fix whatever the new version breaks, and bump the Amuru version
so the result can be released.

If a newer stable CliWrap 3.x has shipped by the time this is worked, take the newest one
`ganda nuget outdated` offers. Take any other package it then lists as outdated as well.

## Requirements

- `ganda nuget outdated` reports nothing outdated when the task is done.
- `source/Directory.Build.props` `<Version>` goes from `3.0.0-beta.13` to `3.0.0-beta.14`.
  `v3.0.0-beta.13` is already released, so the version check needs the bump.
- Build has 0 warnings and 0 errors, and the full test suite passes.
- Do not cut the release. That waits for an explicit ask.

## Checklist

- [ ] Update CliWrap to 3.11.0 in `Directory.Packages.props`
- [ ] Fix compile errors, obsolete-API warnings, and behavior changes from the update
- [ ] Bump `<Version>` in `source/Directory.Build.props` to `3.0.0-beta.14`
- [ ] `./bin/dev build` clean
- [ ] Full test run passes
- [ ] `./bin/dev verify-samples` passes
- [ ] `ganda nuget outdated` reports nothing outdated

## Session

- Created: c58875ea-bc4f-4051-8530-77dad7f5ab47 (2026-12-10)

## Notes

- This is a minor update, not a patch. Read the CliWrap 3.11.0 release notes for changed or
  obsoleted APIs before fixing call sites, and say in `## Results` what changed for Amuru.
- If a CliWrap type appears in Amuru's public API and its shape changed, record that in
  `## Results` so the release notes can carry it.
