## Goal (implementer restatement)

Add Gh and the analyzer rules to the tw-amuru skill and compile the examples
The skill does not mention `Gh`, and nothing checks that the examples in the documents compile.
- **RR-docs-02:** The `tw-amuru` skill teaches calls that the analyzer rejects, and omits `Gh`. Use a neutral command such as `npm` in those examples. Add a short `Gh` section and one line per analyzer rule. Add `--prerelease` to line 32.
- Add a test that compiles the C# examples in the readme, the guides and the skill.

## Session

2026-12-26, Codex implementer, uncapped. Read task 173 decisions, T31 and RR-docs-02. Task 182 already fixed the npm examples and prerelease lookup.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T07:45:32Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 336a2757-9da7-4c7a-832c-f5ad4ac32568, max-turns 120, artifacts verdict.json — 2026-12-26T07:47:57Z
- Fix pass 2 addressed M1 by distinguishing unsupported subcommands from local tools in the skill. M2 extended compilation to all Markdown under `documentation/developer` and supplied the paths and cancellation token in the tee example.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T07:50:55Z

## Results

The tw-amuru skill now shows a Gh call and explains AMURU0001 through AMURU0003. A new Jaribu test builds all 56 C# fences in the readme, developer documentation and skill with the local assemblies, shell analyzer and SDK JSON generator. The examples now declare their inputs and use valid C# statements. The test replaces runfile package directives with local references and never executes the snippets.

### Review disposition

Clean after two rounds with one general reviewer (effort 2, then 1). Final counts: 0 open, 2 fixed (suggestions M1 and M2), 0 wontfix. Records are in `review/review-framework.md`, `review/round-1/` and `review/round-2/`.

### How to validate

- Smoke — run the documentation test below. Expect the temporary SDK project to compile and the test to pass.
- Negative smoke — temporarily substituted a raw dotnet build call in the skill. The test failed with AMURU0001 at SKILL.md line 45 as expected. Restored the npm call.

### Gates

- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/documentation-examples.cs` passed (1/1), including all nine reference examples.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs` passed (20/20).
- `ganda repo audit --fix` passed with 44 checks passed, zero failures and one informational warning about the live task 192 walk.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
