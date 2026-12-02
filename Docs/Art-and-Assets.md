# Art and assets

## Visual direction

Use a grounded timber-and-stone river town with stylized 3D shapes that read clearly from a raised camera. Start with one common palette for wood, stone, rooftops, and vegetation. The land should clearly show the riverbank, buildable ground, farmland, and woodland.

The town should look inhabited as it recovers. Early houses can share a structure and vary their roofs, trim, and props. The landmarks should be recognizable in both ruined and repaired states. Show a dock with missing boards before restoration, a chapel with an open roof, and a watermill with a broken wheel. Use the same footprint and silhouette cues in both states so the player can recognize what changed.

## First playable asset list

| Asset | What it needs to communicate |
|---|---|
| River, ground, and terrain dressing | Where the town sits, where structures fit, and how the dock meets the bank. Include trees, rocks, and field borders. |
| Cottage | Housing. Its roof and scale should stand apart from work buildings. |
| Logging camp and sawmill | Log gathering and processing. Use rough log piles at the camp and stacked boards at the mill. |
| Field and crop rows | An active source of food. A few simple growth states can show progress. |
| Stockpile | The shared supply hub. A few crates, sacks, or log piles make its function clear. |
| Trading dock and small merchant boat | The dock needs ruined and restored forms. A single boat arriving and departing sells the idea of trade. |
| Cellar | A visible ruin or entry in the ground, with a repaired door or other clear finished state. |
| Chapel and watermill ruins | Distinct landmarks for later patches. Make the chapel roofline and the mill wheel readable from the starting camera. |
| UI icons | Logs, planks, grain, stone, workers, housing, trade, and the soldiers' warning. |

Use simple silhouettes for initial placement and footprint checks. Add the asset kit once its scale and style work from the actual game camera. Worker totals and job progress can carry the economy in the first version. Add walking settlers and work animations when they help the town read at typical zoom.

## What to look for in a kit

1. Make a sample scene with a cottage, a workshop, a field, and a river structure at intended scale. Check how quickly each reads at the default zoom.
2. Verify that grid sizes, pivots, and wall and roof dimensions work together. Prefer pieces that can make both damaged and restored landmarks. Check for planks, posts, stairs, stonework, and roof modules that can be reused for later market and defense buildings.
3. Check that the selected download works in the chosen Unity rendering setup and includes formats we can edit or import. Retain the package's license and track the pack, version, and source in the project when importing it.
4. Pick one primary kit or material palette. Use shared props and material variants to give buildings different roles while keeping the settlement visually coherent. Keep visual models under replaceable prefabs so upgrades preserve building footprints and saves.

Use the [asset sourcing tickets](Tickets/Art-and-Assets.md#twk-002--source-and-check-candidate-packs) for the initial shortlist and Unity comparison. If the prototype warrants custom art, prioritize the ruined and repaired dock, chapel, and mill because those landmarks carry the story.

The [first-playable asset list](First-Playable-Asset-List.md) records the chosen village reference, named models, missing variants, and the requirements for future art replacements.
