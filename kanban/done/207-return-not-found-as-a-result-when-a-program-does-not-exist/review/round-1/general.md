# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 12b5b77c48bd56b9df7480bbdc53a8c95088c24f..c56cf5fa953795477f9a3160367e9a4c28f9c9b6
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: tools/dev-cli/endpoints/workflow-command.cs:595

Violation. The change breaks an in-repo caller. LocateCiRunAsync runs Gh.Run().List() with WithNoValidation() and maps catch (Win32Exception) to LocateRunStatus.GhUnavailable. Trigger (produced): release mode on a machine without gh. Under default validation the launch error is now a result with exit -1, so the catch does not run for a missing gh and the ExitCode != 0 branch returns GhFailed. Impact: the user sees 'gh run list failed ... If this is transient, retry; for auth issues run gh auth login' instead of 'requires the gh CLI ... install gh'. The file's Design region says GhUnavailable and GhFailed are distinct verdicts with different remedies. Fix: check runListResultCommandOutput.NotFound before the ExitCode check, return GhUnavailable, and delete the try/catch. In NotifySoftwareSiteAsync (line 734) the catch (Win32Exception) that sets exitCode = -1 is now redundant for a missing gh, because RunAsync already returns -1; delete it too. If no Win32Exception use remains in tools/dev-cli, also drop the System.ComponentModel global using. Recurrence: a test of the locate step with gh missing, which M2 makes possible under CommandMock.

### M2 — Severity: suggestion — Status: open

- Location: source/timewarp-amuru/testing/mock-setup.cs:67

Opportunity. CommandMock cannot produce the new result. MockSetup has TimesOut() for the TimedOut shape but nothing for NotFound. ReturnsError(stderr, -1) leaves NotFound false, and Throws(new Win32Exception(...)) still throws under default validation, which a real missing program no longer does. Trigger (produced): timewarp-ganda tests/timewarp-ganda-tests/github-access-token.resolve-async.cs:127 mocks a missing gh with Throws(new Win32Exception("gh not found")). Impact: a caller that replaces its catch with a NotFound check, which is the purpose of this task and T66, cannot test that branch with a mock, and existing mocks simulate behavior the library no longer has. Fix: add a setup method such as ProgramNotFound() that sets a flag on MockSetupData. CompleteMock then returns the RememberNotFound shape (exit -1, NotFound true, a stderr message) under default validation and throws Win32Exception under strict validation, with TtyPassthroughAsync always returning the result. Add its PublicAPI.Unshipped.txt line and a test. Recurrence: the mock test asserts the same fields as MissingProgram_Should_ReportNotFound.

### M3 — Severity: suggestion — Status: open

- Location: source/timewarp-amuru/core/command-result.cs:724

Opportunity. SelectAsync changed behavior under strict validation, and neither a test nor the Design region records it. Before this change a missing program under WithZeroExitCodeValidation() was caught here, recorded in LastOutput, and returned as an empty string. The new filter clause lets that Win32Exception escape. Under default validation ExecuteCliAsync already handles the missing program, so the clause only matters in strict mode. Trigger (produced): SelectAsync with strict validation and a missing selector such as fzf. Impact: the Design bullet at line 118 ('Keep startup errors in LastOutput while preserving the empty string on failure') is now false for this case. The new strict test covers only CaptureAsync, and the select test covers only default validation, so a regression either way would pass. Fix: keep the throw, since it matches the readme's strict rule. Update the Design bullet to say a missing program throws under strict validation while other startup errors still return empty. Add a strict missing-program test to shell-builder.select-async.cs, and assert NotFound in the existing default-validation test there.

### M4 — Severity: suggestion — Status: open

- Location: skills/tw-amuru/SKILL.md:67

Opportunity, documentation drift. Only readme.md describes the new result. The CommandOutput property list in skills/tw-amuru/SKILL.md (line 67 onward) omits NotFound, and its Error Handling section (line 311) does not mention a missing program. The error-handling contract in AGENTS.md:31 and the result contract table in documentation/developer/reference/command-execution.md (line 35 onward) also omit it. Trigger (produced): an agent or developer who follows the skill or AGENTS.md when calling an external program. Impact: they do not learn that NotFound exists and keep writing the Win32Exception catches this task is meant to remove; under default validation those catches no longer run for a missing program. Fix: add NotFound to the skill's property list, and one sentence to each of the three documents: default validation returns NotFound with exit -1 and the launch error in Stderr, strict validation throws Win32Exception, and TtyPassthroughAsync always returns the result. Recurrence: none proposed; this is prose.

## Reviewer notes

Reviewed the full branch diff against master, the task spec, the implementer restatement, the recorded results, and the code the change reaches: all CommandResult execution modes, pipeline stages, timeout streaming, mocks, and callers in source, tools and tests.

The core is correct by reading. IsProgramMissing accepts native error 2 (and 3 on Windows) and rules out a missing working directory for every pipeline stage. Merged pipeline validation decides between result and throw. FinishCli is now the single completion path for the timed stream and keeps its earlier timeout behavior. TtyPassthroughAsync always returns the result, as documented. The public API lines are present. The changed capture and pipe tests replace a throw expectation with the new contract, and the task and work.md state that change, so they are not a weakened check. command-result.cs is 1037 lines, under its 1096 cap.

The restatement matches the task, so there is no misread. The Nuru catch cleanup (T66) and the two forgotten callers (T12, T24) are correctly left out.

The problems are at the edges: one in-repo caller still depends on the old exception (M1), mocks cannot produce the new result (M2), a strict SelectAsync change is untested and its Design note is stale (M3), and the agent-facing documents omit the property (M4). No targeted command was needed; no build, test or audit was run. The recorded results list a clean build, five passing test files and an audit with no failures, but nothing on the dev-cli release path in M1.
