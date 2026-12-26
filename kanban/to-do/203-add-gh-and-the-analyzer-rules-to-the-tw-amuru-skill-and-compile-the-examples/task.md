# Add Gh and the analyzer rules to the tw-amuru skill and compile the examples

## Description

The skill does not mention `Gh`, and nothing checks that the examples in the documents compile.

## Depends on

- 182
- 183
- 185
- 186
- 187
- 188
- 200
- 201

## Checklist

- [ ] **RR-docs-02:** The `tw-amuru` skill teaches calls that the analyzer rejects, and omits `Gh`. Use a neutral command such as `npm` in those examples. Add a short `Gh` section and one line per analyzer rule. Add `--prerelease` to line 32.
- [ ] Add a test that compiles the C# examples in the readme, the guides and the skill.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T31 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T31 in `repo-review/recommendations.md`, and RR-docs-02 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
