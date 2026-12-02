# Art and asset tickets

## TWK-001 — Turn the art brief into an asset list

**Type** Task · **Priority** P0 · **Target** Asset evaluation · **Depends on** None

List the cottage, camp, sawmill, field, stockpile, dock, boat, cellar, visible landmark ruins, terrain, UI art, and opening sound needs. Mark the intended screen size, grid footprint, style references, and any damaged, repaired, animated, or interactive states. Mark assets to source, adapt, or make as provisional until the kit comparison.

**Acceptance** The list tells a reviewer what must be visible in 0.1, what can ship later, and what the sample scene has to prove.

**Status** Done. See the [first-playable asset list](../First-Playable-Asset-List.md).

## TWK-002 — Source and check candidate packs

**Type** Research · **Priority** P0 · **Target** Asset evaluation · **Depends on** TWK-001

**Status** The [first-playable asset list](../First-Playable-Asset-List.md) records the named models and visual direction. The archives were unavailable in this session. The first playable uses original 3D art with a shared palette. Any future pack import still needs archive, license, and camera checks.

| Candidate | What to test |
|---|---|
| [Quaternius Medieval Village Pack](https://poly.pizza/bundle/Medieval-Village-Pack-NsHhjhlrfY) | Primary visual foundation. Check Fantasy House, Fantasy Sawmill, and their matching props. Listed as CC0 in FBX and GLB. |
| [Quaternius Pirate Kit](https://poly.pizza/bundle/Pirate-kit-0q5ulmIYqQ) | Dock, Dock Broken, and Small Ship are named candidates. Check footprint, mooring, and the wood palette beside the village assets. Listed as CC0 in FBX and glTF. |
| [Quaternius Ultimate Fantasy RTS](https://poly.pizza/bundle/Ultimate-Fantasy-RTS-nSDjmACoSU) | Storage Shed, Logs, Farm Dirt, Crops, trees, and rocks are available to adapt. Listed as CC0 in FBX and glTF. |
| [Quaternius Ultimate Crops](https://quaternius.com/packs/ultimatecrops.html) | Optional crop growth meshes. Listed as CC0 in FBX, OBJ, and Blend. |

**Acceptance** Record the creator, exact pack edition, source link, license terms, relevant formats, promising pieces, and gaps. Separate parts checked in downloaded samples from claims on the listing. Flag any purchase or custom work for a later decision.

## TWK-003 — Check the selected assets at game scale

**Type** Research · **Priority** P0 · **Target** Asset evaluation · **Depends on** TWK-002, TWK-011

Build a small riverbank scene using the Medieval Village Pack cottage and sawmill as references. Add a field and both dock states, with the merchant boat alongside. Record scale, seams, pivot alignment, and material changes needed to make the waterfront fit.

**Acceptance** Screenshots show the selected assets together at the default and closest gameplay zoom. Notes identify which parts fit the grid and style and which need work.

## TWK-004 — Choose the art baseline

**Type** Decision · **Priority** P0 · **Target** Asset evaluation · **Depends on** TWK-003

Record the primary kit, palette, grid size, default camera framing, and plans for the dock, boat, cellar, chapel, and mill. Note whether the same art can extend to the market hall and watchtower. Estimate which gaps are simple variants and which need new models.

**Acceptance** One art baseline and a source, adapt, or make decision for each 0.1 asset are recorded alongside a representative screenshot.

## TWK-005 — Import and standardize the selected assets

**Type** Task · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-004

Import the pieces in use, retain the applicable licenses and provenance, and set consistent units, pivots, materials, and colliders. Put project-specific prefab variants and material changes in project-owned folders so the originals can be updated.

**Acceptance** A clean project checkout opens the sample scene with intact references, correct scale and materials, and no missing shaders. The imported asset list traces each pack to its source and license.

## TWK-006 — Build the production and housing prefabs

**Type** Task · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-005

Assemble the cottage, logging camp, sawmill, crop field, and stockpile. Distinguish their function by shape and props. Specify placement footprint, selection collider, label position, and attachment points for activity effects.

**Acceptance** All five prefabs can be placed or shown in the scenario at correct scale. They are visually distinguishable at the normal zoom and selection works at their edges.

## TWK-007 — Build the dock, cellar, and merchant boat prefabs

**Type** Task · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-005

Make ruined and repaired forms of the dock and cellar. Prepare the boat prefab, its orientation and waterline, and a mooring point on the dock.

**Acceptance** Restoration preserves the footprint and selection area. The moored boat sits correctly alongside the repaired dock, and the repaired and ruined states are identifiable from the gameplay camera.

## TWK-008 — Build the chapel and watermill ruins

**Type** Task · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-005

Place a damaged chapel with a recognizable roofline and a mill ruin with a recognizable wheel. Set attachment points for later restored pieces and preserve the site footprint for follow-on patches.

**Acceptance** The ruins are easy to identify on the starting map, and their saved location can be reused by future restored states.

## TWK-009 — Produce the first river map

**Type** Task · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-005, TWK-007, TWK-008, TWK-012

Dress the handcrafted map with terrain, water, woods, rocks, and lighting. Keep room for several layouts near the starting stockpile, and make the dock, cellar, chapel, and mill visible from useful camera positions.

**Acceptance** Buildable ground and obstacles line up with placement feedback. Marked landmark sites, fields, and trees remain clear at typical zoom. The starting camera frames the town and river without hiding the dock.
