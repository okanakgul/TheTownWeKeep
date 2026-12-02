# UI, animation, and audio tickets

## TWK-020 — Choose the UI style and source icons and type

**Type** Task · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-004

Mock up the resource bar, building menu, and inspection panel. Source or draw resource, labor, housing, trade, and warning icons. Pick a readable font and record terms for imported fonts and icon sets.

**Acceptance** The mockup works against a game screenshot. Important states use text or shape as well as color, and the source of each external asset is recorded.

## TWK-021 — Connect the town HUD and placement controls

**Type** Story · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-014, TWK-020

Build the resource bar, days of food, current workforce, building picker, placement preview, and pause and speed controls. Connect inspection to cost, assignment, output, and stalled reasons.

**Acceptance** A player can staff a field, see why a sawmill is idle, place a cottage, and pause or resume using the normal game interface.

## TWK-022 — Build panels for restoration, trade, and the warning

**Type** Story · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-015, TWK-020

Display repair costs and rewards, the merchant offer and available stock, the warning and deadline, the grain allocation and cellar capacity, and the result of the visit.

**Acceptance** Players can explain what they will spend and gain before confirming a repair or trade. The warning shows when soldiers are expected and what provisions are at stake. The result explains what happened.

## TWK-023 — Build scenario, pause, and save menus

**Type** Story · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-016, TWK-017, TWK-020, TWK-027

Build the entry point for new games, difficulty selection, save and load, display and volume settings, restart, and exit. Give the player a readable message if a save fails.

**Acceptance** The Windows build can start a fresh chapter, change settings, save, return to the menu, and reload through normal controls. Settings survive a restart where relevant.

## TWK-024 — Animate the merchant arrival and departure

**Type** Task · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-007, TWK-015, TWK-018

Create a short boat route along the river with approach, moored idle, and departure states. Use simulation time to drive movement. Connect the trade panel to merchant availability and restore the correct boat state on load.

**Acceptance** The boat approaches and leaves the dock on cue, works when the game is paused or sped up, and appears in the correct state after a save is loaded. Visual glitches cannot repeat a trade or advance the story.

## TWK-025 — Add building motion and visual feedback

**Type** Task · **Priority** P1 · **Target** 0.1 polish · **Depends on** TWK-006, TWK-007, TWK-018

Use lightweight visuals for crop growth, active sawmill work, stockpile contents, and repair completion. Add restrained river motion or a boat wake if it reads from the main camera.

**Acceptance** Active and stalled structures look distinct at normal zoom. Production and construction effects follow game state, including pause and load.

## TWK-026 — Source ambience, effects, and optional music

**Type** Research · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-001

Source or record a river and woodland loop, light construction feedback, UI confirm and reject sounds, a boat cue, and a warning cue. Consider a short music bed if it fits the tone. Keep the creator, source, license, and attribution next to the files in use.

**Acceptance** Each required cue has a usable file with clear usage terms. Shortlisted music can be left for later if the ambience supports the first chapter.

## TWK-027 — Integrate and mix the first playable audio

**Type** Task · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-018, TWK-022, TWK-026

Set up ambience, effects, interface, and optional music groups. Trigger sounds from the correct game events, expose mix controls for settings, and choose a consistent ambience behavior for pauses and screen changes.

**Acceptance** The warning, boat, and major interface actions have clear sound plus visible feedback. Audio levels can be adjusted. Loading a save or opening a menu does not stack duplicate loops.

## TWK-028 — Write first-chapter text and status messages

**Type** Task · **Priority** P0 · **Target** 0.1 · **Depends on** None

Write the return-home introduction, dock objective, merchant greeting and offer, warning, possible visit outcomes, and chapter completion. Use the same names for resources and buildings across objectives, commerce, and the HUD.

**Acceptance** The text draft covers each scenario outcome. Each objective and state message tells the player what changed and what they can do next. Verify the copy fits the interface during TWK-029.

## TWK-029 — Add onboarding and accessibility basics

**Type** Story · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-021, TWK-022, TWK-023, TWK-028

Guide the player to place a producer, assign workers, feed the town, and repair the dock through short objective prompts. Provide control hints and readable focus, contrast, and text size at supported resolutions.

**Acceptance** A first-time tester can make planks and reach the dock objective without coaching. Placement errors and the soldiers' warning are understandable with sound muted and without relying on color alone.
