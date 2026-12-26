# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: f5bf0b7425035ef38e162306788e536c148b9271..873d410fa9e64775a5d587e2f52c64c7c9143bfb
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 1 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-amuru-analyzers/shell-builder-analyzer.cs:186

Violation, constructed. AMURU0001 can say no typed builder exists when one does. Trigger (constructed): Shell.Builder("dotnet").WithArguments("add", projectPath, "package", name). LeadingConstants stops at the variable, so only "add" is read, no row matches, and HasVerb is true. The message is then "Use DotNet.Builder() until a typed builder exists", although DotNet.AddPackage() covers the call. The same happens for list, remove and package when the sub-verb cannot be read. A search of the org master checkouts on this machine for dotnet Shell calls with add, remove, list or package found no such call outside this repo's analyzer tests, and those use constants. Impact: the caller is sent to the raw builder instead of the typed one; the previous text, "the DotNet.* builders", was correct here. Fix: use BuilderFallback only when the arguments were read far enough to rule out a sub-verb; otherwise keep "the DotNet.* builders". Recurrence: an analyzer message test with a computed project argument before "package". Found by tracing the code; no command was run to reproduce it. Wontfix rationale: constructed trigger, recorded once; does not block.

## Reviewer summary

The change does what task 184 asks, and no findings are open. Unsupported dotnet subcommands (AMURU0001) and verbs with no typed builder (AMURU0002) now point at DotNet.Builder(). A first argument ending in .dll gets the same message as `dotnet exec`. The goal restatement matches the task, so there is no misread to record.

I recorded one nit as wontfix. When the project argument is a variable, as in `dotnet add <project> package <name>`, AMURU0001 now says no typed builder exists, although DotNet.AddPackage() does. The old generic wording was correct there. I searched the master checkouts on this machine and found no such call, so it does not hold the walk. Tasks that touch this message later, such as T12 (task 185), could fix it.

I found this by reading the code and did not run any build, tests or audit. The implementer recorded a clean `./bin/dev build`, 24 passing analyzer tests and 45 passing audit checks, and that record covers the change. I added the review disposition to work.md and left it unstaged.
