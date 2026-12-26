# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 3f3a1bde86028b3f94eb6a587a03bb55d3f60ab0..e7b2d7b5838c340e5703d254684319084ba57772
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: source/timewarp-amuru-tools/dot-net-commands/dot-net-arguments.cs:89

Violation, constructed. The shared property formatter escapes only the semicolon, but MSBuild also splits a property switch on a comma. Trigger (constructed): WithProperty("Foo", "A,B") or a value such as "A,B=1"; a search of WithProperty calls in the org master checkouts found no literal comma. Evidence, from one targeted command (dotnet msbuild on a throwaway project with -p:Foo=<value> -getProperty:Foo, run to check this suspected bug): A,B fails with MSB1006, A,B=1 silently sets Foo to A, and A%2CB=1 gives A,B=1. Impact: the call fails, or the value is silently cut short. The behavior predates this task, and RR-dotnet-06 asked for the semicolon only. Fix: also replace ',' with %2C in SetProperty. Recurrence: add a comma case to the escaping test in dot-net.build.cs. Wontfix rationale: constructed trigger, recorded once; does not block.

## Reviewer notes

Reviewed the whole diff against the task, the restated goal and the RR-dotnet-06, 10, 14 and 15 source findings from task 173. Compared each builder with its merge-base version: flag spelling, blank values clearing an option, repeatable options, and the exclusive pairs (global/local, self-contained/no-self-contained, nuget locals clear/list, project/file on Run). Also compared the msbuild query-only telemetry rule, configuration and PublishAot lookups, and the user-secrets child snapshot. No regression found. RR-dotnet-10: options live in one DotNetArguments list with flag, set and add operations; the per-option fields, if blocks and three .options.cs partials are gone. RR-dotnet-14: all four WithArguments methods share Append, keep empty strings and reject null, and the public API file records the nullability change. RR-dotnet-06: one SetProperty function escapes the semicolon for both --property: and -p:, and existing %3B values are unchanged. RR-dotnet-15: the hand-kept WithProperty and terminal-logger lists are gone from dot-net.md, and the new text matches the code. Changed test expectations are reorderings that match call order, and the replaced null and blank tests reflect the stated contract change, so no check was weakened. Repo callers in tools/dev-cli are unaffected, and a search of org callers found no literal semicolon or comma in a property value. One constructed nit, M1, is recorded as wontfix.
