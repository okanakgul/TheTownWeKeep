# QA and PC release tickets

## TWK-030 — Playtest the chapter and tune difficulty

**Type** Test · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-018, TWK-024, TWK-027, TWK-029

Run the opening through recovery on every preset, with at least one housing-first and one dock-first run. Try paying the demand, using the cellar, and recovering after a shortage. Record completion time, confusing messages, and where players can run out of options.

**Acceptance** All three presets are finishable. At least two openings work on Standard. Timing and resource changes are recorded, and any issue that prevents recovery has a reproduction and is resolved before release.

## TWK-031 — Verify saves and state transitions

**Type** Test · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-017, TWK-022, TWK-023, TWK-024

Test save and reload at the start, during paid construction, mid-merchant visit, during the warning, and after the soldiers arrive. Include pause and speed changes, missed merchant windows, a full cellar, and a damaged save.

**Acceptance** Placed buildings, spent resources, timers, boat presentation, and objective progression match before and after reload. A failed load preserves the last usable slot and explains the problem.

## TWK-032 — Inspect art, performance, and display behavior

**Type** Test · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-018, TWK-024, TWK-027, TWK-029

Run a representative Windows build on named test hardware. Record resolution, camera position, town size, and a performance baseline. Check default and close zoom for selection, terrain seams, missing materials, and readability. Check the build at supported resolutions for UI clipping and clear warning feedback.

**Acceptance** Startup and mid-chapter measurements and hardware are recorded. The menus and town are usable at the tested resolutions. Issues that prevent normal play are resolved.

## TWK-033 — Check credits and packaging inputs

**Type** Task · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-005, TWK-020, TWK-026

Review the game assets, audio, fonts, and icons included in the exported build. Assemble any required credits or notices and check that only files used by the build are packaged.

**Acceptance** Each external asset in the build maps to a source and license record. Required notices appear in the intended location.

## TWK-034 — Package and smoke-test the Windows build

**Type** Task · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-030, TWK-031, TWK-032, TWK-033

Make a versioned Windows package with launch instructions, controls, and a summary of the playable chapter. Test the exported package outside the Unity Editor from an extracted folder, including launch, the first trade, saving, restarting, and chapter completion.

**Acceptance** The version shown in the game matches the package. A tester can launch, play, save, reopen, and finish a chapter through normal controls. Store the package and test record together.

## TWK-035 — Establish the patch release checklist

**Type** Task · **Priority** P0 · **Target** 0.1 · **Depends on** TWK-034

Record how to build, test, and package a tagged version. Keep representative 0.1 saves for future compatibility checks, including one during a trade or warning. Include a short release-note template describing what a returning player can do.

**Acceptance** The next patch can be packaged with the checklist and has known saves it can test. The checklist covers the previous scenario and the new patch goal.
