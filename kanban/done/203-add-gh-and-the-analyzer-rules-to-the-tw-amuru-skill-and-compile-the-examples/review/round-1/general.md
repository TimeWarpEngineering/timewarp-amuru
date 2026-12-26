# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 4c60a6633027ac26e5fe6b889a78e4e265c01995..b9eac196b901c6aea5d6fa909c5cc731e4a8adfc
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: skills/tw-amuru/SKILL.md:184

Opportunity (documentation drift). The new AMURU0001 line says "For an unknown or missing dotnet verb, start with DotNet.Builder()". An unknown verb does not report AMURU0001. Trigger (produced): an agent writes Shell.Builder("dotnet").WithArguments("fixie"). ReportDotNet in source/timewarp-amuru-analyzers/shell-builder-analyzer.cs falls through to the AMURU0002 descriptor, and UnknownSubVerbAndTool_Should_RecommendDotNetBuilder asserts AMURU0002 with advice to use DotNet.Tool().Run("fixie"). AMURU0001 covers a missing or unreadable verb, and a known verb with an unrecognised sub-verb such as `nuget verify`. Impact: the skill is copied to the org's agents. It names the wrong rule and severity for local tools and never mentions the DotNet.Tool().Run(...) fix. Fix: on the AMURU0001 line, say "For a missing or non-constant verb, or an unsupported sub-verb such as `nuget verify`, use DotNet.Builder()". On the AMURU0002 line, add "for a local tool, use DotNet.Tool().Run(...)". Recurrence: the existing analyzer test pins the behavior; the prose needs only this correction.

### M2 — Severity: suggestion — Status: open

- Location: tests/timewarp-amuru/single-file-tests/analyzers/documentation-examples.cs:59

Opportunity. The document list globs only developer/guides and developer/how-to-guides, so the 9 C# fences in documentation/developer/reference are not compiled (7 in git-commands.md, 2 in command-execution.md). The Design region does not say they are left out. The accepted finding RR-docs-14 in task 173 names this compile test as the recurrence guard for the git-commands.md examples. Trigger (produced): a task renames or removes a Git helper, as task 188 did, and a reference example keeps the old call. Impact: the suite stays green while the reference shows code that does not compile, which is the drift this test exists to catch. Fix: replace the two Directory.GetFiles calls with one recursive call over documentation/developer. By reading, only the fence at command-execution.md:100 needs an edit: it uses promptPath, transcriptPath and cancellationToken without declaring them. Update the fence count in Results. Recurrence: the wider glob also picks up any new developer folder.

## Reviewer notes

Reviewed the full diff against master, the task, the restated goal, the recorded Results and gates, and RR-docs-02, RR-docs-14, T31 and the decisions in task 173.

Test: read how it extracts fences, wraps top-level statements in a method, keeps types at file scope, maps lines back to the Markdown, and references the local assemblies and analyzer. An unclosed fence or a compile error fails the test with the compiler output, and AMURU0002 is raised to an error. The temporary folder is deleted in a finally block. The aggregate runner includes the file through its recursive glob. The 47-fence count matches the files.

Documents: the edits to the readme, the JSON-RPC guide and the skill keep the meaning of the examples and declare the inputs they use. I compared the three analyzer lines in the skill with the analyzer source and its tests. The AMURU0003 line is right, the AMURU0001 line is wrong about unknown verbs (M1), and the AMURU0002 line leaves out the local tool fix.

Coverage: the reference folder is outside the test, although task 173 expected this test to guard it (M2).

Conclusion: no behavior bug found in the change. Two small suggestions are open. I ran no gates or targeted commands beyond read-only inspection.
