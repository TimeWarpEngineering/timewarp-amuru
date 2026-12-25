# Challenge round 2

- Challenger: gpt-6.3-astra / 01a2a321-59aa-7af3-b5ad-239f1ce34ab8
- Independence: different model for every finding in this round (raiser claude-opus-5-6, reviser grok-4.7 / 784117, challenger gpt-6.3-astra)
- Scope: the eleven corrected claims in `challenge/round-1/grok-4.7-784117.md`. The original boundary text was not re-challenged.
- Method: The challenger re-read the implementations, tests, analyzer tables, manifests, and named documents at Amuru `cff65b9`, searched the org master checkouts it could see, inspected Ganda's grooming branch, and parsed the tracked Markdown for missing relative targets.
- Writer: grok-4.7 / 01a2a31b-8682-79d1-8f7f-171b98f678ad copied this file to disk. That model revised these claims in round 1, so it did not judge them. The verdicts below are the challenger's.

### RR-core-07

- Verdict: Revise
- Evidence: `source/timewarp-amuru/testing/mock-state.cs:51-65,77-91,129-132` uses the same key for setup, lookup and verification. Both `[]` and `[""]` produce `exe\0`. The Design at lines 7-11 explicitly promises collision-free keys.
- Disproof: `source/timewarp-amuru/core/shell-builder.cs:46-51` accepts empty arguments unchanged. `tests/timewarp-amuru/single-file-tests/core/command-output.get-lines.cs:63-67` actually calls `Shell.Builder("echo").WithArguments("")`. That test runs a real command. I found no org caller that combines this argument with a conflicting mock setup. `["a"]` and `["a", ""]` remain distinct.
- Remedy: The collision is real and the conflicting mock scenario remains constructed. The claim that no builder in this tree appends an empty argument is false. Return the executable alone for zero arguments and retain the existing encoding for nonempty arrays. Add a strict-mock regression covering both setup directions.

### RR-core-09

- Verdict: Uphold
- Evidence: `source/timewarp-amuru/core/trace-context-propagation.cs:38,54-62` independently decides whether to add each variable. An explicit parent, including null, can therefore accompany activity-supplied state. The Design at lines 9-14 and `tests/timewarp-amuru/single-file-tests/core/shell-builder.trace-context.cs:109-115` preserve inherited state when the activity has none.
- Disproof: `timewarp-jaribu/master/source/timewarp-jaribu/jaribu-telemetry.export.cs:61-82` supplies both variables when state is available. Nuru's `tools/dev-cli/telemetry-proof/proof.cs:53,259,307-323` supplies a parent and removes inherited trace variables when present. Neither establishes a produced mismatch with nonempty activity state. The Amuru parent-only removal test at lines 165-174 uses null activity state.
- Remedy: Return an empty additions list when the parent is explicit. Preserve explicit state and inherited-state behavior. The mismatched pair remains a constructed trigger.

### RR-nativefs-02

- Verdict: Revise
- Evidence: `source/timewarp-amuru/native/file-system/file-system-walk.cs:16-20` calls `Path.GetFullPath` without trimming the ending separator. `direct/direct.move-item.cs:26-34` compares the resulting strings directly. `file-system-walk.cs:176-190` appends the source directory name when the destination exists. `direct.move-item.cs:95-102` falls back to copying on `IOException`, and `direct.copy-item.cs:118-139` creates the destination before enumerating children.
- Disproof: `GetFullPath("a/")` preserves the trailing directory separator on Unix. For an existing `a`, the comparison with `GetFullPath("a")` fails. Destination resolution then produces `a/a`. A failed move into that child can reach the same recursive copy as `a/b`. The existing tests cover an occupied destination, without exercising this alias.
- Remedy: Restore `MoveItem("a", "a/")` to the constructed triggers. Trim ending separators for the initial equality check, preserving the existing same-path no-op. Reject a resolved directory destination equal to or below the source before creating anything, using a path-component boundary. Cover the glob copy entry too.

### RR-nativetext-09

- Verdict: Revise
- Evidence: `source/timewarp-amuru/native/text/text-diff.cs:103-123` remembers whether either file end occurred and appends a single marker after the entire hunk. For unterminated `foo` changed to unterminated `bar`, the old deletion loses its marker. If only the old side lacks a newline, the marker can follow the new addition and describe the wrong side.
- Disproof: A shared, unterminated final context line legitimately needs only one marker. The number of markers alone does not determine validity. Lines 6-8 and 177-180 explicitly allow the coarse fallback. `tests/timewarp-amuru/single-file-tests/native/text/direct.replace-in-files.cs:153-174` checks a newline-terminated replacement.
- Remedy: The defect is marker placement relative to each affected edit. Emit the marker immediately after an unterminated final deletion, addition or shared context line. Remove the two accumulated flags. Keep the coarse fallback. The demonstrated malformed preview remains constructed.

### RR-nativetext-12

- Verdict: Revise
- Evidence: `source/timewarp-amuru/native/text/tail-slice.cs:290-322` performs a `WriteByte` per input byte into one reusable `MemoryStream`. `ToArray()` allocates per completed line and trailing partial line. Lines 169-196 preallocate a byte ring and fill it individually after block reads. Lines 346-419 contain two similar counting loops.
- Disproof: `WriteByte` does not allocate on every invocation. The stream grows when capacity is exhausted, and `SetLength(0)` retains its buffer. The byte ring has no per-byte allocation either. Seekable inputs and oversized requested windows take separate paths at lines 149-166 and 218-236.
- Remedy: Describe the cost as per-byte processing and per-line allocation. Bulk-copy spans into the byte ring, retain recent blocks for line windows, and share the counting implementation. The two paths warrant separate performance measurements.

### RR-docs-04

- Verdict: Uphold
- Evidence: `documentation/user/installation.md:574`, `documentation/developer/reference/shell-commands.md:3`, `analysis/migration-guide.md:155`, `documentation/conceptual/architectural-layers.md:537,640`, `documentation/developer/progressive-enhancement-pattern.md:885,978` and `documentation/conceptual/timewarp-ecosystem-architecture.md:24,72` describe removed or relocated functionality. `timewarp-amuru.slnx:3-5` lists the surviving projects. `source/timewarp-amuru/core/shell.cs:6-11,16-25` and `public-api/PublicAPI.Shipped.txt:123` confirm ADR 0001's static entry point.
- Disproof: ADR 0001's old product name does not invalidate its decision. `kanban/done/133-create-amuru-mascot/task.md:9-13` names all five mascot files. `readme.md:1` uses the hero, and `source/Directory.Build.props:13,29` packs the logo. The five named obsolete documents plus `analysis/` and `.agent/` total 10,109 newline characters by `wc -l`, a narrower set than the earlier estimate.
- Remedy: Delete the superseded guides, architecture documents and historical folders. Remove their incoming links at `documentation/overview.md:16` and `readme.md:483`, and their obsolete audit baseline entries. Repair index links for retained decisions, including ADR 0001. Keep the mascot ownership question open.

### RR-docs-11

- Verdict: Revise
- Evidence: The missing targets at `documentation/developer/reference/git-commands.md:449-450`, `documentation/developer/how-to-guides/how-to-use-app-context-extensions.md:157`, `how-to-use-script-context.md:140`, `documentation/user/installation.md:591,593` and `analysis/architecture/overview.md:8-22` are reproducible.
- Disproof: A literal `](` scan found 48 missing targets, split 35/13. Parsing all 58 tracked Markdown files with MD4C in GitHub mode produced 46 rendered missing links, split 34/12. `adr-template.md:72` is inside an HTML comment. `analysis/architecture/core-shell-api.md:203` is inside an unclosed code fence. The template example at line 3 renders. Excluding both template examples from the literal scan explains round 1's 33/13.
- Remedy: Use 46 rendered missing links with the corrected split, or 45 if deliberately excluding the visible template placeholder. Deleting the obsolete documents still leaves the two how-to links, the two Git reference links and links in retained ADR material, including `approved/0006-fluent-pipeline-api.md:163` and `approved/0008-integration-testing-strategy.md:155`. Repair those links alongside the ADR index.

### RR-gitrepo-09

- Verdict: Revise
- Evidence: `source/timewarp-amuru-tools/repo/repo-check-version-service.cs:54-66,261-299` performs independent display-tag and exact-tag queries. An exact-query failure produces `IsNewVersion = false`. A latest-query failure produces a null display tag. Ganda master `8cc46e5e8`, `source/ganda-repo/endpoints/repo-check-version-command.cs:102-125`, checks the empty version first, then the null display tag, and prints "safe to release" before examining the boolean. Its pinned Amuru beta.15 has the same Git logic.
- Disproof: `tests/timewarp-amuru/single-file-tests/repo-services/repo-check-version-service.cs:177-195` produces an exact-query failure with a nonnull display tag. Lines 138-167 produce an existing exact tag with a different latest tag. A failed display query followed by a successful exact absence check can also return `(true, null)`. Reading the boolean first prevents one false success but cannot identify failure reliably. `git.get-worktree-path.cs:32-35,52` and `git.update-worktree.cs:34-40` confirm the null-path ambiguity. The empty-version sentinels at service lines 45, 51, 79, 85 and 94 remain.
- Remedy: Immediately make Ganda refuse release whenever `IsNewVersion` is false, before treating a null display tag as safe. Report an inconclusive check without claiming the displayed tag proves an existing release. Preserve query failure separately in Amuru with `New`, `AlreadyReleased` and `Failed` outcomes. Keep display information independent.

### RR-gitrepo-10

- Verdict: Revise
- Evidence: Ganda's `feature-groom-2026-12-17` checkout exists on branch `feature/groom-2026-12-17` at `970d17928`. Its `source/timewarp-zana/git/worktree-service.cs:90,94` calls the helper. Master's same file at lines 6-10, 93-97 and 127-139 uses a local `--no-track` implementation. Amuru's `git.worktree-add-new-branch.cs:14-21` cannot express that option.
- Disproof: `git rev-list --left-right --count master...feature/groom-2026-12-17` returned `1401 0`. The grooming tip is already an ancestor of master with no unique commits. It pins Amuru.Tools beta.15. Across the 33 masters the challenger found no external production calls to the eight named Amuru methods. Ganda's `BranchExistsAsync` implementations are local. Amuru itself has tests and internal forwarding calls, including `git.update-worktree.cs:67` and the parser tests at `worktree-porcelain-parser.parse-worktree-list.cs:42-90`.
- Remedy: The old checkout is evidence of historical use. It supplies no current integration dependency requiring retention. Restore `WorktreeAddNewBranchAsync` to the deletion candidates alongside the other seven methods. Remove corresponding analyzer rows at `git-helper-table.cs:179,204,216`, affected tests and public API entries together. Preserve the independently used worktree operations.

### RR-ghfzf-10

- Verdict: Uphold
- Evidence: `source/timewarp-amuru-analyzers/typed-builder-table.cs:23-26,96,101` scopes coverage to Gh verbs and contains both disputed rows. `gh-commands/gh.auth.status.cs:39-42`, `gh.run.list.cs:62-64`, `gh.pr.view.cs:28-30` and `gh.command-builder.cs:231-236` mutate the existing builder. `gh.json.cs:30-33` registers the typed deserialization shapes.
- Disproof: The org master search found no external production use of either entry point or the three typed methods. Ganda's `git-merge-proof.cs:306-320` implements its own `ViewPullRequestAsync`. Its status calls belong to attestation and CI-note services. Amuru's `gh.telemetry.cs:70-80` and `gh.typed-results.cs:58-181` exercise the public surface. These are genuine test dependencies. The analyzer test at `shell-builder-analyzer.cs:179-193` derives its cases from the table.
- Remedy: Remove the unused entry points, typed methods, result-only types, serialization registrations, corresponding tests and analyzer rows together. Retain `WithArgument` at `gh.command-builder.cs:41-45`. The Design supplies no option-level deletion rule. Deleting the unused typed results remains an opportunity supported by consumer evidence.

### RR-x-02

- Verdict: Uphold
- Evidence: `CLAUDE.md:1` imports `@Agents.md`, while the tracked file is `AGENTS.md`. `.editorconfig:306,315,322,327` names `Scripts`, `Tests`, `Samples` and `Source`. The tracked directories are `tests`, `samples` and `source`, with no root `Scripts` directory. The rendered Markdown recount is 46.
- Disproof: The literal import and all four directory patterns fail against the case-sensitive tracked paths. Lowercasing `Scripts` alone would still match nothing. `.editorconfig:354` is a genuine custom `[ganda.audit]` section, so a blanket unmatched-section check would produce a false positive.
- Remedy: Correct the import, remove or retarget the obsolete scripts section, and evaluate the three intended analyzer scopes against their actual directories. One proposed reference check can cover imports, file globs and rendered Markdown links, with explicit handling for custom configuration sections and template examples.

## Misses

The challenger reported four. Two are new findings. Two are more evidence for findings already in the index, so they do not get new ids.

### RR-x-03

Newline-only edits disappear from dry-run previews. `source/timewarp-amuru/native/text/text-diff.cs:24-31,189-203,249-267` strips the terminal newline before comparing lines. A constructed replacement from `"foo"` to `"foo\n"` produces identical line arrays and no hunk, although `text-replace.cs:97-101` reports a change. Make terminal newline presence part of final-line equality during edit construction. Marker placement alone cannot repair an empty edit list.

Raised here by gpt-6.3-astra. No independent challenge. Disposition: Escalate, reason "no independent challenge".

### RR-x-04

Small requested line windows can exhaust memory on a pipe. `source/timewarp-amuru/native/text/tail-slice.cs:11,224-236,290-321` selects spill by requested line count alone. A constructed `tail -n 1` over a sufficiently large delimiter-free stream accumulates the entire line in a `MemoryStream` and then copies it. Even `-n 0` constructs the array before `Keep` discards it at lines 332-337. Spill based on retained byte volume and use the existing counting path for zero-line windows.

Raised here by gpt-6.3-astra. No independent challenge. Disposition: Escalate, reason "no independent challenge".

### Already indexed

- An unclosed fence hides the testing section. `analysis/architecture/core-shell-api.md:182-203` opens a C# code block and never closes it. The heading and testing link render as code. That file is under `analysis/`, which RR-docs-04 already deletes. No new id.
- An additional EditorConfig section matches nothing. `.editorconfig:10-12` marks `_Imports.cs` as generated code. Neither the tracked tree nor the available generated outputs contain that filename. This is the same missing-path check as RR-x-02. No new id. The location is added on that row.

Status: complete
