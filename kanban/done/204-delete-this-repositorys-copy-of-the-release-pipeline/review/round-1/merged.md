# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 734c7bf76f75d3a2e7cbcf8c8893a19d6d9aa912..3003c654551b26399d6231540a3c72b8d5c45467
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 2 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: documentation/developer/guides/releasing.md:125

Opportunity (documentation drift). The guide says it covers every gate the pipeline enforces and what to do when one refuses, but the edits for the shared pipeline leave it wrong or incomplete. Trigger (produced): an operator follows the guide when the next release refuses. (a) Step 1 still says 'Three checks', and attestation is now a fourth, separated from the list by a blank line. (b) The attestation bullet gives no refusal text or remedy. The pipeline aborts with 'attestation required (mode=require) and not valid', and the usual remedy for an unattested tree is `ganda repo attest`. (c) Step 2 lost the refusal 'version already released' and does not say that a version behind the latest published one, or a failed NuGet lookup, also aborts. (d) Step 5 does not quote the Debug refusal 'downloaded packages contain Debug or unoptimized assemblies'. (e) Line 161 quotes 'Pipeline SUCCEEDED - Packages published to NuGet.org', but the shared pipeline prints 'Pipeline SUCCEEDED - Packages published'. (f) The `dev release` section still lists eight guards and omits the attestation guard that runs last, before the tag. That gap is older than this change, but it is the local check for the gate added in (b). Impact: an operator cannot match a refusal to its fix. Fix: correct these sentences in place. Recurrence: link to DevCli for the shared gate text and keep only what is specific to Amuru here.

### M2 — Severity: nit — Status: open

- Axis: general
- Location: source/Directory.Build.props:21

Opportunity (stale reason and unused path). The comment says a snupkg would be discarded because the pipeline pushes with no symbols. The shared pipeline now pushes a matching .snupkg separately when the artifact contains one. What rules it out here is that PDBs are embedded and workflow.yml uploads only artifacts/packages/*.nupkg. The guide has the opposite problem: releasing.md:154 says matching .snupkg files are pushed, and Step 2 describes a run that proceeds 'to retry symbols', but no Amuru artifact ever contains a .snupkg. Trigger (produced): every Amuru release. Impact: a reader expects symbol packages that do not exist, or trusts a false reason in the props file. Fix: change the comment to give the embedded PDB and the *.nupkg upload as the reason. In the guide, say that Amuru ships no .snupkg, and that a tag-pinned rerun of a fully published version therefore only repeats skipped pushes and the site dispatch. Recurrence: keep the symbol strategy in the props comment and have the guide point to it.

### M3 — Severity: nit — Status: open

- Axis: general
- Location: tools/dev-cli/global-usings.cs:14

Opportunity (deletion). `global using System.Text.Json;` lost its last user in this change. The only unqualified JsonSerializer call in tools/dev-cli was in the deleted DownloadPackagesArtifactAsync. A search of the local endpoints and of the DevCli endpoints, services and release sources found no other unqualified use of the common System.Text.Json types, and the two DevCli files that need the namespace import it themselves. The change removed System.Xml.Linq for the same reason but left this line. Trigger (produced): the current tree. Impact: a dead import, which IDE0005 does not report because this project suppresses it. Fix: delete the line and confirm with a self-install. Recurrence: none needed beyond the compile.

## Reviewer summary

Round 1 review of task 204 at 3003c654. I compared the deleted release code with the ReleasePipeline in the pinned TimeWarp.Nuru.DevCli 4.0.0-beta.36, and found no code defect. The tag, tag-pin, ancestor, locate-run, download, package-set and push steps match. The default feed is the same NuGet.org URL. The OIDC key is still passed through, and the best-effort site dispatch still runs after a successful push. A stray csproj version is no longer named by its own gate, but the exact file name check in step 5 still refuses it. The stricter shared gates fit this repository: packages are built in Release, the ganda-audit notes ref exists on origin, and `dev release` already checks attestation before it tags. Three items are open. The release guide no longer matches the pipeline in several places (M1). The symbol package text describes a path this repository never uses (M2). One global using lost its last user (M3). I ran no build, test, audit or hook; the recorded results cover self-install, build, a tag-gate smoke test and the audit. The publish steps have not been run end to end, so the next release will be their first real run here.

## Reviewer detail

fix pass needed for open findings M1, M2, M3
