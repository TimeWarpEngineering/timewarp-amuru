## Goal (implementer restatement)

Use types that exclude the option combinations dotnet and gh reject
- **RR-dotnet-13:** Use types that rule out what the SDK rejects: a `ToolLocation` value (`Global`, `Local`, `Path(…)`), `Locals().Clear(…)` and `.List(…)` that return the runnable command, one run target that is a project or a file, and enums for verbosity and logger mode. Delete `WithExport()`.
- **RR-ghfzf-13:** Take run ids and pull request numbers as numbers. Change `Download` to take a `long`. Add an `int` overload to `View` and `Merge`, and keep the text one for branches and URLs.
- **RR-ghfzf-01:** A blank option value is dropped, so a filter or a safety check disappears. Null means "not set". Throw `ArgumentException` in the `With…` method for a blank repository, commit, branch, or selector, as `Gh.Api` and `Release().Create` already do for their arguments. Pass an empty body, title, or notes through.
- **RR-ghfzf-08:** For gh, put dependent options on the option they need: `WithPaginate(slurp: true)`, `WithWatch(interval, failFast)`, `WithJson(fields, jq)`. Skip any that task 201 deleted.

## Session

- 2026-12-26 implementer, task 193. Reviewed T21 against the changes from 192 and 201.

Task 201 removed slurp, checks, match-head-commit and notes. The remaining API endpoint supports jq directly. JSON field selection on list and view commands now owns its jq filter. Global() and Local() are factories alongside Path(directory). Setting a new location or run target replaces the previous choice in place.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T08:16:31Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 2cca7d5f-0d4c-4ea6-aa80-e60822653dec, max-turns 120, artifacts verdict.json — 2026-12-26T08:18:32Z

- 2026-12-26 fix pass for M1 and M2. Moved manifest selection to Local and corrected the README examples for WithJson and View. Cleared stale project references with `ganda runfile cache --clear` after the first test compile reported CS1501.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T08:23:31Z

## Results

The dotnet builders now accept one tool location with an optional manifest only for local tools, and one run target, use enums for verbosity and terminal logging, and require a NuGet cache action before execution. Certificate export uses WithExportPath alone. The gh builders accept numeric IDs, reject blank selectors at the call site, preserve empty titles and bodies, and pair JSON fields with jq. Updated the public API baseline, analyzer guidance, examples, tests and dev CLI for these breaking changes.

### Review disposition

Clean after 2 rounds, with the general reviewer in each. No findings are open: M1 (suggestion) and M2 (nit) are both fixed in 6ea60f32, and none are marked wontfix. See `review/review-framework.md`, `review/round-1/merged.md` and `review/round-2/merged.md`.

### How to validate

Smoke by building both packages and running the files below in sequence. Expect the SDK smoke cases to pass, each command to emit a single target or location, and blank gh selectors to throw before execution. Switch from a local manifest to a path or global location and expect the manifest to disappear. Check that an explicitly empty body remains in the argument list.

- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/documentation-examples.cs` passed again in the fix pass (1 test).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/core/shell-builder.with-arguments.round-trip.cs` passed.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.build.cs` passed.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.clean.cs` passed.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.cli-smoke.cs` passed.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.dev-certs.cs` passed.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.ms-build.cs` passed.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.new.cs` passed.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.nuget.cs` passed.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.pack.cs` passed.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.publish.cs` passed.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.restore.cs` passed.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.run.cs` passed.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.standard-input.cs` passed.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.test.cs` passed.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.tool.cs` passed again in the fix pass (18 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/gh-commands/gh.arguments.cs` passed.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/gh-commands/gh.typed-results.cs` passed.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-client.send-async.cs` passed.
- `ganda repo audit --fix` passed all 45 checks with zero warnings.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
