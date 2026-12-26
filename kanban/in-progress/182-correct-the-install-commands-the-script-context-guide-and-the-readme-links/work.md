## Session

2026-12-26 · Codex implementer · task 182 · uncapped
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T05:32:45Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 763b0d31-20a3-45a6-9d99-080dc12d5cc8, max-turns 80, artifacts verdict.json — 2026-12-26T05:34:02Z

## Goal (implementer restatement)

Correct the install commands, the ScriptContext guide and the readme links
- **RR-docs-03:** The install commands give 2.0.0, but the readme describes 3.0. Add `--prerelease` to the commands and `@*-*` to the runfile examples while 3.0 is in beta. Delete the version sentence at `readme.md:55` and link to GitHub Releases.
- **RR-docs-05:** The ScriptContext guide does not compile. Use `CaptureAsync` with `GetStdoutLines()`, and `RunAsync`. Remove both properties from the guide and the samples.
- **RR-docs-15:** Use absolute URLs in the readme, because it is also the nuget.org page. Use the raw GitHub URL for the image and full GitHub URLs for the links. The logo at `readme.md:20` already does this.
- **RR-docs-02:** Fix the examples in the `tw-amuru` skill that the analyzer rejects (`skills/tw-amuru/SKILL.md:43` and `:49`): use a neutral command such as `npm`.
- Leave `documentation/user/installation.md` alone. Task 183 deletes it.

## Review

- Round 1: Done

## Notes

Checked task 173's decisions, T9, disposition and documentation findings against the current tree. The preview properties were in the AppContext guide and all three samples. The readme also had the rejected dotnet build example. Left documentation/user/installation.md for task 183.

## Results

The install commands and runfile examples now select prereleases. Both packages include a readme with absolute GitHub links and a raw mascot image URL. The ScriptContext examples use the current capture and execution APIs, and the readme and skill demonstrate execution modes with npm. The AppContext guide and samples no longer require preview settings.

### How to validate

- Smoke — Run `./bin/dev build` and `./bin/dev verify-samples`. Inspect readme.md inside both packages and compile the ScriptContext and skill execution examples in separate scopes with both packages referenced.
- Expect — Both packages build, all three samples compile without preview directives, the examples compile without AMURU0001, and all readme links and images use HTTPS.

### Gate results

- `./bin/dev build` passed with zero warnings and errors.
- `./bin/dev verify-samples` passed for all three samples. No production or test files changed.
- `dotnet run --file /tmp/amuru182-probe.PxLSfx/check.cs` passed with local packages and execution skipped. The first probe combined separate documents in one scope and collided on output. Scoping the skill block separately resolved the probe error.
- Checked both package archives against the source readme and verified HTTPS URLs and local repository targets.
- `ganda repo audit --fix` passed all 45 checks with zero warnings.

### Review disposition

- Round 1, effort 1, roster `general` (Claude Opus 5.6). Reviewed 51d495a3.
- Findings: 0 bug, 0 suggestion, 0 nit. Open: 0.
- Disposition: `clean`. The goal restatement matches the task; no misread.
- Record: `review/review-framework.md`, `review/round-1/merged.md`.
