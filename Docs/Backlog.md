# Production backlog

These are Jira-style issues tracked in Markdown. Each has a stable key, type, priority, dependencies, and acceptance criteria. The design documents describe the game. These issues describe work someone can pick up and verify.

| Epic | Issues | Deliverable |
|---|---|---|
| [Art and assets](Tickets/Art-and-Assets.md) | TWK-001–009 | A sourced and tested art direction, followed by usable props, terrain, and first-playable prefabs. |
| [Unity and first playable](Tickets/Unity-and-First-Playable.md) | TWK-010–018 | A Unity project and a complete chapter from returning home through the first trade and recovery. |
| [UI, animation, and audio](Tickets/UI-Animation-and-Audio.md) | TWK-020–029 | Readable controls and game feedback, moving world elements, sound, and onboarding. |
| [QA and PC release](Tickets/QA-and-PC-Release.md) | TWK-030–035 | A tested and packaged Windows build and a repeatable patch process. |
| [Later patches](Tickets/Later-Patches.md) | TWK-040–048, TWK-050–103 | Detailed work for patches 0.2–0.5, plus optional scenarios and settler animation. |

## Start here

**Find the assets that define the game first.** A small sample at the actual camera angle will tell us whether we can build a convincing river town and whether the same pieces work for a ruined and repaired landmark. That decision affects grid dimensions, proportions, and how much custom work every patch will require.

1. List first-playable assets and the cases a kit has to support in [TWK-001](Tickets/Art-and-Assets.md#twk-001--turn-the-art-brief-into-an-asset-list).
2. Compare the free architecture candidates and shortlist supporting props, terrain, and a merchant boat in [TWK-002](Tickets/Art-and-Assets.md#twk-002--source-and-check-candidate-packs). The first source links are already recorded there.
3. Set up a minimal Unity project and test camera in [TWK-010](Tickets/Unity-and-First-Playable.md#twk-010--create-the-unity-project) and [TWK-011](Tickets/Unity-and-First-Playable.md#twk-011--build-the-camera-and-asset-test-scene). These can run alongside sourcing.
4. Build the same riverbank sample with two candidates and compare them in [TWK-003](Tickets/Art-and-Assets.md#twk-003--compare-the-kits-at-game-scale). Pick one primary kit or palette and record the make, adapt, or source decision for visible gaps in [TWK-004](Tickets/Art-and-Assets.md#twk-004--choose-the-art-baseline).
5. Once the baseline is chosen, build the chapter with simple stand-ins wherever final models, animation, or audio are still in progress. Replace them through the prefab and presentation tickets.

## Tracking work

- **P0** is needed for asset selection or the first playable. **P1** adds polish to 0.1 and can move to a later build. **P2** is targeted to a later patch.
- The dependency field lists jobs that must supply something for the ticket to finish. Use it to sequence work that can run in parallel. The source-check work in TWK-002 has started. The other tickets begin in the backlog.
- A ticket is done when its acceptance criteria can be demonstrated in the relevant scene, build, or checked-in document. Record the outcome with a screenshot, build version, or reproduction steps as appropriate.
- The [release plan](Playable-Releases.md) defines the player-facing goal for each patch. Patch tickets specify the work and observable result. Exact costs, tuning, and asset choices are decisions within those tickets.
