# Correct the install commands, the ScriptContext guide and the readme links

## Description

The install commands give 2.0.0 while the readme describes 3.0, the ScriptContext guide does not compile, and the readme's relative links do not work on nuget.org.

## Checklist

- [x] **RR-docs-03:** The install commands give 2.0.0, but the readme describes 3.0. Add `--prerelease` to the commands and `@*-*` to the runfile examples while 3.0 is in beta. Delete the version sentence at `readme.md:55` and link to GitHub Releases.
- [x] **RR-docs-05:** The ScriptContext guide does not compile. Use `CaptureAsync` with `GetStdoutLines()`, and `RunAsync`. Remove both properties from the guide and the samples.
- [x] **RR-docs-15:** Use absolute URLs in the readme, because it is also the nuget.org page. Use the raw GitHub URL for the image and full GitHub URLs for the links. The logo at `readme.md:20` already does this.
- [x] **RR-docs-02:** Fix the examples in the `tw-amuru` skill that the analyzer rejects (`skills/tw-amuru/SKILL.md:43` and `:49`): use a neutral command such as `npm`.

## Constraints

- Leave `documentation/user/installation.md` alone. Task 183 deletes it.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T9 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T9 in `repo-review/recommendations.md`, and RR-docs-03, RR-docs-05, RR-docs-15, RR-docs-02 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
