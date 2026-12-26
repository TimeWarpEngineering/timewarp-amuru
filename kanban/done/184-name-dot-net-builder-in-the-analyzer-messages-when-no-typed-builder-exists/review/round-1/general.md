# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: f5bf0b7425035ef38e162306788e536c148b9271..873d410fa9e64775a5d587e2f52c64c7c9143bfb
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: source/timewarp-amuru-analyzers/shell-builder-analyzer.cs:186

Violation, constructed. AMURU0001 can say no typed builder exists when one does. Trigger (constructed): Shell.Builder("dotnet").WithArguments("add", projectPath, "package", name). LeadingConstants stops at the variable, so only "add" is read, no row matches, and HasVerb is true. The message is then "Use DotNet.Builder() until a typed builder exists", although DotNet.AddPackage() covers the call. The same happens for list, remove and package when the sub-verb cannot be read. A search of the org master checkouts on this machine for dotnet Shell calls with add, remove, list or package found no such call outside this repo's analyzer tests, and those use constants. Impact: the caller is sent to the raw builder instead of the typed one; the previous text, "the DotNet.* builders", was correct here. Fix: use BuilderFallback only when the arguments were read far enough to rule out a sub-verb; otherwise keep "the DotNet.* builders". Recurrence: an analyzer message test with a computed project argument before "package". Found by tracing the code; no command was run to reproduce it. Wontfix rationale: constructed trigger, recorded once; does not block.

## Reviewer notes

Reviewed the full diff of master...HEAD against task.md, the goal restatement, and the task 173 records (decisions, T11, RR-build-07 and its challenge). I traced ReportDotNet through TypedBuilderTable for each input the finding names. `package update` gives AMURU0001 with DotNet.Builder(). `exec` and any first argument ending in .dll, in any letter case, give the same AMURU0002 text. An unknown verb such as `fixie` keeps the DotNet.Tool().Run hint and adds DotNet.Builder(). The .cs rule and the typed rows still run first, so their messages are unchanged. DotNet.Builder() is public in TimeWarp.Amuru.Tools. The merged tests keep the exact message assertion for exec and cover all four inputs, so no check was weakened. The readme and the Design region agree with the code. The version moves to 3.0.0-beta.19, and the newest tag is v3.0.0-beta.18. The recorded results cover build, analyzer tests and audit. One minor wording point, not raised as a finding: the AMURU0002 text for a known gap does not name the TimeWarp.Amuru.Tools package, but the readme section behind the help link does. Conclusion: correct for the task, with one constructed nit recorded as wontfix.
