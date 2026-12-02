# Later patch tickets

Use these epics to track the playable goals and the linked tickets to carry out the work. The patch sequence is in the [release plan](../Playable-Releases.md).

| Patch or feature | Individual tickets |
|---|---|
| 0.2 · Bring people home | [TWK-050–057](Patch-0.2-Bring-People-Home.md) |
| 0.3 · Turn the mill | [TWK-060–067](Patch-0.3-Turn-the-Mill.md) |
| 0.4 · Keep the town | [TWK-070–077](Patch-0.4-Keep-the-Town.md) |
| 0.5 · Build a trading town | [TWK-080–089](Patch-0.5-Build-a-Trading-Town.md) |
| Optional chapters and settler animation | [TWK-090–103](Optional-Features.md) |

## TWK-040 — Restore the chapel and welcome returning families

**Type** Epic · **Priority** P2 · **Target** 0.2 · **Depends on** TWK-057

Model the restored chapel from the existing footprint. Add family arrival visuals and arrival or repair audio, write household requests, and prepare the granary model and capacity UI if storage limits enter this chapter.

**Acceptance** A player can reopen the chapel and support the new families. A 0.1 save retains its progress and can reach the new goal.

## TWK-041 — Restore the watermill and open the flour trade

**Type** Epic · **Priority** P2 · **Target** 0.3 · **Depends on** TWK-067

Create staged mill prefab states, animate the working wheel, and add bakery art, flour and bread icons, sound cues, and the merchant order interface. Verify a route to obtain imported fittings.

**Acceptance** A player can finish the mill, see and hear it working, and complete an order for flour or bread.

## TWK-042 — Add defense buildings, cues, and upkeep

**Type** Epic · **Priority** P2 · **Target** 0.4 · **Depends on** TWK-077

Create the watchtower and guard post, the chapel bell upgrade and sound, status icons, and a staffed and unstaffed visual or UI state. Connect recurring visits, the warning and protection display, upkeep, and difficulty settings. Treat guards as an assigned town role for this chapter.

**Acceptance** Players can see the cost and protection before committing staff and supplies. Missed upkeep has a clear effect, and a player can complete the chapter by sustaining defenses through repeated visits.

## TWK-043 — Add deliveries, workshops, and the market hall

**Type** Epic · **Priority** P2 · **Target** 0.5 · **Depends on** TWK-089

Source or model road tiles, a warehouse, cart props, stoneworking and crafting workshops, and the market hall's restoration stages. Add delivery cues and show storage and route issues in building inspection.

**Acceptance** Players can finish the market hall and deliver a large order. They can identify where stock is held, how it will reach its destination, and why a shipment is delayed.

## TWK-044 — Evaluate settler models, rigs, and clips

**Type** Research · **Priority** P2 · **Target** 0.2 or later · **Depends on** TWK-004, TWK-035

Look for villagers that fit the town style at game zoom, verify commercial usage terms, and test a compatible rig with idle, walk, carry, and work clips. Compare using a ready-made set with adapting one model and rig in-house.

**Acceptance** A candidate walks, carries a prop, and plays a work loop in the Unity test scene. The decision records readability, retargeting quality, license, time to integrate, and an estimated performance cost.

## TWK-045 — Integrate visible settlers and work animations

**Type** Task · **Priority** P2 · **Target** After TWK-044 · **Depends on** TWK-102

Add walking, carrying, and idle or work visuals to selected buildings. Map animation and movement to visible activity, with simple behavior for distant characters and safe handling of pause, time speed, blocked locations, and saves.

**Acceptance** At normal zoom, settlers visibly carry out relevant work. The chapter remains finishable if an animation or route fails, and a representative town stays within the agreed performance budget.

## TWK-046 — Plan a winter and firewood chapter

**Type** Epic · **Priority** P2 · **Target** Later scenario · **Depends on** TWK-094

Define heat and firewood demand, source winter terrain and roof treatments, build the woodcutter's hut, and add weather and shortage cues. Decide how seasonal visuals are reused across existing buildings.

**Acceptance** The new scenario can be completed through advance preparation or recovery. Cold conditions and fuel demand are readable at the standard game zoom.

## TWK-047 — Prototype salvage and alternate town goals

**Type** Epic · **Priority** P2 · **Target** Later scenario · **Depends on** TWK-097, TWK-101

Test salvage on one named ruin and show how the immediate materials change its later repair costs and appearance. Sketch alternative outcomes for a trading, milling, or welcoming town, with a specific objective before committing to additional art.

**Acceptance** One salvage choice has a clear short-term benefit and lasting consequence. Each proposed town goal specifies the player decision and assets it would need.

## TWK-048 — Validate compatibility for each patch

**Type** Test · **Priority** P2 · **Target** Every patch after 0.1 · **Depends on** TWK-035

Load saved towns from the previous release, including a save during a trade or warning. Confirm new art has preserved selection, footprints, and building IDs. Verify audiovisual cues, production balance, difficulty, and the new chapter objective in the exported build.

**Acceptance** Older saves reach a playable state. The previous core loop still works and the new objective is finishable. Record the results with the package and release notes.
