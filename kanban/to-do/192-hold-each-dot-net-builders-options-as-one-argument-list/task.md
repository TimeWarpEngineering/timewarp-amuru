# Hold each DotNet builder's options as one argument list

## Description

Each option of a `DotNet` builder is a field, a method and an `if`. The code that writes properties is copied between builders and breaks on a semicolon.

## Depends on

- 180
- 191

## Checklist

- [ ] **RR-dotnet-10:** Hold each builder's options as data, not as a field, a method, and an `if`. Give the builders one small argument list with three operations: set a flag, set a value (a later call replaces it), and add a repeated value. Each `With…` method becomes one line that names its flag, and `Build()` writes positionals and then the list. The fields and the `if` blocks go.
- [ ] **RR-dotnet-14:** Make `WithArguments` mean the same thing on every builder. Append everywhere, and take a non-null `params` list. An empty string is a valid program argument, so do not reject it.
- [ ] **RR-dotnet-06:** A property value that contains a semicolon is rejected. Write `;` as `%3B` in one shared function that formats a property. Callers who already escape are unaffected.
- [ ] **RR-dotnet-15:** `dot-net.md` disagrees with the builders. Correct the text. The hand-kept lists of which builder has which method can go once RR-core-12 and RR-dotnet-11 make the answer "all of them".

## Constraints

- Many tests compare command text and need new expected text. Check that each change in the text is meant.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T20 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T20 in `repo-review/recommendations.md`, and RR-dotnet-10, RR-dotnet-14, RR-dotnet-06, RR-dotnet-15 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
