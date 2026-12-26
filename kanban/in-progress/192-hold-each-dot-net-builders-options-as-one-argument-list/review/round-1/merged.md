# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 3f3a1bde86028b3f94eb6a587a03bb55d3f60ab0..e7b2d7b5838c340e5703d254684319084ba57772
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
- Location: source/timewarp-amuru-tools/dot-net-commands/dot-net-arguments.cs:89

Violation, constructed. The shared property formatter escapes only the semicolon, but MSBuild also splits a property switch on a comma. Trigger (constructed): WithProperty("Foo", "A,B") or a value such as "A,B=1"; a search of WithProperty calls in the org master checkouts found no literal comma. Evidence, from one targeted command (dotnet msbuild on a throwaway project with -p:Foo=<value> -getProperty:Foo, run to check this suspected bug): A,B fails with MSB1006, A,B=1 silently sets Foo to A, and A%2CB=1 gives A,B=1. Impact: the call fails, or the value is silently cut short. The behavior predates this task, and RR-dotnet-06 asked for the semicolon only. Fix: also replace ',' with %2C in SetProperty. Recurrence: add a comma case to the escaping test in dot-net.build.cs. Wontfix rationale: constructed trigger, recorded once; does not block.

## Reviewer summary

I reviewed task 192 at e7b2d7b5 and found nothing that blocks it. The disposition is accepted-exceptions, with one nit recorded as wontfix.

I compared every changed DotNet builder with its version at the merge base. Flags, blank-value clearing, mutually exclusive pairs, telemetry lookups and child-builder snapshots behave as before. The intended changes are:
- Options now come out in call order.
- `WithArguments` appends on every builder, accepts empty strings and rejects a null array.
- `;` in a property value is written as `%3B`.
- On Publish, a later `WithProperty` can now replace the value set by `WithReadyToRun`, `WithSingleFile` or `WithTrimmed`, which fits the "later call replaces it" rule.

The restated goal matches the task, so I recorded no misread. The changed test expectations only reorder the same tokens to match the calls. The two rewritten `WithArguments` tests follow the contract change in RR-dotnet-14.

**Checks:** I ran no build, test suite or audit. I ran one targeted check, `dotnet msbuild` on a throwaway project with `-p:Foo=<value>` and `-getProperty`/`-getItem`, to see how MSBuild parses separators in property values. `A%3BB` arrives as `A;B`. A comma still splits the value, which is M1.

**Gaps and risks:**
- The implementer's record lists 16 test files. It does not list the cli-smoke, standard-input, timeout and validation files in the same folder, or a full `./bin/dev test` run. I read those four and the core and JSON-RPC tests that use these builders, and none depends on the old order or null handling. CI still has to run them.
- An escaped `%3B` value used in an item list stays one item (`A;B`) and does not split. That follows from the escaping the task asked for.
- The branch is behind master, but a trial merge showed no conflicts.

I added the review disposition to `## Results` in `work.md`.
