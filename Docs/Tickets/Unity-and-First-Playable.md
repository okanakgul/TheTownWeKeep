# Unity and first playable tickets

## TWK-010 — Create the Unity project

**Type** Task · **Priority** P0 · **Target** Asset evaluation · **Depends on** None

Create the Unity project in the repository. Record the editor version, render pipeline, approved packages, and Windows build target. Set version-control rules for Unity source, metadata, generated folders, and any large assets.

**Acceptance** A clean checkout opens in the recorded editor, loads an empty test scene and builds a Windows executable. Unity-generated cache files stay out of version control.

**Status** Project sources created at the repository root with Unity 6000.3.21f1, URP 17.3.0, Input System 1.20.0, and a bootstrap scene registered for builds. The editor recognized the project path. Both automated launches exited during Unity license validation with code 198, so opening the scene and building Windows x64 still need to be verified with an active Unity Editor license.

## TWK-011 — Build the camera and asset test scene

**Type** Task · **Priority** P0 · **Target** Asset evaluation · **Depends on** TWK-010

Create a small riverbank scene template with a scale reference, basic lighting, and the proposed raised game camera. Support mouse and keyboard pan and zoom with representative limits.

**Acceptance** The scene shows the selected village and waterfront assets in consistent lighting and framing at the default and closest gameplay zoom. The camera can inspect the riverbank and cottages without clipping through the ground.

## TWK-012 — Create the scenario map layout and grid

**Type** Task · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-004, TWK-011

Lay out the starting stockpile, playable ground, river, woodland, and landmark sites. Define grid coordinates, placement obstacles, terrain categories, and persistent site IDs. Give river structures a clear placement and selection footprint.

**Acceptance** A placement test can distinguish valid ground, occupied ground, water, and reserved landmark sites. Ruin sites preserve their identity as scenes and art change.

## TWK-013 — Implement building placement and repair jobs

**Type** Story · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-012

Define editable building costs and footprints, reusable construction and repair jobs, and a way to connect each building definition to its prefab. Implement placement preview, selection, cost commitment, progress, and completed-state visuals.

**Acceptance** A cottage can be placed, staffed, and finished with the listed materials. Invalid placement shows its reason and spends nothing. Advancing or completing an active job does not charge its cost again.

## TWK-014 — Run the shared stockpile, labor, and production

**Type** Story · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-013

Implement game time, shared stock, worker assignment, production cycles, housing, food use, shortage feedback, and returning households. Make it possible to pause and change speed from a debug control before the UI is ready.

**Acceptance** Logs become planks, planks build a cottage, a field supplies grain, and a household arrives once it has housing and enough food. A stalled producer reports whether it needs workers or materials. Pause stops the simulation.

## TWK-015 — Connect dock restoration, trade, and the first visit

**Type** Story · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-013, TWK-014

Tie dock completion to a merchant visit and the first barter offer. After the trade, show the soldiers' warning. Support allocating grain, protecting supplies in the cellar, resolving the visit, and completing the chapter after the town recovers.

**Acceptance** The first trade advances the chapter once. The visit reports delivered, lost, and protected provisions as applicable. Paying the demand and recovering after a shortage are both playable paths to chapter completion.

## TWK-016 — Implement scenario difficulty presets

**Type** Story · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-014, TWK-015

Configure Forgiving, Standard, and Hard in editable data. Apply the chosen yields, consumption, starting supplies, warning time, and grain demand when starting a scenario. Expose a readable comparison for the start screen.

**Acceptance** The same starting decisions produce measurable differences between settings. All presets have a working route to the first trade, and the save retains the chosen preset.

## TWK-017 — Implement versioned saves and loading

**Type** Story · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-015, TWK-016

Save and load town inventories, building placements and IDs, workers, repair commitments and progress, simulation time, trade state, and chapter state. Handle an unreadable save or an interrupted write without damaging the last usable slot.

**Acceptance** A save made during construction, a merchant visit, or the warning reloads into the same phase. Costs, trades, and the soldiers' visit resolve once. A failed load gives a clear message.

## TWK-018 — Assemble the playable scenario scene

**Type** Task · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-006, TWK-009, TWK-015, TWK-016

Connect placement definitions to production prefabs. Configure starting settlers, supplies, landmark sites, and the merchant's route. Add the opening camera and start state for a fresh chapter.

**Acceptance** A clean start opens the dressed map with the correct population and stock. Every first-playable building uses its intended visual. The scenario can reach its completion state using the available development controls.
