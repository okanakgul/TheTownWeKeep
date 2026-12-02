# First playable asset list

Deliverable for [TWK-001](Tickets/Art-and-Assets.md#twk-001--turn-the-art-brief-into-an-asset-list).

## Chosen direction

Use the free, CC0 **Quaternius Medieval Village Pack** as the visual foundation of the river town. The first references are its Fantasy House and Fantasy Sawmill. Carry their timber thickness, stone, muted roof colors, and amount of detail across the rest of the town. Reuse props from that pack wherever possible. Two packs by the same artist can still differ in scale, palette, and proportions. A secondary asset is a candidate until it looks at home next to the house and workshop. [Village pack and model inventory](https://poly.pizza/bundle/Medieval-Village-Pack-NsHhjhlrfY) · [Creator download](https://quaternius.com/packs/medievalvillage.html)

Use the dock pair and boat from the Pirate Kit as the first waterfront candidates. Apply the same wood tones and fill the boat with the village pack's cargo props. Use the village pack as the reference for the cellar, chapel, and watermill. The earlier KayKit buildings remain reference options if we need to revisit the approach.

## Visible in 0.1

Footprints and apparent widths are starting targets for the art check, measured in grid cells and approximate horizontal pixels at the default camera on a 1920 × 1080 display. Use one roughly two-meter cell as a starting scale and adjust once the candidate models are side by side. These values guide a mockup and can change before placement rules are finalized.

| Asset | Starting footprint and apparent width | Source and visual states |
|---|---|---|
| Cottage | 2 × 2, 55–80 px | Use the pack's timber cottage as the completed reference. The roof and front door should read at default zoom. [Fantasy House](https://poly.pizza/m/dcPho4SUA3) |
| Logging camp | 2 × 2, 55–80 px | Assemble an open shelter that uses the cottage's materials, with logs and cut stumps. Check the Storage Shed and Logs as possible geometry. [RTS model inventory](https://poly.pizza/bundle/Ultimate-Fantasy-RTS-nSDjmACoSU) |
| Sawmill | 3 × 2, 75–110 px | Source the Fantasy Sawmill. Its open side and sawing area distinguish it from the cottage. The set includes a separate saw if an activity animation is added. [Fantasy Sawmill](https://poly.pizza/m/alxTTFjKDM) · [Sawmill Saw](https://poly.pizza/m/suqpa3jKWg) |
| Crop field | 3 × 3, 80–115 px | Test the Farm Dirt base and Crops rows. Bare and mature states are sufficient for 0.1. Extra growth stages can use the crop pack. [Field pieces](https://poly.pizza/bundle/Ultimate-Fantasy-RTS-nSDjmACoSU) · [Ultimate Crops](https://quaternius.com/packs/ultimatecrops.html) |
| Stockpile | 2 × 2, 55–80 px | Arrange the village pack's crates, bags, and barrels within a marked clearing. Leave room for visual inventory changes. [Village props](https://poly.pizza/bundle/Medieval-Village-Pack-NsHhjhlrfY) |
| Trading dock | 2 × 4 across the bank, 80–140 px | Adapt Dock Broken and Dock together. Use a single shore attachment and selection area for both states. Check whether both models can align to the same footprint and boat stop. [Pirate Kit inventory](https://poly.pizza/bundle/Pirate-kit-0q5ulmIYqQ) |
| Merchant boat | Approx. 1 × 3 water-space envelope, 45–75 px | Adapt Small Ship as a practical river trader. Match the hull to the dock and use village cargo. The boat approaches, stops alongside the repaired dock, and leaves. [Small Ship](https://poly.pizza/m/W2vMzztgIi) |
| Cellar | 2 × 2, 50–75 px | Assemble a low entrance using the village pack's stairs and door and matching stone. Use damaged and repaired variants with the same site and selection area. [Village pieces](https://poly.pizza/bundle/Medieval-Village-Pack-NsHhjhlrfY) |
| Chapel ruin | 3 × 3, 80–115 px | Make a partial stone wall and roofline using the village pack as reference. Keep an identifiable tower or opening for its later return. [Bell tower and village pieces](https://poly.pizza/bundle/Medieval-Village-Pack-NsHhjhlrfY) |
| Watermill ruin | 3 × 3 at the river, 80–115 px | Make the foundation and damaged wheel in the village workshop style. Reserve wheel clearance and a pivot for the repaired state. |
| Ground, shoreline, trees, and rocks | Map dressing, variable width | Use subdued colors and test wooded silhouettes from the same camera. Check the RTS trees and rocks next to the cottage and dock. [Nature props](https://poly.pizza/bundle/Ultimate-Fantasy-RTS-nSDjmACoSU) |
| Resource and status icons | UI, 24–32 px | Provide distinct shapes for logs, planks, grain, stone, workers, housing, trade, and the warning. Share colors and styling across the HUD. |
| Opening audio | Scene ambience and event cues | Source a river and woodland ambience, construction feedback, UI confirmation and rejection, a merchant arrival cue, and the warning. [River recording](https://freesound.org/people/Antonio_Lai/sounds/517419/) · [Interface Sounds](https://kenney.nl/assets/interface-sounds) |

The published listings identify the proposed third-party models and audio as CC0. Pack editions, archive license files, pivots, and material behavior still need to be checked during sourcing and import. The list records the proposed visual use of each asset.

## Assets in the first playable

The project ships an original set of procedural low-poly models under `Assets/TownWeKeep/Runtime/Art`. The available project and download folders contained no matching archives, and the development terminal could not reach the publisher's download site. The Quaternius and KayKit links above therefore remain sourcing references. The project's renderer makes its own buildings, props, landmark states, terrain and boat using a shared timber, plaster, limestone and red-tile palette. The boat, dock boards and stonework share those materials as well.

The ruined and repaired dock and cellar use their existing site footprints. The sawmill blade and watermill wheel have named local pivots. These are the visual attachment points to check if imported art is considered later.

## What the camera comparison needs to show

- Place the cottage, sawmill, field, broken and repaired dock, and boat together. Capture the normal and closest gameplay views under the same lighting.
- Check that the house and workshop are easy to tell apart, the two dock states read as the same structure, and the boat appears sized for the dock. Check the transition from village timber to waterfront timber in that view.
- Check whether the available pieces give us enough material and shape variety for the cellar and landmark ruins. Record which pieces need palette changes, scaling, or custom modeling.
- Prioritize stable forms and event cues for 0.1. Finished chapel and watermill, animated settlers, detailed workshop cycles, defensive structures, and larger market assets can arrive with their patches.

## Upgrading art later

Use a stable building prefab root for gameplay identity, footprint, selection collider, entrance, and attachment points. Put replaceable meshes and visual effects under the root. Save the building's stable ID, location, and state. A visual swap that fits the same footprint and anchors should load into the existing town without moving buildings.

Upgrade related groups together, such as housing and workshops or the entire waterfront. The dock is the test case. A replacement needs the ruined and repaired states, the same shoreline connection and selection area, and a compatible boat stop. A dock with a different footprint or layout also needs placement and save compatibility work, shoreline changes, and a revised arrival animation. Evaluate paid art against these requirements once playtesting warrants the investment.
