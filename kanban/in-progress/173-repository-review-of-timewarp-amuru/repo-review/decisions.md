# Decisions

Steven's answers and decisions on this review, from 2026-12-25. A recommendation without a row is not decided yet. An accepted answer files no task and approves no paid review run.

## Answers to the owner questions

1. **Unused `Native` commands: delete them.** This covers the file commands, folder search, dry-run preview and aliases that no org repo calls, and replaces that part of task 127. `Tail`, `PathResolver`, and the one-path `Direct.SelectString` and `Direct.ReplaceInFiles` stay. T28 becomes the deletion. `RR-nativefs-10` is accepted.
2. **Every public member of the Tools package must have a caller in the org.** The unused members that tasks 151 and 152 asked for by name go too: `NuGet().Verify`, `Pr().Checks`, `Release().List` and the typed gh results. T29 becomes the deletion. `RR-x-01` and `RR-ghfzf-10` are accepted.
3. **Contradicted decision records: mark them superseded. Mascot images: keep them.** See the next section. T10 can go ahead in that form when it is filed.
4. **State machine that decides how a command ends: benchmark first.** T30 starts with the benchmark. Whether the machine runs in production is decided on its result. `RR-core-11` is accepted on that condition.
5. **`WorktreeAddNewBranchAsync`: keep it and do task 166.** T15 leaves that method alone.
6. **`RR-x-03` and `RR-x-04`: no challenge until a task touches that code.** `RR-x-03` needs no fix once T28 deletes the preview.

## Form of T10

**Decision records.** Do not delete them. In `documentation/conceptual/architectural-decision-records/approved/`, set the status of each to superseded and add the line on what the code does now:

| Record | What the code does now | Source |
|--------|------------------------|--------|
| 0003, opt-in caching | Nothing is cached and `Cached()` is gone. Every call runs the command again, as a shell does. A caller who wants a cached result keeps it in a C# variable. | Tasks 011, 013 and 018; removed on 2025-08-25 |
| 0004, no interfaces | `ICommandBuilder<TBuilder>` is public, and tests can replace commands with `CommandMock`, which needs no dependency injection. There is still no `ICommandResult`. | Interface added on 2025-07-14 and kept by task 100; `CommandMock` added by task 014 on 2025-08-25 |
| 0008, integration tests only | Tests run real commands and also use `CommandMock`. A failed command is reported in the result and no longer gives an empty string. | Task 014, 2025-08-25; the readme's "Error Handling" section |
| 0009, build scripts use raw `Process` | The dev CLI replaced the build scripts and references both Amuru projects. `ProcessStartInfo` is a banned symbol. | Task 017 still kept raw `Process`. The dev CLI was added on 2026-01-29, the ban on 2026-03-27, and task 080 recorded the rule |
| 0010, own `TestRunner` class | Tests use the TimeWarp.Jaribu framework. The helpers project is gone. | Task 065, 2026-01-29 |

**Mascot images.** All five files in `assets/mascot/` stay in the repo. Four of them are not used here, but Steven will use them elsewhere. No task may delete them.

## Recommendations

| Recommendation | Decision | Date |
|----------------|----------|------|
| T1 | Filed as task 174 | 2026-12-25 |
| T2 | Filed as task 176 | 2026-12-26 |
| T3 | Filed as task 175 (`RR-gitrepo-01`) and task 177 (`RR-gitrepo-02`, `04`, `12` and `14`) | 2026-12-26 |
| T4 | Filed as task 178 | 2026-12-26 |
| T5 | Filed as task 179 | 2026-12-26 |
| T6 | Filed as task 180 | 2026-12-26 |
| T7 | Filed as task 181 | 2026-12-26 |
| T8 | Filed as TimeWarpEngineering/timewarp-ganda#937 | 2026-12-26 |
| T9 | Filed as task 182 | 2026-12-26 |
| T10 | Filed as task 183 | 2026-12-26 |
| T11 | Filed as task 184 | 2026-12-26 |
| T12 | Filed as task 185 | 2026-12-26 |
| T13 | Filed as task 186 | 2026-12-26 |
| T14 | Filed as task 187 | 2026-12-26 |
| T15 | Filed as task 188 | 2026-12-26 |
| T16 | Filed as TimeWarpEngineering/timewarp-ganda#938. Changed on 2026-12-26: the service moves into ganda, because the check in `TimeWarp.Nuru.DevCli` has no git tag check | 2026-12-26 |
| T17 | Filed as task 189 | 2026-12-26 |
| T18 | Filed as task 190 | 2026-12-26 |
| T19 | Filed as task 191 | 2026-12-26 |
| T20 | Filed as task 192 | 2026-12-26 |
| T21 | Filed as task 193 | 2026-12-26 |
| T22 | Filed as task 194 | 2026-12-26 |
| T23 | Filed as task 195 | 2026-12-26 |
| T24 | Filed as task 196 | 2026-12-26 |
| T25 | Filed as task 197 | 2026-12-26 |
| T26 | Filed as task 198 | 2026-12-26 |
| T27 | Filed as task 199 | 2026-12-26 |
| T28 | Filed as task 200 | 2026-12-26 |
| T29 | Filed as task 201 | 2026-12-26 |
| T30 | Filed as task 202 | 2026-12-26 |
| T31 | Filed as task 203 | 2026-12-26 |
| T32 | Filed as TimeWarpEngineering/timewarp-ganda#939 | 2026-12-26 |
| T33 | Filed as TimeWarpEngineering/timewarp-nuru#646 | 2026-12-26 |
| T34 | Filed as TimeWarpEngineering/timewarp-nuru#647 | 2026-12-26 |
| T35 | Filed as task 204 | 2026-12-26 |

Every recommendation is filed. The dependencies follow the review, with more added for tasks that edit the same files. T12 also deletes the unused members of the `DotNet` builders that stay, as answer 2 decides. T35 waits for a released `TimeWarp.Nuru.DevCli` that has the shared release pipeline. `RR-docs-13` is added to task 167. `RR-core-07` and `RR-core-09` have no task, as the review recommends.
