# Patch 0.2 · Bring people home

Restore the chapel and support the next group of returning families. Parent epic TWK-040.

## TWK-050 — Define the chapel chapter and household requests

**Type** Design · **Priority** P2 · **Target** 0.2 · **Depends on** TWK-035

Specify the chapel's cost and benefit, which families can return, their housing and food needs, and how the chapter starts in a fresh town and in a continued save. Decide whether meaningful food capacity belongs in this patch.

**Acceptance** The chapter has an achievable finish condition and recovery path. The food capacity decision and reasons are recorded.

## TWK-051 — Source chapel pieces and assemble the restored prefab

**Type** Task · **Priority** P2 · **Target** 0.2 · **Depends on** TWK-005, TWK-050

Check the chosen kit for roof, wall, timber, and chapel props. Record sources or model gaps. Build the completed exterior on the existing ruin's footprint with an attachment for the later bell.

**Acceptance** Ruined and completed states read clearly from the same camera. Switching states preserves the site ID, footprint, and selection.

## TWK-052 — Prepare the granary and optional food capacity

**Type** Task · **Priority** P2 · **Target** 0.2 · **Depends on** TWK-005, TWK-050

If capacity enters this chapter, source or assemble a granary with readable food storage, connect its capacity, show free space and overflow handling, and migrate old stock safely. If capacity moves to a later patch, record that decision with this ticket.

**Acceptance** If shipped, a nearly full granary reports its problem and adding capacity lets production resume. Previous saves retain their food.

## TWK-053 — Implement returning families and their requests

**Type** Story · **Priority** P2 · **Target** 0.2 · **Depends on** TWK-017, TWK-050

Implement the arrival and household request states, their relationship to housing and provisions, and save data for completed or waiting families.

**Acceptance** A family arrives once its requirements are met. The player can recover from a temporary shortage, and reloading preserves whether the family has arrived.

## TWK-054 — Connect chapel restoration and chapter progression

**Type** Story · **Priority** P2 · **Target** 0.2 · **Depends on** TWK-051, TWK-053

Use the shared restoration job to swap the chapel's appearance and enable the next group of households. Integrate the chapter entry and its central objective.

**Acceptance** Repair completion changes the chapel and opens the correct arrival opportunity once. Both a new and a continued town can finish.

## TWK-055 — Write family stories and build the arrival UI

**Type** Task · **Priority** P2 · **Target** 0.2 · **Depends on** TWK-050, TWK-053

Write the families' requests and arrival messages. Add chapel and household icons as needed and display the resources, housing, and time required to welcome them.

**Acceptance** A tester can tell why a household is waiting, what to do next, and what the chapel contributes.

## TWK-056 — Add visual and sound cues for restoration and arrivals

**Type** Task · **Priority** P2 · **Target** 0.2 · **Depends on** TWK-054

Source or reuse a restoration sound, add a short chapel completion effect, and give new households a visible arrival cue that fits the existing character and UI art.

**Acceptance** Both events are recognizable with sound muted and play at the correct time with sound enabled. Reloading a finished event does not repeat it.

## TWK-057 — Verify and package 0.2

**Type** Test · **Priority** P2 · **Target** 0.2 · **Depends on** TWK-052, TWK-055, TWK-056

Play the chapter in a fresh town and from 0.1 saves, including a save during the soldiers' warning. Check optional storage, asset credits, controls, and the exported Windows package. Write patch notes.

**Acceptance** Fresh and continued towns can reopen the chapel and support the returning families. The 0.1 scenario still works and test evidence accompanies the build.
