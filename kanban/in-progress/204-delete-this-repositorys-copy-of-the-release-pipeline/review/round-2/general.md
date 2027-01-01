# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 3003c654551b26399d6231540a3c72b8d5c45467..bbe41695ad377aa8814042286190581cded78daf
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: documentation/developer/guides/releasing.md:125

Opportunity (documentation drift). The release guide did not match the shared pipeline's gates, refusals and success text. Fixed in 75eb05cc: Step 1 now says four checks and gives the attestation refusal and remedy. Step 2 covers an empty package set, a failed NuGet lookup, a version behind the latest, and 'version already released'. Step 5 quotes the Debug assembly refusal, and the success line matches the pipeline. The dev release section lists nine guards, including the release target walk and attestation. Each statement was checked against the DevCli 4.0.0-beta.36 sources.

### M2 — Severity: nit — Status: fixed

- Location: source/Directory.Build.props:21

Opportunity (stale reason and unused path). The props comment gave a false reason for shipping no .snupkg, and the guide described symbol pushes that never happen here. Fixed in 75eb05cc: the comment now gives the embedded PDBs and the *.nupkg-only upload in workflow.yml as the reason. The guide says Amuru ships no separate .snupkg and points to the props file. It also says a tag-pinned rerun of a published version only skips duplicate pushes and repeats the site dispatch.

### M3 — Severity: nit — Status: fixed

- Location: tools/dev-cli/global-usings.cs:14

Opportunity (deletion). The global using for System.Text.Json had no remaining user. Fixed in 75eb05cc: the line is deleted. A search of tools/dev-cli found no code that uses the namespace, the DevCli release sources qualify their JSON types in full, and the implementer recorded a passing self-install after the removal.

## Reviewer notes

Reviewed the delta 3003c654..bbe41695 and the updated work.md record. Read the guide against release-command.cs, release-attestation-guard.cs, check-version-outcome.cs and the three release-pipeline files in the pinned DevCli 4.0.0-beta.36 package. Guard order, refusal text, remedies and the success banner agree. The guide's link to the DevCli source uses the commit in the package's nuspec. The symbol comment agrees with the upload path in workflow.yml, and the reference to guard 8 in workflow.yml is still correct. The removed System.Text.Json import has no remaining user in the local CLI. Both PublicAPI.Unshipped files hold only the header, so the bump to 3.0.0-beta.25 leaves no API entries to promote. All three earlier findings are fixed and there are no new ones.
