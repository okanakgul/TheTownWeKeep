# Playable releases

## 0.1 · Return home

Target a complete 20–30 minute first session on one handcrafted map. Treat the time, population, and resource numbers as playtest targets.

1. **Start from the ruins.** Begin with eight settlers, a shared stockpile, a repairable dock and cellar, and the chapel and mill visible. Surface a simple objective and starting provisions.
2. **Bring the town online.** Place a logging camp, sawmill, field, and cottages. Assign workers and get logs, planks, and grain moving. The player can favor early housing or put the first planks into the dock.
3. **Open trade.** Complete the dock repair, see the first merchant arrive, and make the introductory barter exchange. The merchant gives the warning about the soldiers.
4. **Prepare and recover.** Show the deadline and food demand. Let the player set aside grain, restore the optional cellar, or increase food supply. Resolve the visit and present the result. Complete the chapter when the town has enough provisions to sustain itself again, and let the player keep playing. Growing to 16 settlers is a playtest target for an optional follow-on goal.

### Implementation order

Start with the [asset evaluation milestone](Backlog.md#start-here). Use a small Unity scene to test scale, readability, and how to build a landmark in two states. Once that visual baseline is chosen, use the following order for gameplay work while art, animation, audio, and interface tasks continue alongside it.

- **Placement and controls.** Build the map, camera pan and zoom, grid placement, resource display, building inspection, and pause and speed controls.
- **First production chain.** Staff a logging camp and sawmill, track output in the shared stockpile, and spend the planks to build a cottage. Test this in the normal scenario scene.
- **Food and population.** Add crop production, consumption, available work slots, arrivals, and shortage feedback. Balance early food, labor, and timber constraints together.
- **Restoration and the merchant.** Add the ruined dock, repair labor, merchant visit, usable barter offer, and first trade objective.
- **Pressure and recovery.** Add the warning, grain allocation, optional cellar, event result, and chapter completion. Expose the difficulty presets and tune their starting reserves, yields, consumption, and threat effects.
- **Saving and Windows build.** Persist town state, settings, and event progression. Test save and load from the game menus and verify the exported Windows build from a fresh launch.

### Playable checks

- A new player can start the scenario, understand the resource panel, place buildings, and complete the chain from logs to a cottage.
- A player can complete the chapter by at least two preparation strategies. The dock-first and housing-first openings both have a route to recovery.
- The merchant offer and soldiers' warning appear in order. Repair assignments, barter exchanges, shortage effects, and the visit each resolve once even if the player saves and loads midway.
- A shortfall explains which supplies were lost and how much is needed to recover. The player can reach chapter completion after a poor visit.
- Difficulty changes resource and threat outcomes visibly. Each preset has a viable opening and a working first trade.

### 0.1 implementation and verification

The Bootstrap scene is wired to the chapter, including grid placement, workers, food, trade, the soldiers' demand, recovery, local saves, and PC controls. The runtime art and audio are original and follow the village palette. The [asset list](First-Playable-Asset-List.md) records the source candidates and why the first build uses original art.

The [.NET smoke check](../Tests/FirstPlayable/Program.cs) completed a housing-first and a dock-first route on each difficulty. It also checked food-shortage recovery, merchant and visit save states, duplicate payments, and invalid save data. Runtime scripts compiled with warnings treated as errors for the Unity Editor and Windows configurations against the installed Unity version. In-editor visual checks and the Windows package remain pending because the CLI could not connect to Unity's licensing service.

## Subsequent patches

| Patch | Add | Playable goal |
|---|---|---|
| **0.2 · Bring people home** | Chapel restoration, returning households with small requests, and a granary when storage limits are introduced. | Reopen the chapel and support a new group of returning families. |
| **0.3 · Turn the mill** | Staged watermill repair, imported fittings, bakery, and rotating merchant orders. | Restore the watermill and supply the first flour or bread order. |
| **0.4 · Keep the town** | Recurring threats, a bell upgrade, a watchtower and guard post, and maintenance. | Get through repeated visits while covering food and defense upkeep. |
| **0.5 · Build a trading town** | Roads, local deliveries, a warehouse, local production of building materials, and staged market hall restoration. | Open the market hall and supply an order that requires a working delivery network. |

Winter and firewood, salvaging ruins, and alternate town specializations can each become a follow-on scenario when ready. Each patch should deliver a complete new decision and an objective that uses it. Its scope can shrink to preserve that goal and a playable build.

The [later patch backlog](Tickets/Later-Patches.md) links to the individual sourcing, art, animation, audio, interface, implementation, and release tickets for each patch.

## Patching and saves

- Keep building and resource definitions editable in Unity. Use shared production and restoration logic and stable IDs for content. Keep simulation values separate from the visual prefab so new art and tuning can ship independently.
- Version save data from the first playable. Persist placements, inventories, worker assignments, progress and paid materials, active trading opportunities, threat timing and outcome, and scenario progress. Give new content sensible defaults in older saves.
- Check older saves made before and during the merchant visit and threat event. A patch should preserve committed resources and completed objectives. Give existing saves a clear way to reach new objectives if the update adds to their scenario.
- Give each build a version and short patch notes explaining what a returning player can do. Verify the new objective and the previous scenario's core loop before distributing the Windows build.
