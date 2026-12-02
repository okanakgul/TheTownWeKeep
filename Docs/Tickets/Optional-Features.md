# Optional scenarios and settler animation

These features can enter the roadmap after their prerequisites. Their release numbers are open.

## TWK-090 — Define the winter chapter and recovery path

**Type** Design · **Priority** P2 · **Target** Winter scenario · **Depends on** TWK-035

Set the lead time to winter, the effect on food production, the household firewood demand, and the chapter objective. Define how a town can recover after running low on fuel.

**Acceptance** Forecast, costs, and outcomes are specified for each difficulty preset, and at least two viable preparation strategies are described.

## TWK-091 — Source winter treatments and model the woodcutter's hut

**Type** Task · **Priority** P2 · **Target** Winter scenario · **Depends on** TWK-005, TWK-090

Test reusable snow or frost treatments for ground, roofs, and trees. Source or build the woodcutter's hut, firewood stacks, and a cold-weather alternative for relevant scene props.

**Acceptance** Winter is recognizable at the game camera without obscuring placement, selection, or the boundaries of fields and roads.

## TWK-092 — Implement seasonal production and firewood demand

**Type** Story · **Priority** P2 · **Target** Winter scenario · **Depends on** TWK-090, TWK-091

Configure the woodcutter recipe, household demand, seasonal food changes, and speed and save behavior. Make stocks and available recovery actions part of the chapter objective.

**Acceptance** The town can produce and consume firewood, recover after a shortage, and load a save partway through winter with the same stocks and season progress.

## TWK-093 — Add winter animation, audio, and shortage feedback

**Type** Task · **Priority** P2 · **Target** Winter scenario · **Depends on** TWK-092

Add a readable season forecast, firewood reserves, and shortage indicators. Connect weather transitions, ambient sound, and any effects for active heating.

**Acceptance** Players can tell when demand will change and how much fuel remains. Weather and audio respond correctly to load and pause.

## TWK-094 — Verify and package the winter scenario

**Type** Test · **Priority** P2 · **Target** Winter scenario · **Depends on** TWK-093

Playtest preparation and recovery on every preset, test save/load during a shortage, record weather performance, and test the Windows package and previous scenario.

**Acceptance** The scenario has a reachable ending from fresh and continued towns. The exported build includes credits and release notes.

## TWK-095 — Define a salvage tradeoff for one ruin

**Type** Design · **Priority** P2 · **Target** Salvage prototype · **Depends on** TWK-057

Choose a ruin the player can salvage. Specify the immediate material gain, the increased later cost, how the ruin remains restorable, and what it takes to undo or confirm a commitment.

**Acceptance** Both keeping and salvaging the ruin are viable. The cumulative cost and benefit can be explained before the choice.

## TWK-096 — Make the salvaged state and show the choice

**Type** Task · **Priority** P2 · **Target** Salvage prototype · **Depends on** TWK-005, TWK-095

Use the ruin's existing footprint to create a visibly stripped version. Show the materials recovered and revised restoration cost in inspection, with a matching effect and sound if used.

**Acceptance** The salvaged ruin is identifiable and the player can preview the consequences before committing.

## TWK-097 — Implement and test salvage as a playable choice

**Type** Story · **Priority** P2 · **Target** Salvage prototype · **Depends on** TWK-096

Record the salvage action, pay its yield once, and apply the revised cost to restoration. Test keeping and salvaging the ruin in a short scenario, including saving, loading, and finishing the repair.

**Acceptance** Both choices can reach completion. The action never pays out twice, and the player can finish the ruin at the displayed cost.

## TWK-098 — Design trading, milling, and welcoming town goals

**Type** Design · **Priority** P2 · **Target** Specialization scenario · **Depends on** TWK-067

Give each direction a player goal and reward that uses the existing landmarks. List the costs, layout or labor decisions, requirements for prior saves, and assets that would need adapting or creating.

**Acceptance** Each direction presents a distinct reason to build and has a measurable ending. Record which goals the first specialization chapter will ship.

## TWK-099 — Prepare specialization badges, cues, and story text

**Type** Task · **Priority** P2 · **Target** Specialization scenario · **Depends on** TWK-098

Write the selected paths' objectives and ending messages. Create relevant icons and town feedback, adapting the existing chapel, mill, and market art where appropriate.

**Acceptance** Players can identify the paths in the interface and recognize the outcome in the town.

## TWK-100 — Integrate the selected town goals and outcomes

**Type** Story · **Priority** P2 · **Target** Specialization scenario · **Depends on** TWK-099

Connect each selected goal to real town progress, handle prerequisites the player already met in a continued save, and save the goal and ending state.

**Acceptance** Each featured direction is reachable and completes once. Objectives explain what the town still needs to achieve.

## TWK-101 — Verify and package the specialization scenario

**Type** Test · **Priority** P2 · **Target** Specialization scenario · **Depends on** TWK-100

Complete the shipped directions on fresh and continued saves. Check transitions between old and new objectives, reward text, and the exported Windows package.

**Acceptance** Every advertised direction has a working ending. Previous goals and town state survive the patch and release notes describe the available paths.

## TWK-102 — Prepare settler rigs, clips, and carried props

**Type** Task · **Priority** P2 · **Target** After rig selection · **Depends on** TWK-044

Import the chosen settler model and rig. Source or adapt idle, walking, carrying, and work clips, set up prop attachment points, and record asset sources. Check transitions and visual variety against the game camera.

**Acceptance** A sample settler can play each required clip and carry a prop without foot sliding or major mesh clipping at normal zoom.

## TWK-103 — Test settler animation and performance in town

**Type** Test · **Priority** P2 · **Target** After animation integration · **Depends on** TWK-045

Exercise worker reassignment, blocked routes, pause, speed changes, and loading in a busy representative town. Check that failed or skipped animations leave production intact and record frame-time impact.

**Acceptance** Settlers show the intended job at normal zoom, the chapter can finish even if a route fails, and measured performance meets the budget set for the patch.
