# The Town We Keep

The Town We Keep is a single-player settlement builder for Windows PC, planned in Unity. You return with the survivors to a river town an army has plundered. The old dock still stands, along with the remains of places your community once depended on. Build homes, bring people back, restore the town, and decide what to spend on preparing for the army's return.

The first playable is one complete chapter on one handcrafted map. Shelter the survivors, repair the trading dock, make the first trade, and get through the soldiers' return with enough food to keep the settlement going. Later patches add new decisions and give players a complete scenario or milestone that uses them.

## Unity project

Open the repository folder in Unity Hub with **Unity 6000.3.21f1**. The Unity project lives at the repository root with `Assets`, `Packages`, and `ProjectSettings`. It uses URP and the Input System, and the intended build target is Windows x64. Open [Bootstrap.unity](Assets/Scenes/Bootstrap.unity) for the starting scene.

## Design documents

| Document | What it covers |
|---|---|
| [Vision and story](Docs/Vision-and-Story.md) | The premise, tone, map, and what drives the player to rebuild. |
| [Game mechanics](Docs/Game-Mechanics.md) | Construction, labor, production, housing, trade, the army's return, and difficulty. |
| [Buildings and resources](Docs/Buildings-and-Resources.md) | What each building does, what it takes to build or restore, and when it enters the game. |
| [Playable releases](Docs/Playable-Releases.md) | The first scenario, patch sequence, implementation order, and playable checks. |
| [Art and assets](Docs/Art-and-Assets.md) | Visual direction, the asset brief, and how to evaluate and integrate a kit. |
| [First-playable asset list](Docs/First-Playable-Asset-List.md) | Chosen village reference, model sources, restoration states, and how to keep later art upgrades compatible. |
| [Production backlog](Docs/Backlog.md) | Jira-style tickets for sourcing and integrating assets, implementing the game, testing it, and shipping playable patches. |

Scenario lengths, costs, yields, and difficulty modifiers are starting points for playtesting.
