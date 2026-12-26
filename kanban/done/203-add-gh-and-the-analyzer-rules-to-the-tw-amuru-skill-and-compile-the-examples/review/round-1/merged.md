# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 4c60a6633027ac26e5fe6b889a78e4e265c01995..b9eac196b901c6aea5d6fa909c5cc731e4a8adfc
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 2 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: skills/tw-amuru/SKILL.md:184

Opportunity (documentation drift). The new AMURU0001 line says "For an unknown or missing dotnet verb, start with DotNet.Builder()". An unknown verb does not report AMURU0001. Trigger (produced): an agent writes Shell.Builder("dotnet").WithArguments("fixie"). ReportDotNet in source/timewarp-amuru-analyzers/shell-builder-analyzer.cs falls through to the AMURU0002 descriptor, and UnknownSubVerbAndTool_Should_RecommendDotNetBuilder asserts AMURU0002 with advice to use DotNet.Tool().Run("fixie"). AMURU0001 covers a missing or unreadable verb, and a known verb with an unrecognised sub-verb such as `nuget verify`. Impact: the skill is copied to the org's agents. It names the wrong rule and severity for local tools and never mentions the DotNet.Tool().Run(...) fix. Fix: on the AMURU0001 line, say "For a missing or non-constant verb, or an unsupported sub-verb such as `nuget verify`, use DotNet.Builder()". On the AMURU0002 line, add "for a local tool, use DotNet.Tool().Run(...)". Recurrence: the existing analyzer test pins the behavior; the prose needs only this correction.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: tests/timewarp-amuru/single-file-tests/analyzers/documentation-examples.cs:59

Opportunity. The document list globs only developer/guides and developer/how-to-guides, so the 9 C# fences in documentation/developer/reference are not compiled (7 in git-commands.md, 2 in command-execution.md). The Design region does not say they are left out. The accepted finding RR-docs-14 in task 173 names this compile test as the recurrence guard for the git-commands.md examples. Trigger (produced): a task renames or removes a Git helper, as task 188 did, and a reference example keeps the old call. Impact: the suite stays green while the reference shows code that does not compile, which is the drift this test exists to catch. Fix: replace the two Directory.GetFiles calls with one recursive call over documentation/developer. By reading, only the fence at command-execution.md:100 needs an edit: it uses promptPath, transcriptPath and cancellationToken without declaring them. Update the fence count in Results. Recurrence: the wider glob also picks up any new developer folder.

## Reviewer summary

Round 1 review of task 203 at b9eac196. The change does what the task asks. The tw-amuru skill has a Gh section and one line per analyzer rule. A new Jaribu test compiles every C# fence in the readme, the guides and the skill with the local assemblies and the analyzer. I counted 47 fences in those files, which matches the recorded Results. The restated goal matches the task, so there is no misread to record. The npm examples and the --prerelease lookup were already in place from task 182.

Two suggestions are open:
- M1: the skill says an unknown dotnet verb reports AMURU0001. The analyzer reports AMURU0002 for it, and for a local tool it points at DotNet.Tool().Run(...).
- M2: the test skips documentation/developer/reference, which has 9 more C# fences. The accepted RR-docs-14 finding names this test as the guard for git-commands.md, and nothing in the test says the folder is left out.

I ran no build, test or audit; this review is from reading the diff, the code and the recorded results. The implementer recorded a clean build, a passing run of the new test alone, a negative check that failed with AMURU0001 on the right skill line, and a clean audit. The aggregate suite, which also compiles the new test, has no recorded run. Task 200's record says the walk leaves that suite to PR CI, so I did not raise it as a finding, but CI will be its first run there.

## Reviewer detail

fix pass needed for open findings M1, M2
