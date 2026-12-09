# Update all outdated NuGet packages and bump the Amuru version

## Description

`ganda nuget outdated` on master (2026-12-09) reports seven packages behind, all patch-level.
Update every one in `Directory.Packages.props`, fix whatever the new versions break, and bump
the Amuru version so the result can be released.

| Package | Current | Target | Use |
|---------|---------|--------|-----|
| CsCheck | 5.0.1 | 5.0.2 | tests |
| Microsoft.CodeAnalysis.NetAnalyzers | 11.0.100 | 11.0.101 | analyzers |
| Microsoft.Extensions.Hosting | 11.0.0 | 11.0.1 | tests |
| ModelContextProtocol | 2.4.0 | 2.4.1 | tests |
| NuGet.Versioning | 8.0.0 | 8.0.1 | library (timewarp-amuru-tools) |
| TimeWarp.Ramani | 1.0.0-beta.28 | 1.0.0-beta.29 | library (timewarp-amuru) |
| TimeWarp.Terminal | 2.0.0-beta.7 | 2.0.0-beta.8 | library (timewarp-amuru) |

If a newer version of any package has shipped by the time this is worked, take the newest
one `ganda nuget outdated` offers on the same line (stable patch, or the next beta for the
TimeWarp betas).

## Requirements

- `ganda nuget outdated` reports nothing outdated when the task is done.
- `source/Directory.Build.props` `<Version>` goes from `3.0.0-beta.12` to `3.0.0-beta.13`.
  `v3.0.0-beta.12` is already released, so the version check needs the bump.
- Build has 0 warnings and 0 errors, and the full test suite passes.
- Do not cut the release. That waits for an explicit ask.

## Checklist

- [ ] Update the seven packages in `Directory.Packages.props`
- [ ] Fix compile errors and new analyzer findings from the updated packages
- [ ] Bump `<Version>` in `source/Directory.Build.props` to `3.0.0-beta.13`
- [ ] `./bin/dev build` clean
- [ ] Full test run passes
- [ ] `./bin/dev verify-samples` passes
- [ ] `ganda nuget outdated` reports nothing outdated

## Session

- Created: c58875ea-bc4f-4051-8530-77dad7f5ab47 (2026-12-09)

## Notes

- TimeWarp.Ramani beta.28 renamed public names (`MachineStep.Outcome` became
  `MachineStepOutcome`, among others) and broke the build on task 162. Expect beta.29 and
  Terminal beta.8 to carry source-breaking renames too; fix call sites in `source/` and `tests/`.
- NetAnalyzers 11.0.101 may raise new diagnostics. Fix the code; do not suppress.
