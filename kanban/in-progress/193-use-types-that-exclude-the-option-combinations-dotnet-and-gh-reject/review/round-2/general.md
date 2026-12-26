# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 5a063ee6717146288a4ab85f089573153445fe16..997448502ac4692cf5a524a804b9f83396aeab3b
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: source/timewarp-amuru-tools/dot-net-commands/tool-location.cs:28

Opportunity. ToolLocation left out the manifest, so install and uninstall could still combine --global or --tool-path with --tool-manifest, which the SDK rejects. Fixed in 6ea60f32: ToolLocation.Local(string? manifest = null) owns the manifest and throws on a blank one. WithToolManifest is deleted from the install and uninstall builders and stays on Tool().Restore(). ToolLocation.Apply sets the location and then sets or clears --tool-manifest, so switching location drops an earlier manifest. The two tests that asserted a rejected command now assert valid ones, and the public API file and dot-net.md match.

### M2 — Severity: nit — Status: fixed

- Location: readme.md:362

Opportunity, documentation drift. The readme said WithJq was on the list and view builders after this change removed it from them. Fixed in 6ea60f32: the readme shows WithJson(["name"], ".[].name"), says only Gh.Api(...) has WithJq, and its example uses View(42).

## Reviewer notes

Reviewed the fix commit 6ea60f32 and the code it reaches: ToolLocation, DotNetArguments, the tool install, uninstall and restore builders, the public API files, the tool tests, dot-net.md and the readme.

M1 is fixed. DotNetArguments.Set removes the --tool-manifest option when the value is null, so Global(), Path(...) and Local() without a manifest each clear one set earlier. Tests cover local manifest to path, path to local manifest, local manifest to global, and a blank manifest throwing. Both removed WithToolManifest members have *REMOVED* lines that match their Shipped entries, and the new Local signature is in the Unshipped file. No source, test, tool or doc still calls the removed members.

M2 is fixed. The readme text matches the WithJson(string[] fields, string jq) overload, and WithJq is now declared only on GhApiBuilder. The 3.0.0-beta.9 release note still lists WithJq, which is correct as history.

The recorded results cover the fix: the tool tests and the documentation examples test were rerun after it. They do not include a full suite run, which CI has to supply. No new findings.
