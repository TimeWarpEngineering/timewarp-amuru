# Repository review of timewarp-amuru: work log

Review state: `repo-review/state.md`.

## Waiting on Steven

The review is finished except for six answers. Of its 35 candidate tasks, T28, T29 and T30 wait for an answer, and T31 comes after T28 and T29. The rest can start now or after tasks that do not wait, apart from the small parts named below. Findings and task numbers are in `repo-review/disposition.md` and `repo-review/recommendations.md`.

1. **Should `Native` keep the file commands, folder search, dry-run preview and aliases that no org repo calls?** Task 127 decided to keep them. `Tail`, `PathResolver` and the two one-path `Direct` methods that ganda uses stay either way.
   - Recommendation: delete them.
   - Depends on it: task T28. It either deletes the code or fixes 16 findings in it.
2. **Must every public member of the Tools package have a caller in the org?** If yes, does that also remove what tasks 151 and 152 asked for by name: `NuGet().Verify`, `Pr().Checks`, `Release().List` and the typed gh results?
   - Recommendation: yes, delete them.
   - Depends on it: task T29, the gh part of T21, and `NuGet().Verify`, which stays until you answer.
3. **What should happen to decision records 0003, 0004, 0008, 0009 and 0010, which contradict the code? Are the unused mascot images needed outside git?**
   - Recommendation: none given.
   - Depends on it: only those files in task T10.
4. **May the state machine that decides how a command ends run in production?** Today two runners each decide it in their own code, and task 138 kept the machine in the tests.
   - Recommendation: run a benchmark before deciding.
   - Depends on it: task T30, which fixes how timeouts and strict exits are decided.
5. **Delete `WorktreeAddNewBranchAsync`, or do open task 166 and move ganda back to it?**
   - Recommendation: do task 166, because it names a consumer that wants the method.
   - Depends on it: only that method in task T15.
6. **Two late findings were never challenged by a second model. Should one check them, or do you accept them as they are?** RR-x-03: a dry-run preview does not show a change that only adds a final newline. RR-x-04: `tail` can use up memory on a stream with no line breaks. No org repo is known to hit either.
   - Recommendation: leave both unchallenged until a task touches that code.
   - Depends on it: nothing.

After the answers are recorded in `disposition.md`, `ganda repo review --resume 173` can finish the review.

## Session

- 2026-12-23 inventory: claude-opus-5-6 / 00da829e-4f8d-4eb1-93d4-939aec8498df
- 2026-12-23 boundary core: claude-opus-5-6 / ccbfc76c-4a30-41e4-88ae-b37ec6b2c770
- 2026-12-23 boundary jsonrpc: claude-opus-5-6 / f61f2a50-b6e0-42b6-ad2e-48e34ee5f609
- 2026-12-23 boundary gitrepo: claude-opus-5-6 / 07552632-a7f8-40f7-b717-38c9f7301ed1
- 2026-12-23 boundary build: claude-opus-5-6 / 95dc937a-3209-475b-87ef-05211aa22ffa
- 2026-12-23 boundary nativefs: claude-opus-5-6 / 638faaa7-552b-4fd1-90f9-49bc12253ba3
- 2026-12-23 boundary nativetext: claude-opus-5-6 / ffd2f4de-cf2e-4174-b2c5-28fc5121a8fb
- 2026-12-23 boundary dotnet: claude-opus-5-6 / 4b4d46b2-5ba9-435e-8847-8f1d912dd81e
- 2026-12-23 boundary ghfzf: claude-opus-5-6 / 5b6cdc28-4029-448d-9498-cbfeddd9e216
- 2026-12-23 boundary docs: claude-opus-5-6 / ed44d5d2-3568-42c3-81a7-d5f35580f33b
- 2026-12-23 synthesis: claude-opus-5-6 / deb89792-8845-4b43-9d64-1776d0287e4f
- 2026-12-23 challenge round 1: grok-4.7 / 784117
- 2026-12-23 challenge round 2: grok-4.7 / 01a2a31b-8682-79d1-8f7f-171b98f678ad wrote challenge/round-2/gpt-6.3-astra-01a2a321.md from gpt-6.3-astra / 01a2a321-59aa-7af3-b5ad-239f1ce34ab8 (this model revised the round-1 claims)
- 2026-12-23 disposition: claude-opus-5-6 / 9245a2ef-f0f4-4d05-a995-ed9fca00f301 (six owner questions: `repo-review/disposition.md`)
- 2026-12-23 recommendations: claude-opus-5-6 / 8f23301f-0631-46f1-a63f-6d9086f49c64 (35 candidate tasks: `repo-review/recommendations.md`; parked on six owner questions)
