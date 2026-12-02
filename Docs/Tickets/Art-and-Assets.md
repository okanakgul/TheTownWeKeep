# Art and asset tickets

## TWK-001 — Turn the art brief into an asset list

**Type** Task · **Priority** P0 · **Target** Asset evaluation · **Depends on** None

List the cottage, camp, sawmill, field, stockpile, dock, boat, cellar, visible landmark ruins, terrain, UI art, and opening sound needs. Mark the intended screen size, grid footprint, style references, and any damaged, repaired, animated, or interactive states. Mark assets to source, adapt, or make as provisional until the kit comparison.

**Acceptance** The list tells a reviewer what must be visible in 0.1, what can ship later, and what the sample scene has to prove.

## TWK-002 — Source and check candidate packs

**Type** Research · **Priority** P0 · **Target** Asset evaluation · **Depends on** TWK-001

**Current state** Initial shortlist from the creators' listings. Sample imports and the final kit decision are pending.

| Candidate | What to test |
|---|---|
| [Kenney Fantasy Town Kit](https://kenney.nl/assets/fantasy-town-kit) | CC0 architecture candidate for quick cottage and workshop layouts. Check how well its pieces support damaged roofs and walls. |
| [Quaternius Medieval Village MegaKit](https://quaternius.itch.io/medieval-village-megakit) | CC0 modular architecture candidate. Start with the free Standard download and check which pieces it actually includes. The creator lists a paid Source edition with a Unity setup. |
| [Kenney Nature Kit](https://kenney.nl/assets/nature-kit) | CC0 trees, rocks, and foliage to test alongside the primary kit. Check scale and palette at the intended zoom. |
| [Kenney Watercraft Kit](https://kenney.nl/assets/watercraft-kit) | CC0 boat candidates. Check for a small wooden vessel that suits the setting and can dock at the planned scale. A simple custom hull is the fallback. |

**Acceptance** Record the creator, exact pack edition, source link, license terms, relevant formats, promising pieces, and gaps. Separate parts checked in downloaded samples from claims on the listing. Flag any purchase or custom work for a later decision.

## TWK-003 — Compare the kits at game scale

**Type** Research · **Priority** P0 · **Target** Asset evaluation · **Depends on** TWK-002, TWK-011

Build the same small riverbank scene with each architecture candidate. Show a cottage, a sawmill or similar workshop, a field, and a dock with damaged and repaired variants. Use the same lighting and camera framing. Record seams, pivot alignment, material cleanup, and how much effort it took to make the two landmark states.

**Acceptance** Side-by-side screenshots use the same default and closest gameplay zoom. Each candidate has notes on which buildings read quickly, which parts fit the grid, and which required assets need adapting or making.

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
