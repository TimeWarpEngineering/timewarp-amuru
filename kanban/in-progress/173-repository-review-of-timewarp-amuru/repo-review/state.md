# Repository review state

- Phase: recommendations
- Status: parked
- Next action: the owner answers the six open questions (full text in `disposition.md`, Questions for the owner). No debate, ballot, or drift pass is open. (1) Should `Native` keep the file commands, folder search, dry-run preview, and aliases that no org repository calls? (RR-nativefs-10) (2) Is "a public member has a caller in the org" the rule for the Tools package, and does it also remove what tasks 151 and 152 asked for by name? (RR-x-01, RR-ghfzf-10) (3) What happens to decision records 0003, 0004, 0008, 0009, and 0010, and are the unused mascot images needed outside git? (part of RR-docs-04) (4) May the Ramani machine that decides how a command ends run in production? (RR-core-11) (5) Delete `WorktreeAddNewBranchAsync`, or do open task 166? (part of RR-gitrepo-10) (6) Who challenges RR-x-03 and RR-x-04, or are they accepted without a challenge? Then append each answer and final verdict under that ID's row in `disposition.md` (reference: Routing), and set the phase to `complete` when none is open
- Snapshot: 5fd887f85 (see scope.md, Local change identity)
- Updated: 2026-12-23 by claude-opus-5-6 / 8f23301f-0631-46f1-a63f-6d9086f49c64

## Budgets
| Budget | Limit | Used |
|--------|-------|------|
| Boundary reviews | 9 | 9 |
| Files per boundary reviewer | 40 | - |
| Challenge rounds | 2 | 2 |
| Debate iterations each | 3 | 0 |
| Launcher units per run | 24 | - |

## Checkpoints
- 2026-12-23 workspace created by ganda repo review -> state.md, scope.md
- 2026-12-23 inventory done, claude-opus-5-6 / 00da829e-4f8d-4eb1-93d4-939aec8498df -> scope.md, inventory.md, architecture.md
- 2026-12-23 boundary core done, claude-opus-5-6 / ccbfc76c-4a30-41e4-88ae-b37ec6b2c770 -> boundaries/core/opus-ccbfc76c.md
- 2026-12-23 boundary jsonrpc done, claude-opus-5-6 / f61f2a50-b6e0-42b6-ad2e-48e34ee5f609 -> boundaries/jsonrpc/opus-f61f2a50.md
- 2026-12-23 boundary gitrepo done, claude-opus-5-6 / 07552632-a7f8-40f7-b717-38c9f7301ed1 -> boundaries/gitrepo/opus-07552632.md
- 2026-12-23 boundary build done, claude-opus-5-6 / 95dc937a-3209-475b-87ef-05211aa22ffa -> boundaries/build/opus-95dc937a.md
- 2026-12-23 boundary nativefs done, claude-opus-5-6 / 638faaa7-552b-4fd1-90f9-49bc12253ba3 -> boundaries/nativefs/opus-638faaa7.md
- 2026-12-23 boundary nativetext done, claude-opus-5-6 / ffd2f4de-cf2e-4174-b2c5-28fc5121a8fb -> boundaries/nativetext/opus-ffd2f4de.md
- 2026-12-23 boundary dotnet done, claude-opus-5-6 / 4b4d46b2-5ba9-435e-8847-8f1d912dd81e -> boundaries/dotnet/opus-4b4d46b2.md
- 2026-12-23 boundary ghfzf done, claude-opus-5-6 / 5b6cdc28-4029-448d-9498-cbfeddd9e216 -> boundaries/ghfzf/opus-5b6cdc28.md
- 2026-12-23 boundary docs done, claude-opus-5-6 / ed44d5d2-3568-42c3-81a7-d5f35580f33b -> boundaries/docs/opus-ed44d5d2.md
- 2026-12-23 synthesis done, claude-opus-5-6 / deb89792-8845-4b43-9d64-1776d0287e4f -> synthesis.md, findings.md (8 merged, RR-x-01 and RR-x-02 added)
- 2026-12-23 challenge round 1 done, grok-4.7 / 784117 -> challenge/round-1/grok-4.7-784117.md
- 2026-12-23 challenge round 2 done, gpt-6.3-astra / 01a2a321-59aa-7af3-b5ad-239f1ce34ab8 -> challenge/round-2/gpt-6.3-astra-01a2a321.md
- 2026-12-23 disposition done, claude-opus-5-6 / 9245a2ef-f0f4-4d05-a995-ed9fca00f301 -> disposition.md (104 Accept, 3 Revise, 13 Escalate: 7 fact routes settled as Revise, 6 human routes open)
- 2026-12-23 recommendations done, claude-opus-5-6 / 8f23301f-0631-46f1-a63f-6d9086f49c64 -> recommendations.md, proposed-architecture.md (35 candidate tasks; Task column filled in findings.md)

## Failures
- 2026-12-23 boundary core: file budget (40) reached with 31 files read in full and 12 in excerpts; the other tests are sampled by name or skipped (coverage.md)
- 2026-12-23 boundary gitrepo: file budget (40) reached with 38 files read in full and 2 in part; the other tests are sampled by name (coverage.md)
- 2026-12-23 boundary build: file budget (40) exceeded, 50 mostly small files read in full; the style options of the root `.editorconfig` were not read (coverage.md)
- 2026-12-23 boundary nativefs: file budget (40) reached with 40 files read in full; the other 14 test files are sampled by name (coverage.md)
- 2026-12-23 boundary nativetext: file budget (40) reached with 40 files read in full; nothing in the boundary was skipped
- 2026-12-23 boundary dotnet: file budget (40) exceeded by 2; 23 of 27 test files are sampled by name or not read (coverage.md)
- 2026-12-23 boundary ghfzf: file budget (40) exceeded by 1; 8 of 18 test files were not read (coverage.md)
- 2026-12-23 boundary docs: 34 files read in full, within the budget; historical documents are sampled (coverage.md)
