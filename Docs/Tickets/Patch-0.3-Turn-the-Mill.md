# Patch 0.3 · Turn the mill

Restore the watermill and supply the first flour or bread order. Parent epic TWK-041.

## TWK-060 — Define mill stages and the grain economy

**Type** Design · **Priority** P2 · **Target** 0.3 · **Depends on** TWK-057

Set repair stages, starting costs, the source of imported fittings, and the intended uses of grain, flour, and bread. Define a starter order and a recovery path if its deadline passes.

**Acceptance** The town can keep feeding households while the mill is repaired. Every required material has a source in this chapter.

## TWK-061 — Source and model the mill restoration stages

**Type** Task · **Priority** P2 · **Target** 0.3 · **Depends on** TWK-005, TWK-060

Source or make stonework, timber, wheel parts, and fitted metal. Assemble the planned repair stages at the existing foundation and prepare the wheel pivot and effect attachment points.

**Acceptance** Each stage is distinguishable at game zoom and reuses the saved ruin location and selection footprint.

## TWK-062 — Build the bakery and food props

**Type** Task · **Priority** P2 · **Target** 0.3 · **Depends on** TWK-005, TWK-060

Source or model the bakery, oven, flour sacks, and bread props. Standardize materials, colliders, footprints, and production effect attachment points.

**Acceptance** The bakery reads as a distinct workshop and can be placed and inspected on the game grid. Props match the mill and merchant stock.

## TWK-063 — Animate the mill wheel and add workshop audio

**Type** Task · **Priority** P2 · **Target** 0.3 · **Depends on** TWK-061, TWK-062, TWK-064

Animate the wheel, add restrained bakery activity cues, and source or create the wheel and baking sounds. Drive the cues from repaired and working states using game time.

**Acceptance** The wheel starts, stops, and reloads in the expected state. Both workshops signal activity at normal zoom and avoid duplicate sound loops.

## TWK-064 — Implement staged restoration and the food recipes

**Type** Story · **Priority** P2 · **Target** 0.3 · **Depends on** TWK-060, TWK-061, TWK-062

Connect mill stages to committed materials and labor. Configure grain-to-flour and flour-to-bread recipes, household consumption, and save data for paid and in-progress stages.

**Acceptance** A player can complete each stage, produce flour and bread, and resume a saved repair without losing materials or paying twice.

## TWK-065 — Add fittings and rotating merchant orders

**Type** Story · **Priority** P2 · **Target** 0.3 · **Depends on** TWK-060, TWK-064

Add a reliable route to import the first fittings. Implement rotating offers and an optional deadline on orders. Track the offered, fulfilled, and expired states across visits.

**Acceptance** The merchant offers the fittings in time to complete the chapter. A missed order has a visible outcome and a later trade opportunity.

## TWK-066 — Update production, restoration, and trade UI

**Type** Task · **Priority** P2 · **Target** 0.3 · **Depends on** TWK-064, TWK-065

Add flour, bread, and fitting icons. Show completed and remaining repair stages, missing inputs, order requirements, and a goal that leads to the first flour or bread delivery.

**Acceptance** A tester can find where to get fittings, understand a stalled recipe, and fulfill an order using the game interface.

## TWK-067 — Verify and package 0.3

**Type** Test · **Priority** P2 · **Target** 0.3 · **Depends on** TWK-063, TWK-066

Test from a 0.2 save and a fresh scenario. Check loading mid-repair and mid-order, recovering after an expired order, and all imported files and credits. Smoke-test the Windows package and write patch notes.

**Acceptance** Players can restore the mill and fulfill the target order. Saved resources and completed work survive the update.
