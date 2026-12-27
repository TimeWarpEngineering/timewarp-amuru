## Session
- Implementation by Codex on 2026-12-28 for wave 20261227T201055Z-924303.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T22:21:44Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session f4bc0caa-5c5e-437b-abbc-2f315598d31c, max-turns 80, artifacts verdict.json — 2026-12-27T22:24:09Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-27T22:26:07Z
- Implement oracle: implement-fix-3 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-27T22:33:02Z

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-amuru.
- Filter: TimeWarp.*
- Outdated:
- TimeWarp.Ramani 1.0.0-beta.36 -> 1.0.0-beta.38 (library: source/timewarp-amuru/timewarp-amuru.csproj has no PrivateAssets=all)
- TimeWarp.Terminal 2.0.0-beta.10 -> 2.0.0-beta.11 (library: source/timewarp-amuru-tools/timewarp-amuru-tools.csproj has no PrivateAssets=all; a dev-only reference does not relax this pin)
- TimeWarp.SourceGenerators 1.0.0-beta.23 -> 1.0.0-beta.24 (dev-only: PrivateAssets=all on Directory.Build.props)
- Bump the dev-only pins in this same task, so one release carries them.
- After the bump, build.
- Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`.
- When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff.
- Hand-fix only the ids it reports with no code fix and the sites it leaves.
- Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
- Edit Directory.Packages.props in this repo only.
- Version: set <Version> in source/Directory.Build.props from 3.0.0-beta.19 to 3.0.0-beta.20 in this pull request.
- The prerelease suffix is -beta.N, never +beta.N.
- The wave releases it after merge.

## Results

Refresh Ramani to 1.0.0-beta.38 and Terminal to 2.0.0-beta.11 for both Amuru packages' shared 3.0.0-beta.20 release. Update the private SourceGenerators dependency to 1.0.0-beta.24. Promote the API changes already released in beta.19 into both shipped baselines and reset both unshipped files to the nullable header. Update the command completion test harness to raise cancellation and strict timeout exceptions after Ramani commits the transition. This preserves terminal states and refusal reasons under beta.38.

### How to validate

- Smoke — `./bin/dev build` passed with zero warnings and zero errors. Both beta.20 packages built cleanly after the M1 promotion and again on fix pass 3.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/command-mock.cs` passed all 23 tests on fix pass 2.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/command-completion-machine.send-async.cs` passed all 19 tests, including the five failures from CI run 52181153879. Expect cancellation without output, strict timeout with exit 124 recorded before the exception, and refusal of subsequent signals.
- The shared test helpers `command-completion-context.cs` and `command-completion-machine.cs` compile into the runfile and aggregate suite. Neither has a standalone entry point.
- Expect — Compared each shipped file against its prior entries minus the recorded removals plus the additions. Core has 328 entries and Tools has 829. Both unshipped files contain only `#nullable enable`.
- Expect — Inspect the two beta.20 archives with `unzip -p <archive> '*.nuspec'`. Confirmed Amuru references Ramani beta.38, both packages reference Terminal beta.11, and Tools references Amuru beta.20. SourceGenerators beta.24 appears in the restored project assets and neither package exposes it.
- `ganda repo audit --fix` passed 47 checks with zero failures and two warnings about pull request OIDC permissions and seven unmatched paths. No files changed during audit.

### Review

- Round 1 (effort 1, general): 1 bug open (M1), 0 suggestions, 0 nits. It asked for a fix pass.
- M1: this version-bump pull request did not promote either `PublicAPI.Unshipped.txt` into `PublicAPI.Shipped.txt`. Fixed in e1138922.
- Round 2 (effort 3, general): M1 fixed, no new findings. The reviewer rebuilt the expected shipped files from b83a58ff and both match exactly, with no duplicate or `*REMOVED*` lines.
- Round 3 (effort 1, general): reviewed the CI fix in 1c4bb6da. M1 stays fixed. One new nit, M2, is wontfix: the Design region of `tests/timewarp-amuru/command-completion/command-completion-context.cs` still describes the throws and `ZeroExitValidation` as machine behavior, and `Run.SendAsync` in the test now owns both. The machine file and the test file already state the new rule, so it does not justify another fix pass.
- Round 3 also checked the shipped `JsonRpcSessionMachine` against the Ramani beta.38 rollback. It has no entry behaviors, and none of its effects can throw today, because the outbound channel is unbounded and never completed.
- Final counts: 1 bug fixed, 1 nit wontfix, 0 open. Disposition: accepted-exceptions (M2). Records are in `review/review-framework.md`, `review/round-1/`, `review/round-2/` and `review/round-3/`.
- In round 1 the reviewer ran one targeted command, `dotnet run tests/timewarp-amuru/single-file-tests/core/command-mock.cs`, to check that Jaribu beta.27 (compiled against Terminal beta.10) still runs on Terminal beta.11. 23 of 23 tests passed.

## Review

- Round 1: Blocked — open M1

### Fix pass 2

- Addressed M1 by applying 205 removals and 46 additions in Amuru and 1,232 removals and 118 additions in Amuru.Tools. Every removal matched an existing shipped entry.
- Round 2: Done
- Round 3: Done
