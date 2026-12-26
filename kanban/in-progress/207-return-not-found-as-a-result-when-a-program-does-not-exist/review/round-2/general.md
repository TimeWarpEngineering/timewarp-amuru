# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: c56cf5fa953795477f9a3160367e9a4c28f9c9b6..5b429f9b26d186692467c12a5b422aca084e6eb5
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: tools/dev-cli/endpoints/workflow-command.cs:592

Violation. LocateCiRunAsync detected a missing gh by catching Win32Exception, which default validation no longer throws, so the user got the GhFailed remedy instead of the install-gh one. Fixed in ea8c1f18: the code checks NotFound before the ExitCode check and returns GhUnavailable. The try/catch there and the redundant one in NotifySoftwareSiteAsync are deleted, and so is the System.ComponentModel global using. The recorded results cover both the missing-gh and failed-gh verdicts through a temporary harness.

### M2 — Severity: suggestion — Status: fixed

- Location: source/timewarp-amuru/testing/mock-setup.cs:68

Opportunity. CommandMock could not produce the NotFound result. Fixed in ea8c1f18: MockSetup.ProgramNotFound() makes CompleteMock return exit -1, NotFound true and a stderr message under default validation. It throws Win32Exception under strict validation, and TtyPassthroughAsync always returns the result. The PublicAPI.Unshipped.txt line and two tests in command-mock.cs are present.

### M3 — Severity: suggestion — Status: fixed

- Location: source/timewarp-amuru/core/command-result.cs:118

Opportunity. The strict-validation change in SelectAsync was untested and its Design bullet was stale. Fixed in ea8c1f18: the bullet says a missing program throws under strict validation while other startup errors return an empty selection. shell-builder.select-async.cs has a strict missing-program test and asserts NotFound in the default-validation test.

### M4 — Severity: suggestion — Status: fixed

- Location: skills/tw-amuru/SKILL.md:69

Opportunity, documentation drift. The agent-facing documents omitted NotFound. Fixed in ea8c1f18: the skill's property list and Error Handling section, the error-handling contract in AGENTS.md and the result contract table in command-execution.md all state the default, strict and TtyPassthroughAsync behavior, and it matches the code.

## Reviewer notes

Reviewed the delta since round 1 (c56cf5fa..5b429f9b, product changes in ea8c1f18) against the four earlier findings, and read the code it reaches: every mock completion path in CommandResult, the real missing-program paths they must match, SelectAsync, and the release workflow's gh calls. All four findings are resolved.

CompleteMock is the single completion point for all mocked execution methods, so ProgramNotFound behaves consistently across capture, run, stream, select, passthrough and TTY. Its result has the same fields as the real one, and strict validation throws the same exception type. In the release workflow, NotFound is checked before the exit code. The site notification keeps its non-fatal behavior because RunAsync returns -1 for a missing gh. No Win32Exception use remains in tools/dev-cli.

The new tests add assertions and weaken none. The documentation matches the code. command-result.cs is 1049 lines, under its 1096 cap. The recorded results cover the changed library files with single-file test runs and the release path with a temporary harness, but they do not record a full suite run. No targeted command was needed. No new findings.
