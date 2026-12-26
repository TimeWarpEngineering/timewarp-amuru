# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: c56cf5fa953795477f9a3160367e9a4c28f9c9b6..5b429f9b26d186692467c12a5b422aca084e6eb5
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 3 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: fixed

- Axis: general
- Location: tools/dev-cli/endpoints/workflow-command.cs:592

Violation. LocateCiRunAsync detected a missing gh by catching Win32Exception, which default validation no longer throws, so the user got the GhFailed remedy instead of the install-gh one. Fixed in ea8c1f18: the code checks NotFound before the ExitCode check and returns GhUnavailable. The try/catch there and the redundant one in NotifySoftwareSiteAsync are deleted, and so is the System.ComponentModel global using. The recorded results cover both the missing-gh and failed-gh verdicts through a temporary harness.

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: source/timewarp-amuru/testing/mock-setup.cs:68

Opportunity. CommandMock could not produce the NotFound result. Fixed in ea8c1f18: MockSetup.ProgramNotFound() makes CompleteMock return exit -1, NotFound true and a stderr message under default validation. It throws Win32Exception under strict validation, and TtyPassthroughAsync always returns the result. The PublicAPI.Unshipped.txt line and two tests in command-mock.cs are present.

### M3 — Severity: suggestion — Status: fixed

- Axis: general
- Location: source/timewarp-amuru/core/command-result.cs:118

Opportunity. The strict-validation change in SelectAsync was untested and its Design bullet was stale. Fixed in ea8c1f18: the bullet says a missing program throws under strict validation while other startup errors return an empty selection. shell-builder.select-async.cs has a strict missing-program test and asserts NotFound in the default-validation test.

### M4 — Severity: suggestion — Status: fixed

- Axis: general
- Location: skills/tw-amuru/SKILL.md:69

Opportunity, documentation drift. The agent-facing documents omitted NotFound. Fixed in ea8c1f18: the skill's property list and Error Handling section, the error-handling contract in AGENTS.md and the result contract table in command-execution.md all state the default, strict and TtyPassthroughAsync behavior, and it matches the code.

## Reviewer summary

Round 2 review of task 207 at 5b429f9b, covering the fix commit ea8c1f18. All four round 1 findings are fixed, and I found no new ones. Disposition: clean.

- M1: the release workflow now checks NotFound before the exit code, so a missing gh gets the "install gh" message again. The two old catches and the unused global using are gone.
- M2: CommandMock.Setup(...).ProgramNotFound() produces the same result as a real missing program. It is in the public API file and has two tests.
- M3: the SelectAsync Design note now says a missing program throws under strict validation, and tests cover both validation modes.
- M4: AGENTS.md, the tw-amuru skill and the command-execution reference now describe NotFound.

The implementer restatement matches the task, so I recorded no misread. I reviewed by reading the diff, the surrounding code and the recorded results. I ran no build, tests or audit. The recorded results list a clean build, six passing test files and an audit with zero failures. They do not list a full test suite run, so CI has to cover that.

Remaining risk: the M1 release path has no committed test. The implementer checked it with a temporary harness, which the results state.

The branch is three commits behind master; all three are "land kanban 207" commits. I added a review disposition section to work.md and left it unstaged.
