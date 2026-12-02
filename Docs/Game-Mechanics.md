# Game mechanics

## Construction and restoration

- Let the player place new buildings and fields on a grid. The preview shows footprint, cost, terrain suitability, and the reason a placement is blocked. After placement, show the materials and labor still needed.
- Build cottages, logging camps, and sawmills as new structures. Restore landmarks at their positions on the map by inspecting a ruin and committing resources. Show the restoration reward before the player starts.
- Use a single shared stockpile in the first release. Commit materials once when a job is approved and advance construction or repair by assigning available labor. Show jobs with missing materials or workers so the player can resolve them.
- Give early repairs one stage and a short material list. Give later landmarks stages with their own costs and visible results. If a repair has multiple stages, show which benefits arrive early and which require completion.

## Households and labor

- Start with eight returning settlers as an initial scenario value. Track population, housing capacity, household food demand, and available workers.
- Assign worker counts to buildings and repairs. Food production, logging, milling, and construction compete for the same workforce. Show workers available and used, and update assignments when a job finishes or a household leaves.
- Welcome a returning household when there is room and a sufficient food reserve. Use the interface to explain both conditions. New households contribute workers and begin consuming provisions when they arrive.
- During a shortage, pause arrivals and reduce work output. Give players time to recover by shifting workers, building food capacity, or trading. More severe outcomes, such as departures, are candidates for later scenarios or harder settings.

## Production and supplies

- Advance the economy on game time with pause and speed controls. Logging camps produce logs, sawmills turn logs into planks, and fields grow grain for provisions. Households use provisions at regular intervals.
- Show available stock, consumption rate, and estimated days of food. A building inspection panel should explain shortages, unstaffed jobs, full storage, and production progress where applicable.
- In the first release, grain can feed households directly. As the food economy expands, a mill turns grain into flour and a bakery turns flour into bread. Carry existing grain and food forward when adding recipes.
- Later, add firewood, fuel demand, storage capacity, and physical deliveries in the patches where they create a new decision. Leave a path to recover from common shortages, such as exhausting the planks required for additional buildings.

## Trade

- Repairing the dock opens the first visit by one traveling merchant. Start with one clear barter offer, such as exchanging planks for grain. Show departure timing and each side of the exchange before it is confirmed.
- For the first scenario, make the starter offer accessible long enough for a new player to learn production. Subsequent visits can repeat the opportunity when needed.
- Add arrival forecasts, rotating offers, imported parts, and optional timed orders as trade develops. Merchant deadlines should offer a reward for meeting them. The player can continue the settlement if an order expires.
- Let requests name the communities that sent them. The player deals with the merchant and develops their own town.

## The soldiers' return

- After the first trade, announce that soldiers are expected and state the time remaining, what they seek, and what is at risk. Six in-game days is a starting point for the warning window.
- Use a single scripted event in the first release. The player can allocate grain to meet the demand, restore the cellar to keep some supplies protected, or expand production and trade to absorb the shortage.
- Resolve the visit through town supplies. Meet a declared demand from the provisions allocated to it. If the demand is unmet, apply the scenario's stated loss to exposed supplies. Keep protected stock subject to the cellar's capacity and accessible after the event. Report what the town gave up or lost.
- In later builds, vary visits by frequency and severity. A restored chapel bell can give earlier warning. Watchtowers and a guard post can reduce the damage or loss represented by a threat event. Tie their effect to staffing and ongoing upkeep so defense competes with the rest of the economy. Show the current protection and the effect of missed upkeep.

## Difficulty

Offer three presets at scenario creation. Keep the chosen preset in the save. Confirm exact values in playtests and show the meaningful differences before the player starts.

| Rule | Forgiving | Standard | Hard |
|---|---|---|---|
| Gathered resources | Higher yields | Baseline yields | Lower yields |
| Household consumption | Slower use of provisions | Baseline demand | Faster use of provisions |
| Starting reserves | Larger buffer | Intended scenario stock | Tighter buffer |
| Soldiers' return | Earlier warning and a smaller demand | Baseline warning and demand | Shorter warning and a larger demand |
| Recurring visits in later patches | Longer quiet periods | Baseline frequency | Shorter quiet periods |
| Defense in later patches | Lower upkeep | Baseline upkeep | Higher upkeep |

Tune each preset against the same scenario. Forgiving should allow more building and recovery. Standard should leave room for several strategies. Hard should make a different opening, a larger reserve, or earlier preparation worthwhile. Display actual modifiers after they have been tuned.
