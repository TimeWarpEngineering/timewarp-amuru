## Goal (implementer restatement)

Check the arguments of every DotNet builder against the pinned SDK.

- RR-dotnet-12: Test the arguments of every builder that is left against the pinned SDK.
- For commands dotnet parses itself, set every option plus one that does not exist, and expect only the invented one to be refused.
- For commands that go to MSBuild, run them on a project file with empty targets and expect exit 0.

## Session

Read task 173 decisions, T22, disposition and RR-dotnet-12. Checked the remaining surface after task 193.

The repository pin selected SDK 11.0.101. The initial extension of cli-smoke exceeded the 500-line limit, so the new cases live in a standalone runfile. The first runtime pass exposed the NuGet help banner, which says NuGet.CommandLine.XPlat push.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T08:45:20Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session c1d12b14-a607-4e8b-851e-5f8ca5d8a58f, max-turns 120, artifacts verdict.json — 2026-12-26T08:47:57Z

Fix pass 2 addresses M1 through M4. Share the pinned SDK setup, remove the redundant help assertion and tool lookup, and exercise both MSBuild logging and node reuse forms.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T08:58:26Z

## Spec corrections

- "For commands dotnet parses itself, set every option plus one that does not exist, and expect only the invented one to be refused." Use this for parsers that enumerate errors. NuGet locals repeats diagnostics, so compare distinct errors. User secrets stops at the first invalid argument, so append the invented option last.
- The host handles information flags directly. Run each for success. Run and tool run forward arguments. Check the file app's exact argument and process environment, and check that tool run reaches tool lookup.
- New install and uninstall and NuGet push accept unknown switches as package names. An exploratory new install looked up a package named fake and found no templates. Exercise the command-specific help in tests to avoid package operations. For dev-certs, check every emitted flag against help and require the generic rejection for the invented option. The SDK does not name the offending token.

## Results

Added pinned-SDK coverage for the remaining DotNet builders. Empty MSBuild targets let the SDK validate build, clean, restore, pack, publish, test, msbuild and project run options without building a real solution. The other cases check parser diagnostics, application arguments, host flags and command-specific help. Three test files now share the SDK pin and local NuGet setup. MSBuild accepts both binary log forms and both explicit node reuse values. The tool lookup test keeps the forwarded argument, and dev-certs still rejects the invented option.

Review disposition: clean after 2 rounds (effort 2, roster general). Round 1 raised one suggestion (M1) and three nits (M2, M3, M4). Round 2 confirmed all four fixed and raised nothing new. Final counts: 0 open, 4 fixed, 0 wontfix. The record is in `review/review-framework.md`, `review/round-1/` and `review/round-2/`.

### How to validate

Smoke by running the commands below from the checkout. Expect exit zero for each empty-target invocation and only the invented option in distinct parser rejections. The file app must see exactly one forwarded argument and the requested environment variable.

- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.cli-smoke.cs` passed all 11 tests.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.validation.cs` passed all 8 tests.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.sdk-options.cs` passed all six tests.
- `dot-net.sdk.shared.cs` has no standalone guard. Each of the three runfiles compiles it through `#:include`.
- `dotnet run --file tests/timewarp-amuru/multi-file-runners/task-194.cs` passed 25 of 25 in aggregate mode. To repeat, use a temporary entry point beside run-tests.cs with `#:property AssemblyName=run-tests` and a Purpose region. Call `ClearRegisteredTests()`, register only `DotNet_.CliSmoke_Given_`, `DotNet_.Validation_Given_` and `DotNet_.SdkOptions_Given_` with `RegisterTests<T>()`, then return `await RunAllTests()`. The temporary file was removed. CI runs the full suite.
- `ganda repo audit --fix` passed all 45 checks with zero warnings.

## Review

- Round 1: Blocked — open M1, M2, M3, M4
- Round 2: Done
