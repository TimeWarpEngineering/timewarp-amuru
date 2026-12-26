# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 330d6d9f9867e6fecdefcb00c6a7b06ede755291..afe3375ecdff95e0325d48be9943a588db294d52
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: nit — Status: open

- Location: source/timewarp-amuru-tools/global-usings.cs:16

Opportunity. The change leaves a dead import behind. Trigger (produced): `global using System.Xml.Linq;` is still in the Tools project, but the deleted repo-check-version-service.cs was the only file under source/ that used XDocument, XElement or XNamespace (git grep at HEAD~2 lists only that file; at HEAD the only match is the using itself). Impact: no behavior change; every file in the project keeps an unneeded namespace in scope. Fix: delete line 16 and rebuild. Recurrence: none cheap; the recorded build passed with zero warnings, so no current analyzer setting reports an unused global using.

## Reviewer notes

Reviewed the full diff against the task, the implementer restatement, and the task 173 decisions, T17 and RR-gitrepo-11.

Completeness: the service, interface, two result records and test file are deleted, and no C# reference remains in source, tests, samples or tools. The remaining check-version mentions in tools/dev-cli and releasing.md belong to the TimeWarp.Nuru.DevCli command, not this service.

Public API: the 43 removed entries in PublicAPI.Unshipped.txt are identical to the matching lines in PublicAPI.Shipped.txt, and Shipped is untouched, as AGENTS.md requires.

Consumers: a search of the org master checkouts found only Ganda's own internal TimeWarp.Ganda.Services types, an inert Ganda template snapshot, a comment in timewarp-source-generators and documentation text. The break is intentional and leaves no current caller broken.

Suppression baseline: only the two entries for deleted files were removed.

Tests: the deleted tests covered only the deleted service. The retained NuGet service keeps its own tests, and the shared git fixture is still used. The aggregate runner includes tests by glob, so no list needed an edit.

Record: Results and How to validate cover the change.

Conclusion: correct, with one leftover unused global using (M1).
