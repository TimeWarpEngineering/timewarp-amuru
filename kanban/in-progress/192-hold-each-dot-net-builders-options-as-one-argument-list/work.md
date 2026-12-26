## Goal (implementer restatement)

Hold each DotNet builder's options as one argument list
- **RR-dotnet-10:** Hold each builder's options as data, not as a field, a method, and an `if`. Give the builders one small argument list with three operations: set a flag, set a value (a later call replaces it), and add a repeated value. Each `With…` method becomes one line that names its flag, and `Build()` writes positionals and then the list. The fields and the `if` blocks go.
- **RR-dotnet-14:** Make `WithArguments` mean the same thing on every builder. Append everywhere, and take a non-null `params` list. An empty string is a valid program argument, so do not reject it.
- **RR-dotnet-06:** A property value that contains a semicolon is rejected. Write `;` as `%3B` in one shared function that formats a property. Callers who already escape are unaffected.
- **RR-dotnet-15:** `dot-net.md` disagrees with the builders. Correct the text. The hand-kept lists of which builder has which method can go once RR-core-12 and RR-dotnet-11 make the answer "all of them".
- Many tests compare command text and need new expected text. Check that each change in the text is meant.

## Session

2026-12-26. Read task 173 decisions, T20 and the four DotNet findings. Checked the remaining builders after tasks 180 and 191.

Checked the 21 changed command expectations against the fluent calls. Project and template positionals still lead, while forwarded arguments follow typed options. The telemetry guide already includes msbuild. The first build flagged IDE2003 and CA1307. Fixed the spacing and used a character pattern for joined switches.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T07:58:01Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 3a94417a-e88a-483e-9a93-58a6d42945e5, max-turns 200, artifacts verdict.json — 2026-12-26T08:01:01Z

## Results

DotNet builders now emit typed options in call order. Repeating a flag emits it once, setting a value again replaces it in place, and repeated options keep every value. All four `WithArguments` methods append empty and nonempty tokens and reject null arrays. A shared formatter escapes literal semicolons in MSBuild property values and leaves existing escapes intact. Updated the reference and the Run and Test nullability declarations.

### How to validate

- Smoke by running the commands below from the repo root. The dev CLI has no test files parameter, so run the files sequentially.
- Expect positional arguments first, options in call order and forwarded arguments last. Run and Tool Run emit one separator. Expect `A;B%3BC` to become `A%3BB%3BC` and a repeated property to retain its original slot.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.add-package.cs` passed (8 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.build-telemetry.cs` passed (16 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.build.cs` passed (15 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.clean.cs` passed (7 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.dev-certs.cs` passed (12 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.format.cs` passed (7 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.ms-build.cs` passed (15 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.new.cs` passed (7 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.nuget.cs` passed (6 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.pack.cs` passed (10 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.publish.cs` passed (10 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.restore.cs` passed (6 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.run.cs` passed (13 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.test.cs` passed (16 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.tool.cs` passed (17 tests).
- `dotnet run --file tests/timewarp-amuru/single-file-tests/dot-net-commands/dot-net.user-secrets.cs` passed (5 tests).
- `ganda repo audit --fix` passed all 45 checks with zero failures or warnings.

### Review disposition

- Round 1, effort 3, roster `general`, on commit `e7b2d7b5`. Disposition: `accepted-exceptions`. Files are under `review/round-1/`, with the framework in `review/review-framework.md`.
- Final counts: 0 open, 0 fixed, 1 wontfix (nit).
- M1 (nit, wontfix, constructed trigger): a comma in an MSBuild property value still splits the switch, as it did before this task. `-p:Foo=A,B` fails with MSB1006 and `-p:Foo=A,B=1` sets `Foo` to `A`. The task asked for the semicolon only, and the search of the org `master` checkouts found no caller that passes a literal comma.

## Review

- Round 1: Done
