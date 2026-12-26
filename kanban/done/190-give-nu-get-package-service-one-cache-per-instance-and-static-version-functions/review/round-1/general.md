# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 59fd804dcb130d59af4bb799a65a7d6e239999f7..b4d786f4df8c86179fdbfe3607ac9a67a24f3a57
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: kanban/in-progress/190-give-nu-get-package-service-one-cache-per-instance-and-static-version-functions/work.md:18

Opportunity, constructed. The caller migration says malformed registrations raise InvalidDataException, but not that this type is outside IOException. Trigger (constructed): nuget.org returns a registration index or page without its required fields; no record of one exists. Impact: ganda's filters in timewarp-ganda-repo/repo-check-version-service.cs:83 (HttpRequestException, IOException, JsonException) and timewarp-ganda/services/wave-release-gate.cs:170 (HttpRequestException, IOException, InvalidOperationException) do not list it, so the error could escape instead of becoming a reported failure. The notes also do not name ganda-nuget/endpoints/nuget-report-command.cs:254, which stores GetUpdateType as a string; that one is a compile error on upgrade. Fix: add InvalidDataException to those filters and move the report command to the enum when ganda upgrades. Recurrence: a ganda test whose INuGetPackageService double throws InvalidDataException. Wontfix rationale: constructed trigger, the code change belongs to ganda, and the places are now listed under Review disposition in work.md.

## Reviewer notes

Reviewed the full product and test diff, the public API files, the recorded results, the task 173 findings behind this task, and the ganda callers on its master checkout.

Cache: Registrations is now a readonly instance field, ProcessRegistrations is deleted, and only the HTTP client is static. In-flight sharing, dropping of failed and index-404 reads, and caller-only cancellation are unchanged. The private constructor takes the send delegate, so one public constructor remains, and WithHandler still rejects null and leaves the handler with the caller.

Incomplete reads: the index and every page must have an items array, a page without inline items must have a valid absolute http or https @id, and every leaf must have a parseable version. Otherwise InvalidDataException is thrown. The page 404 branch is gone, so EnsureSuccessStatusCode raises HttpRequestException. An index 404 still means the package is absent. Rejecting an unreadable leaf goes slightly past the task's wording but follows the same rule against partial lists, and it is documented.

Version functions: they are off the interface, static, and return the enum with the same classification logic as before. No caller of ParseVersion turned up in the search of other org repositories.

Public API: the removed and added lines match the source, and the Shipped file is untouched as the repository rules require. The Design region matches the new behavior.

Tests: they cover separate instances, a missing second page followed by a retry, seven malformed shapes, numeric prerelease ordering, and all five enum values. The deleted tests covered only the deleted ParseVersion. The test counts in the record match the files.

Conclusion: correct and complete, with one non-blocking nit about the ganda migration notes.
