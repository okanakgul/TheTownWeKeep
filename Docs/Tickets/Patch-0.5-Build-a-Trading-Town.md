# Patch 0.5 · Build a trading town

Open the market hall and supply an order that uses local deliveries. Parent epic TWK-043.

## TWK-080 — Define delivery rules and advanced material chains

**Type** Design · **Priority** P2 · **Target** 0.5 · **Depends on** TWK-077

Decide how roads, local storage, and worker availability affect delivery. Define where stone, clay, and iron come from, as well as which production steps share a workshop. Specify the market hall's stages and the target order.

**Acceptance** Every required material can be obtained or produced. The design includes a route to recover from a disconnected building or an empty warehouse.

## TWK-081 — Source and import modular road tiles

**Type** Task · **Priority** P2 · **Target** 0.5 · **Depends on** TWK-005, TWK-080

Source or make straight sections, corners, intersections, and endpoints. Match them to the map grid and lighting. Prepare previews and a readable connection to building entrances.

**Acceptance** Road tiles join visibly at the typical camera angle. Placing, connecting, and removing them produces the intended visual network.

## TWK-082 — Build the warehouse and hauling props

**Type** Task · **Priority** P2 · **Target** 0.5 · **Depends on** TWK-005, TWK-080

Source or assemble the warehouse, a cart, and the loads it carries. Add warehouse footprints, stock display points, road entrances, and cart pivots.

**Acceptance** A player can recognize the warehouse and the cart at default zoom. Both have the attachment points needed for loading and unloading.

## TWK-083 — Produce the industrial building art

**Type** Task · **Priority** P2 · **Target** 0.5 · **Depends on** TWK-005, TWK-080

Source or model the quarry and stone yard, kiln, and smithy based on the chosen recipe layout. Add props and stock cues for raw stone, dressed stone, roof tiles, and fittings.

**Acceptance** Each production step has a selection target and a distinct visual at gameplay zoom. Material props match the storage and market art.

## TWK-084 — Build the staged market hall prefabs

**Type** Task · **Priority** P2 · **Target** 0.5 · **Depends on** TWK-005, TWK-080

Source or make the market hall frame, stonework, roof, and merchant stalls. Build the planned stages on one footprint and prepare anchors for cargo and stall activity.

**Acceptance** Each stage communicates progress and preserves the building footprint. The finished hall is distinguishable from a warehouse and the trading dock.

## TWK-085 — Implement roads, storage, and delivery routing

**Type** Story · **Priority** P2 · **Target** 0.5 · **Depends on** TWK-081, TWK-082

Connect buildings to roads and local storage. Track jobs for moving goods, preserve cargo and destination when saving, and handle disconnected routes and full destinations. Give older shared stock a usable migration path.

**Acceptance** Goods move from production to storage and on to a consuming building. Broken connections identify the problem and can be restored. Save and load preserves stock or cargo in transit without double counting.

## TWK-086 — Integrate industrial recipes and market hall stages

**Type** Story · **Priority** P2 · **Target** 0.5 · **Depends on** TWK-083, TWK-084, TWK-085

Connect local extraction and recipes, earlier import sources, market hall stages, and the large merchant order. Configure the cost, stage progress, and what the hall lets merchants store or request.

**Acceptance** The town can source all materials, finish the hall, and fulfill the target order. Saved stage progress and paid resources persist across sessions.

## TWK-087 — Animate deliveries and add industrial sounds

**Type** Task · **Priority** P2 · **Target** 0.5 · **Depends on** TWK-085, TWK-086

Animate loaded and empty carts, loading and unloading, and simple cues for active workshops. Source or record wheel, cargo, and industry cues that fit the audio mix. Use delivery jobs to drive presentation.

**Acceptance** Routes and delivery states are readable at normal zoom. Animation and audio follow pause, rerouting, and save/load without changing delivered quantities.

## TWK-088 — Expose local stock, routes, and chapter objectives

**Type** Task · **Priority** P2 · **Target** 0.5 · **Depends on** TWK-085, TWK-086

Show where goods are waiting, where they are going, and why delivery is blocked. Add resource icons, road connection feedback, market restoration progress, and an objective sequence for the first large order.

**Acceptance** A tester can find a missing input, reconnect a route, and use the UI to complete the order.

## TWK-089 — Verify and package 0.5

**Type** Test · **Priority** P2 · **Target** 0.5 · **Depends on** TWK-087, TWK-088

Verify migration from 0.4, cargo and restoration save/load, road or storage failures, and game performance with active deliveries. Check art, licenses, and the exported Windows package. Write patch notes.

**Acceptance** New and continued towns can finish the hall and supply the order. The earlier scenario remains playable and the release has a recorded performance check.
