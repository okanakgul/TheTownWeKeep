# Patch 0.4 · Keep the town

Sustain food and defense upkeep through repeated visits. Parent epic TWK-042.

## TWK-070 — Define recurring visits and upkeep by preset

**Type** Design · **Priority** P2 · **Target** 0.4 · **Depends on** TWK-067

Specify warning windows, visit frequency, provisioning costs, and the influence of staffed defenses. Define what each difficulty setting changes and how an underprepared town can recover.

**Acceptance** The chapter has a visible finish condition. Forgiving, Standard, and Hard require meaningfully different preparation, with starting values recorded for tests.

## TWK-071 — Source and build the watchtower and guard post

**Type** Task · **Priority** P2 · **Target** 0.4 · **Depends on** TWK-005, TWK-070

Reuse timber, stone, and roof modules where they fit. Make recognizable tower and guard post silhouettes and a staffed state marker. Prepare selection colliders, footprints, and material variants.

**Acceptance** Both buildings are placeable and identifiable from the game camera. They look like structures the restored town can build from its existing materials.

## TWK-072 — Build and animate the chapel bell

**Type** Task · **Priority** P2 · **Target** 0.4 · **Depends on** TWK-051, TWK-070

Model or source a bell for the existing chapel attachment. Animate its swing, source the bell sound and a warning cue, and provide visible feedback when the bell rings.

**Acceptance** The bell fits the restored chapel and can signal a warning without audio. Sound and motion are ready to be triggered by the chapter events.

## TWK-073 — Implement recurring visit scheduling and outcomes

**Type** Story · **Priority** P2 · **Target** 0.4 · **Depends on** TWK-070

Schedule visits and warning windows using the difficulty data. Resolve each demand or loss once, record the result, and persist the next scheduled visit and any active preparation.

**Acceptance** Saving and loading near a deadline preserves the remaining time. Outcome and frequency match the selected preset and the chapter continues after a shortfall.

## TWK-074 — Implement staffing, upkeep, and defense effects

**Type** Story · **Priority** P2 · **Target** 0.4 · **Depends on** TWK-071, TWK-073

Allow players to assign guards from the workforce. Apply recurring upkeep and the planned protection only when the building's requirements are met. Define how it recovers when supplies or staff return.

**Acceptance** Assigning a guard reduces workers available elsewhere. Missing upkeep changes protection, and paying and staffing the buildings restores it. Reloading preserves the effect.

## TWK-075 — Wire the town's warning and defense feedback

**Type** Task · **Priority** P2 · **Target** 0.4 · **Depends on** TWK-072, TWK-073, TWK-074

Connect bell animation, warning audio, visit countdown, staffed and unstaffed status, upkeep rates, and protection details to game events. Show the town's expected exposure and the actual outcome.

**Acceptance** A tester can explain when the next visit is due and why a defense is active or inactive. A warning remains clear with sound muted and fires only once per event.

## TWK-076 — Assemble and balance the defense chapter

**Type** Story · **Priority** P2 · **Target** 0.4 · **Depends on** TWK-075

Add objectives for repeated visits and maintaining provisions and staffed defenses. Test how early investment, grain allocation, and trade affect the ability to keep the town running.

**Acceptance** Each preset has a viable route to completion. The chapter makes upkeep a meaningful tradeoff and gives players time to recover between visits.

## TWK-077 — Verify and package 0.4

**Type** Test · **Priority** P2 · **Target** 0.4 · **Depends on** TWK-076

Test fresh and 0.3 saves before a warning, after a visit, and with defense staffed or unpaid. Verify audiovisual cues, difficulty changes, and redistribution of workers. Check the Windows package, credits, and patch notes.

**Acceptance** A player can sustain the defenses through the required visits in the exported build. Older saves enter the new chapter with usable supply and worker state.
