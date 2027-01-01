# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 3003c654551b26399d6231540a3c72b8d5c45467..bbe41695ad377aa8814042286190581cded78daf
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
| nit | 0 | 2 | 0 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: documentation/developer/guides/releasing.md:125

Opportunity (documentation drift). The release guide did not match the shared pipeline's gates, refusals and success text. Fixed in 75eb05cc: Step 1 now says four checks and gives the attestation refusal and remedy. Step 2 covers an empty package set, a failed NuGet lookup, a version behind the latest, and 'version already released'. Step 5 quotes the Debug assembly refusal, and the success line matches the pipeline. The dev release section lists nine guards, including the release target walk and attestation. Each statement was checked against the DevCli 4.0.0-beta.36 sources.

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: source/Directory.Build.props:21

Opportunity (stale reason and unused path). The props comment gave a false reason for shipping no .snupkg, and the guide described symbol pushes that never happen here. Fixed in 75eb05cc: the comment now gives the embedded PDBs and the *.nupkg-only upload in workflow.yml as the reason. The guide says Amuru ships no separate .snupkg and points to the props file. It also says a tag-pinned rerun of a published version only skips duplicate pushes and repeats the site dispatch.

### M3 — Severity: nit — Status: fixed

- Axis: general
- Location: tools/dev-cli/global-usings.cs:14

Opportunity (deletion). The global using for System.Text.Json had no remaining user. Fixed in 75eb05cc: the line is deleted. A search of tools/dev-cli found no code that uses the namespace, the DevCli release sources qualify their JSON types in full, and the implementer recorded a passing self-install after the removal.

## Reviewer summary

Round 2 review of task 204 at bbe41695, covering the fix delta since 3003c654: the release guide, a comment in source/Directory.Build.props, and one removed global using. M1, M2 and M3 are fixed, and I found no new defects. I compared the guide with the release command and ReleasePipeline sources in the pinned TimeWarp.Nuru.DevCli 4.0.0-beta.36. The nine guards, the quoted refusals, the tag-pinned rerun behaviour and the success banner all match. The linked DevCli commit is the one recorded in the package's nuspec. The implementer's restated goal matches the task, so there is no misread to record. I ran no build, test, audit or hook. The recorded results cover a self-install after the import was removed and an audit rerun with zero failures. I added the review disposition to Results in work.md and left it unstaged for the host. One risk remains: the locate, download, verify and push steps have not run end to end from this repository, so the next release will be their first real run here.
