# Fix the arguments, telemetry and API keys of the DotNet builders in use

## Description

A tool run through `Tool().Run()` never sees its own `--help`, one span describes only the last of several commands, and NuGet API keys are visible on the command line.

## Checklist

- [x] **RR-dotnet-03:** `Tool().Run()` loses a tool's `-h` or `--help`. Emit `--` before the tool's arguments when there are any, as `DotNet.Run()` does. ganda then drops its own.
- [x] **RR-dotnet-07:** The `build.*` tags describe only the last of several commands. Add one `ActivityEvent` per command that carries the three values, and keep the tags for commands that run one builder. This needs no `ActivitySource`, which the Design rules out. Skip msbuild calls that only query.
- [x] **RR-dotnet-04:** Three `Run` options are passed to the program instead of to `dotnet run`. Delete all three methods. A method that is documented to send a stray argument has no correct use.
- [x] **RR-dotnet-08:** Pass NuGet API keys through the environment, not the command line. The pinned SDK's help says push and delete read `NUGET_API_KEY`, and push also reads `NUGET_SYMBOL_API_KEY`. Have `WithApiKey` and `WithSymbolApiKey` set those variables on the child process. Callers need no change.

## Constraints

- `timewarp-ganda` passes its own `--` (`tools/dev-cli/endpoints/test-coverage-session.cs`). It must drop that when it takes the new package, or the tool gets a second one. Say so in `work.md`.
- No push to a real feed as a test. Prove from the pinned SDK's help or source, or against a local fake feed, that it reads `NUGET_API_KEY` for the way we call it. An SDK that ignores the variable would push without a key.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T6 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T6 in `repo-review/recommendations.md`, and RR-dotnet-03, RR-dotnet-07, RR-dotnet-04, RR-dotnet-08 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
