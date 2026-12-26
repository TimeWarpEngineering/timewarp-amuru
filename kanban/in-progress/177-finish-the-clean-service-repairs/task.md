# Finish the clean service repairs

## Description

Task 175 stops `clean` from deleting folders that are not build output. These are the other findings on the same service. One of its tests deletes the build output of the checkout it runs in.

## Depends on

- 174
- 175

## Checklist

- [ ] **RR-gitrepo-02:** A clean test deletes the build output of the repository it runs in. Run it in a temporary repository, as `CleanAsync_RootBin_…` in the same file already does.
- [ ] **RR-gitrepo-04:** Tools exposes `ITerminal` without declaring `TimeWarp.Terminal`. Add `<PackageReference Include="TimeWarp.Terminal" />` to the Tools csproj. `RepoCleanService` is the only file in Tools that uses the package.
- [ ] **RR-gitrepo-12:** Delete `CleanLocalFeedAsync` from the package and its interface. This repository's dev CLI deletes its own packages under `artifacts/`.
- [ ] **RR-gitrepo-14:** Give `RepoCleanService` one delete method and one git call. Have `DeleteDirectoriesAsync` call `TryDeletePathAsync`. Read `git ls-files -z` once per clean and test each candidate against that set.
- [ ] Add a `PackageConformance.Check` test that fails when a public type comes from a package the csproj does not declare.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T3 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T3 in `repo-review/recommendations.md`, and RR-gitrepo-02, RR-gitrepo-04, RR-gitrepo-12, RR-gitrepo-14 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
