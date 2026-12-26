# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 5a063ee6717146288a4ab85f089573153445fe16..997448502ac4692cf5a524a804b9f83396aeab3b
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 1 | 0 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: source/timewarp-amuru-tools/dot-net-commands/tool-location.cs:28

Opportunity. ToolLocation left out the manifest, so install and uninstall could still combine --global or --tool-path with --tool-manifest, which the SDK rejects. Fixed in 6ea60f32: ToolLocation.Local(string? manifest = null) owns the manifest and throws on a blank one. WithToolManifest is deleted from the install and uninstall builders and stays on Tool().Restore(). ToolLocation.Apply sets the location and then sets or clears --tool-manifest, so switching location drops an earlier manifest. The two tests that asserted a rejected command now assert valid ones, and the public API file and dot-net.md match.

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: readme.md:362

Opportunity, documentation drift. The readme said WithJq was on the list and view builders after this change removed it from them. Fixed in 6ea60f32: the readme shows WithJson(["name"], ".[].name"), says only Gh.Api(...) has WithJq, and its example uses View(42).

## Reviewer summary

Round 2 review of task 193 at 99744850, covering the fix commit 6ea60f32. Both round 1 findings are fixed, I found nothing new, and the disposition is clean.

M1: the manifest now belongs to `ToolLocation.Local(manifest)`. `WithToolManifest` is gone from the tool install and uninstall builders, so `--tool-manifest` can no longer be combined with `--global` or `--tool-path` through the typed options. Choosing another location also clears an earlier manifest.

M2: the readme now shows the jq filter as part of `WithJson`, says only `Gh.Api(...)` has `WithJq`, and uses `View(42)` in its example.

The goal restatement still matches the task, so there is no misread to record. I added the review disposition to `## Results` in work.md and left it unstaged for the host.

I ran no build, tests, audit or targeted commands. The implementer's record shows the tool tests (18) and the documentation examples test passing again after the fix. It does not include a full `./bin/dev test` run, so that is left to CI. The branch is 12 commits behind master, and a read-only merge check reported no conflicts.
