# Delete the DotNet builders without a caller

## Description

Seven `DotNet` builder files and several methods on the others have no caller in the org. Three known bugs are in them.

## Depends on

- 180
- 184

## Checklist

- [ ] **RR-dotnet-09:** Delete `dot-net.workload.cs`, `dot-net.watch.cs`, `dot-net.sln.cs`, `dot-net.reference.cs`, `dot-net.package-search.cs`, `dot-net.list-packages.cs` and `dot-net.remove-package.cs`, with their tests and analyzer rows. `DotNet.Builder().WithArguments(…)` still reaches every command.
- [ ] Delete the unused members of the builders that stay: `NuGet()` `Delete`, `Verify`, `Why` and the source commands, `Tool()` `Update`, `List` and `Search`, `New()` `Search` and `Update`, and every `UserSecrets()` member except `List`. Search the org checkouts again first.
- [ ] Move `workload`, `watch`, `sln`, `solution`, `reference`, `list` and `remove` to `DotNetGapVerbs` in the same change. Without that the analyzer gives wrong advice for them.

## Constraints

- Closes RR-dotnet-01, RR-dotnet-02 and RR-dotnet-05, which are in the deleted files.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T12 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T12 in `repo-review/recommendations.md`, and RR-dotnet-09 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
