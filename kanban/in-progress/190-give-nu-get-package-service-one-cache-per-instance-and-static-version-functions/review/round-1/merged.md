# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 59fd804dcb130d59af4bb799a65a7d6e239999f7..b4d786f4df8c86179fdbfe3607ac9a67a24f3a57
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
- Location: kanban/in-progress/190-give-nu-get-package-service-one-cache-per-instance-and-static-version-functions/work.md:18

Opportunity, constructed. The caller migration says malformed registrations raise InvalidDataException, but not that this type is outside IOException. Trigger (constructed): nuget.org returns a registration index or page without its required fields; no record of one exists. Impact: ganda's filters in timewarp-ganda-repo/repo-check-version-service.cs:83 (HttpRequestException, IOException, JsonException) and timewarp-ganda/services/wave-release-gate.cs:170 (HttpRequestException, IOException, InvalidOperationException) do not list it, so the error could escape instead of becoming a reported failure. The notes also do not name ganda-nuget/endpoints/nuget-report-command.cs:254, which stores GetUpdateType as a string; that one is a compile error on upgrade. Fix: add InvalidDataException to those filters and move the report command to the enum when ganda upgrades. Recurrence: a ganda test whose INuGetPackageService double throws InvalidDataException. Wontfix rationale: constructed trigger, the code change belongs to ganda, and the places are now listed under Review disposition in work.md.

## Reviewer summary

Reviewed task 190 at b4d786f4 against the original task, the implementer's restatement, and the task 173 findings it comes from. The restatement matches the task, so there is no misread to record.

All three items are done. Each NuGetPackageService instance owns its cache, and there is one public constructor plus WithHandler. CompareVersions and GetUpdateType are static, GetUpdateType returns NuGetUpdateType, and ParseVersion is gone. A missing or malformed registration page now fails the whole read, and the next call retries.

I found no bugs. One nit is recorded as wontfix: the caller migration notes do not say that InvalidDataException is not an IOException, so ganda's existing catch filters will miss it. I added the ganda places to change to the review disposition in work.md.

I ran no build, tests or audit. The recorded results show a clean build, 12/12 and 26/26 on the two affected test files, and a clean audit. The full `./bin/dev test` run is not in that record, so CI has to cover it.

Follow-up: ganda will not compile against this version until its test doubles, handler constructor call and update-type strings are changed.
