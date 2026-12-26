# Publish Release builds of the packages instead of Debug

## Description

Every published `TimeWarp.Amuru` and `TimeWarp.Amuru.Tools` package that was checked contains Debug builds, and so does the packed analyzer. Consumers run unoptimized code. Pack only Release builds, and test the same build that ships.

This is recommendation T1 of the [repository review 173](../../in-progress/173-repository-review-of-timewarp-amuru/repo-review/recommendations.md), finding `RR-build-01`.

## Evidence

Read on master on 2026-12-25:

- `dev workflow` builds the solution in Release (`tools/dev-cli/endpoints/build-command.cs:39`). That writes both packages to `artifacts/packages`.
- `dev test` then runs `run-tests.cs` without a configuration (`tools/dev-cli/endpoints/test-command.cs:44-47`), so it builds in Debug.
- The tests reference both projects (`tests/timewarp-amuru/Directory.Build.props:14-15`). `GeneratePackageOnBuild` is always true: in the root `Directory.Build.props:14` and again in both csproj files, line 8. The Debug build writes packages with the same names over the Release ones.
- CI uploads that folder and the release publishes it. The release check compares file names only, so it does not notice.

The review found `Debug` in every version of both packages in this machine's NuGet cache, from 1.0.0 to 3.0.0-beta.18. How much time the Debug code costs consumers was not measured.

timewarp-nuru had the same defect and fixed it in its task 503. See the comment above `GeneratePackageOnBuild` in its `source/Directory.Build.props`.

## Requirements

- Set `GeneratePackageOnBuild` only when the configuration is `Release`, as timewarp-nuru does.
- Delete the unconditional line in both csproj files. It would override the condition.
- Run the tests in Release, with `.WithConfiguration("Release")` in `dev test`.

## Checklist

- [x] Pack only in Release, and delete the two csproj lines
- [x] Run `dev test` in Release
- [x] Run the build and then the tests, and confirm that both packages and the packed analyzer hold Release DLLs
- [x] Confirm that a Debug build writes no package

## Notes

- A release check that refuses a Debug DLL belongs in timewarp-nuru. That is recommendation T33 of the review, which is not decided yet.

## Session

- Created: c83e423b-394b-4f0a-9583-af70dfdd65e9 (2026-12-25)
