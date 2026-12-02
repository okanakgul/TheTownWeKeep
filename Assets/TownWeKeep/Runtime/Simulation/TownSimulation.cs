using System;
using System.Collections.Generic;

namespace TownWeKeep
{
    public sealed class TownSimulation
    {
        public const int MapWidth = 28;
        public const int MapHeight = 24;
        public const int RiverStartX = 22;
        public const int WoodlandWidth = 3;
        public const int CellarCapacity = 12;

        private const float StepDays = 0.125f;
        private const int StartingSettlers = 8;
        private const int TemporaryBeds = StartingSettlers;
        private const int CottageBeds = 4;
        private const int HouseholdSize = 2;
        private const int ConstructionSlots = 2;
        private const float LoggingRate = 4.5f;
        private const float MillingRate = 3.2f;
        private const float GrainRate = 3.4f;
        private const float MerchantStay = 3f;
        private const float MerchantCycle = 4f;
        private const float ChapterFoodDays = 2f;
        private const float StandardGrainDemand = 0.5f;
        private const float Epsilon = 0.0001f;

        private static readonly BuildingDefinition[] Definitions =
        {
            new BuildingDefinition("Stockpile", 2, 2, "Starting supplies"),
            new BuildingDefinition("Cottage", 2, 2, plankCost: 8, workDays: 2, canBuild: true),
            new BuildingDefinition("Logging camp", 2, 2, logCost: 4, workDays: 1.25f, workerSlots: 2, canBuild: true),
            new BuildingDefinition("Sawmill", 3, 2, logCost: 7, workDays: 1.5f, workerSlots: 2, canBuild: true),
            new BuildingDefinition("Crop field", 3, 3, workDays: 1, workerSlots: 3, canBuild: true),
            new BuildingDefinition("Trading dock", 4, 2, logCost: 6, plankCost: 10, workDays: 2, canRestore: true),
            new BuildingDefinition("Old cellar", 2, 2, stoneCost: 4, workDays: 1.5f, canRestore: true),
            new BuildingDefinition("Chapel ruin", 3, 3, "A future restoration"),
            new BuildingDefinition("Watermill ruin", 3, 3, "A future restoration")
        };

        private static readonly Landmark[] StartingLandmarks =
        {
            new Landmark(BuildingKind.Stockpile, 11, 11),
            new Landmark(BuildingKind.Cellar, 13, 13),
            new Landmark(BuildingKind.Chapel, 15, 17),
            new Landmark(BuildingKind.Watermill, 19, 17),
            new Landmark(BuildingKind.Dock, 21, 10)
        };

        private readonly Rules rules;

        public TownState State { get; }
        public int TotalWorkers => State.Population - State.Population / 4;
        public int AssignedWorkers
        {
            get
            {
                int workers = 0;
                foreach (TownBuilding building in State.Buildings)
                    workers += building.Workers;
                return workers;
            }
        }

        public int PermanentHousingCapacity => CountFinished(BuildingKind.Cottage) * CottageBeds;
        public int HousingCapacity => TemporaryBeds + PermanentHousingCapacity;
        public float GrainPerDay => State.Population * rules.GrainDemandPerPerson;
        public float AvailableGrain => Math.Max(0, State.Grain - State.ReservedGrain);
        public float DaysOfFood => AvailableGrain / GrainPerDay;
        public float MerchantArrivalDay => State.MerchantArrivalDay;
        public float MerchantDepartureDay => State.MerchantDepartureDay;
        public float PreviousMerchantDepartureDay => State.PreviousMerchantDepartureDay;
        public bool MerchantPresent => MerchantArrivalDay >= 0 && State.Day >= MerchantArrivalDay && State.Day < MerchantDepartureDay;
        public bool CanTrade => MerchantPresent && !State.TradedThisVisit && State.Planks + Epsilon >= TradePlanks;
        public int TradePlanks => 4;
        public int TradeGrain => rules.BarterGrain;
        public bool VisitPending => VisitDay >= 0 && !State.VisitResolved;
        public bool VisitResolved => State.VisitResolved;
        public float VisitDay => State.VisitDay;
        public int Demand => rules.VisitDemand;
        public int ProtectedGrain => VisitPending && CountFinished(BuildingKind.Cellar) > 0
            ? (int)Math.Min(CellarCapacity, AvailableGrain)
            : 0;
        public bool ChapterComplete => State.ChapterComplete;
        public string LastVisitSummary
        {
            get
            {
                if (!VisitResolved)
                    return string.Empty;

                return $"Visit over. Given: {State.GrainDelivered} grain. Taken: {State.GrainLost:0.#}. Saved in the cellar: {State.GrainProtected}.";
            }
        }

        public string Objective
        {
            get
            {
                if (ChapterComplete)
                    return "Return Home complete. Keep building and welcome more families.";
                if (VisitPending)
                    return $"Prepare {Demand} grain for the soldiers or protect your supplies in the old cellar.";
                if (VisitResolved)
                {
                    if (PermanentHousingCapacity < StartingSettlers)
                        return "Build two cottages to house the original eight settlers.";
                    return $"Recover a reserve of {ChapterFoodDays:0} days of grain to finish Return Home.";
                }
                if (MerchantArrivalDay >= 0)
                    return $"Trade {TradePlanks} planks for {TradeGrain} grain when the merchant arrives.";
                if (CountStaffed(BuildingKind.Field) == 0)
                    return "Build a crop field and assign growers to feed the town.";
                if (CountStaffed(BuildingKind.LoggingCamp) == 0)
                    return "Build and staff a logging camp for a steady timber supply.";
                if (CountStaffed(BuildingKind.Sawmill) == 0)
                    return "Build and staff a sawmill to turn logs into planks.";
                return "Repair the old trading dock to bring the river merchant back.";
            }
        }

        public TownSimulation(Difficulty difficulty)
        {
            rules = GetRules(difficulty);
            State = new TownState
            {
                Version = TownState.CurrentVersion,
                Difficulty = difficulty,
                Day = 1,
                Logs = rules.StartingLogs,
                Planks = rules.StartingPlanks,
                Grain = rules.StartingGrain,
                Stone = 4,
                Population = StartingSettlers,
                Buildings = new List<TownBuilding>(),
                NextBuildingId = 1,
                NextArrivalDay = 2
            };

            foreach (Landmark landmark in StartingLandmarks)
            {
                bool ready = landmark.Kind == BuildingKind.Stockpile;
                AddBuilding(landmark.Kind, landmark.X, landmark.Z, ready, ready);
            }
        }

        public TownSimulation(TownState state)
        {
            if (state == null)
                throw new ArgumentNullException(nameof(state));

            rules = GetRules(state.Difficulty);
            State = state;
            ValidateState();
        }

        public static BuildingDefinition GetDefinition(BuildingKind kind)
        {
            if (!IsBuildingKind(kind))
                throw new ArgumentOutOfRangeException(nameof(kind));
            return Definitions[(int)kind];
        }

        public static string DescribeDifficulty(Difficulty difficulty)
        {
            Rules selected = GetRules(difficulty);
            int yield = (int)Math.Round(selected.Yield * 100);
            int consumption = (int)Math.Round(selected.GrainDemandPerPerson / StandardGrainDemand * 100);
            return $"{yield}% production, {consumption}% grain use, {selected.StartingGrain} starting grain. "
                + $"{selected.VisitWarningDays} days' warning and a demand of {selected.VisitDemand} grain.";
        }

        public TownBuilding FindBuilding(int id)
        {
            foreach (TownBuilding building in State.Buildings)
            {
                if (building.Id == id)
                    return building;
            }
            return null;
        }

        public TownBuilding FindBuildingAt(int x, int z)
        {
            foreach (TownBuilding building in State.Buildings)
            {
                BuildingDefinition definition = GetDefinition(building.Kind);
                if (x >= building.X && x < building.X + definition.Width
                    && z >= building.Z && z < building.Z + definition.Depth)
                    return building;
            }
            return null;
        }

        public bool CanPlace(BuildingKind kind, int x, int z, out string reason)
        {
            if (!IsBuildingKind(kind) || !GetDefinition(kind).CanBuild)
                return Reject("This structure belongs at a fixed site.", out reason);

            BuildingDefinition definition = GetDefinition(kind);
            if (x < 0 || z < 0 || x > MapWidth - definition.Width || z > MapHeight - definition.Depth)
                return Reject("Keep the full footprint inside the map.", out reason);
            if (x > RiverStartX - definition.Width)
                return Reject("Build this structure on dry land.", out reason);
            if (x < WoodlandWidth)
                return Reject("The woodland along the western edge is reserved.", out reason);

            for (int column = x; column < x + definition.Width; column++)
                for (int row = z; row < z + definition.Depth; row++)
                    if (FindBuildingAt(column, row) != null)
                        return Reject("The footprint overlaps an existing structure.", out reason);

            return CanPay(definition, GetLogCost(kind, definition), out reason);
        }

        public bool TryPlace(BuildingKind kind, int x, int z, out int id, out string reason)
        {
            id = 0;
            if (!CanPlace(kind, x, z, out reason))
                return false;

            BuildingDefinition definition = GetDefinition(kind);
            Pay(definition, GetLogCost(kind, definition));
            TownBuilding building = AddBuilding(kind, x, z, false, true);
            id = building.Id;
            AssignFirstWorker(building);
            return true;
        }

        public bool TryRestore(int id, out string reason)
        {
            TownBuilding building = FindBuilding(id);
            if (building == null || !GetDefinition(building.Kind).CanRestore)
                return Reject("This site has no repair available in this chapter.", out reason);
            if (building.Finished || building.WorkStarted)
                return Reject("The repair is already committed.", out reason);

            BuildingDefinition definition = GetDefinition(building.Kind);
            if (!CanPay(definition, definition.LogCost, out reason))
                return false;

            Pay(definition, definition.LogCost);
            building.WorkStarted = true;
            AssignFirstWorker(building);
            return true;
        }

        public int GetWorkerLimit(TownBuilding building)
        {
            if (building == null || !building.WorkStarted)
                return 0;
            return building.Finished ? GetDefinition(building.Kind).WorkerSlots : ConstructionSlots;
        }

        public bool TrySetWorkers(int id, int count, out string reason)
        {
            TownBuilding building = FindBuilding(id);
            if (building == null)
                return Reject("Select a structure first.", out reason);
            int limit = GetWorkerLimit(building);
            if (count < 0 || count > limit)
                return Reject($"This job has {limit} worker slots.", out reason);
            if (count - building.Workers > TotalWorkers - AssignedWorkers)
                return Reject("Free a worker from another job first.", out reason);

            building.Workers = count;
            reason = string.Empty;
            return true;
        }

        public bool TryTrade(out string reason)
        {
            if (!MerchantPresent)
                return Reject("The merchant is away from the dock.", out reason);
            if (State.TradedThisVisit)
                return Reject("This offer returns with the next merchant visit.", out reason);
            if (State.Planks + Epsilon < TradePlanks)
                return Reject($"The offer needs {TradePlanks} planks.", out reason);

            State.Planks = Math.Max(0, State.Planks - TradePlanks);
            State.Grain += TradeGrain;
            State.TradedThisVisit = true;
            if (VisitDay < 0)
                State.VisitDay = State.Day + rules.VisitWarningDays;
            reason = string.Empty;
            return true;
        }

        public bool TrySetReservedGrain(int amount, out string reason)
        {
            if (!VisitPending)
                return Reject("Grain can be set aside during a warning.", out reason);
            if (amount < 0 || amount > Demand || amount > State.Grain)
                return Reject("Set aside grain you already have, up to the amount demanded.", out reason);
            State.ReservedGrain = amount;
            reason = string.Empty;
            return true;
        }

        public string DescribeBuilding(TownBuilding building)
        {
            BuildingDefinition definition = GetDefinition(building.Kind);
            if (!building.WorkStarted)
            {
                switch (building.Kind)
                {
                    case BuildingKind.Dock:
                        return "Repair the dock to trade planks for grain. Repair cost: " + definition.CostText + ".";
                    case BuildingKind.Cellar:
                        return $"Repair the cellar to protect up to {CellarCapacity} grain during the visit. Repair cost: {definition.CostText}.";
                    default:
                        return "This ruin is a landmark for a later chapter.";
                }
            }

            if (!building.Finished)
            {
                string activity = building.Workers == 0 ? "Assign workers to continue." : "Work underway.";
                return $"{building.Progress:P0} complete. Materials committed. {activity}";
            }

            if (definition.WorkerSlots > 0 && building.Workers == 0)
                return "Idle. Assign workers to start production.";

            string pace = State.Underfed ? " The grain shortage slows work." : string.Empty;
            switch (building.Kind)
            {
                case BuildingKind.Stockpile:
                    return "The town shares its stockpile for construction, trade, and provisions.";
                case BuildingKind.Cottage:
                    return $"Provides {CottageBeds} permanent beds. Families return when beds and food are available.";
                case BuildingKind.LoggingCamp:
                    return $"Produces {LoggingRate * rules.Yield * building.Workers * Efficiency:0.#} logs/day." + pace;
                case BuildingKind.Sawmill:
                    if (State.Logs <= Epsilon)
                        return "Waiting for logs. Staff a logging camp to supply the sawmill.";
                    return $"Uses logs and produces up to {MillingRate * rules.Yield * building.Workers * Efficiency:0.#} planks/day." + pace;
                case BuildingKind.Field:
                    return $"Produces {GrainRate * rules.Yield * building.Workers * Efficiency:0.#} grain/day." + pace;
                case BuildingKind.Dock:
                    return MerchantPresent ? "The merchant is moored at the dock." : $"The merchant is due on day {MerchantArrivalDay:0.#}.";
                case BuildingKind.Cellar:
                    return $"Protects up to {CellarCapacity} exposed grain. Kept grain remains available to households.";
                default:
                    return definition.Name;
            }
        }

        public void Advance(float days)
        {
            if (!IsFiniteNonnegative(days))
                throw new ArgumentOutOfRangeException(nameof(days));

            State.DayRemainder += days;
            while (State.DayRemainder >= StepDays)
            {
                State.DayRemainder -= StepDays;
                Tick();
            }
        }

        private float Efficiency => State.Underfed ? 0.65f : 1f;

        private void Tick()
        {
            State.Day += StepDays;
            Produce();
            FeedTown();
            AdvanceJobs();

            if (MerchantArrivalDay >= 0 && State.Day >= MerchantDepartureDay)
                ScheduleMerchant(MerchantArrivalDay + MerchantCycle);
            if (VisitPending && State.Day >= VisitDay)
                ResolveVisit();

            WelcomeHousehold();
            if (VisitResolved && PermanentHousingCapacity >= StartingSettlers && DaysOfFood >= ChapterFoodDays)
                State.ChapterComplete = true;
        }

        private void Produce()
        {
            float output = StepDays * rules.Yield * Efficiency;
            State.Logs += CountStaffed(BuildingKind.LoggingCamp) * LoggingRate * output;
            State.Grain += CountStaffed(BuildingKind.Field) * GrainRate * output;
            float milled = Math.Min(State.Logs, CountStaffed(BuildingKind.Sawmill) * MillingRate * output);
            State.Logs -= milled;
            State.Planks += milled;
        }

        private void FeedTown()
        {
            float meal = GrainPerDay * StepDays;
            float unreserved = AvailableGrain;
            State.Underfed = unreserved + Epsilon < meal;
            State.Grain -= Math.Min(meal, unreserved);
        }

        private void AdvanceJobs()
        {
            foreach (TownBuilding building in State.Buildings)
            {
                if (building.Finished || !building.WorkStarted || building.Workers == 0)
                    continue;

                BuildingDefinition definition = GetDefinition(building.Kind);
                building.Progress = Math.Min(1, building.Progress + building.Workers * StepDays * Efficiency / definition.WorkDays);
                if (building.Progress + Epsilon < 1)
                    continue;

                building.Progress = 1;
                building.Finished = true;
                building.Workers = 0;
                if (building.Kind == BuildingKind.Dock)
                    ScheduleMerchant(State.Day + 0.75f);
            }
        }

        private void ScheduleMerchant(float arrival)
        {
            State.PreviousMerchantDepartureDay = MerchantDepartureDay;
            State.MerchantArrivalDay = arrival;
            State.MerchantDepartureDay = arrival + MerchantStay;
            State.TradedThisVisit = false;
        }

        private void ResolveVisit()
        {
            int delivered = State.ReservedGrain;
            int protectedGrain = ProtectedGrain;
            float exposed = AvailableGrain - protectedGrain;
            float loss = Math.Min(exposed, (Demand - delivered) * 1.5f);
            State.Grain -= delivered + loss;
            State.ReservedGrain = 0;
            State.GrainDelivered = delivered;
            State.GrainLost = loss;
            State.GrainProtected = protectedGrain;
            State.VisitResolved = true;
        }

        private void WelcomeHousehold()
        {
            int nextPopulation = State.Population + HouseholdSize;
            if (State.Day < State.NextArrivalDay || nextPopulation > HousingCapacity || State.Underfed)
                return;
            if (AvailableGrain < nextPopulation * rules.GrainDemandPerPerson * 2.5f)
                return;
            State.Population = nextPopulation;
            State.NextArrivalDay = State.Day + 2;
        }

        private int CountFinished(BuildingKind kind)
        {
            int buildings = 0;
            foreach (TownBuilding building in State.Buildings)
                if (building.Finished && building.Kind == kind)
                    buildings++;
            return buildings;
        }

        private int CountStaffed(BuildingKind kind)
        {
            int workers = 0;
            foreach (TownBuilding building in State.Buildings)
                if (building.Finished && building.Kind == kind)
                    workers += building.Workers;
            return workers;
        }

        private TownBuilding AddBuilding(BuildingKind kind, int x, int z, bool finished, bool started)
        {
            var building = new TownBuilding
            {
                Id = State.NextBuildingId++,
                Kind = kind,
                X = x,
                Z = z,
                Finished = finished,
                WorkStarted = started,
                Progress = finished ? 1 : 0
            };
            State.Buildings.Add(building);
            return building;
        }

        private void AssignFirstWorker(TownBuilding building)
        {
            if (AssignedWorkers < TotalWorkers)
                building.Workers = 1;
        }

        private int GetLogCost(BuildingKind kind, BuildingDefinition definition)
        {
            if (kind == BuildingKind.LoggingCamp && State.Logs + Epsilon < definition.LogCost)
            {
                foreach (TownBuilding building in State.Buildings)
                    if (building.Kind == BuildingKind.LoggingCamp)
                        return definition.LogCost;
                return 0;
            }
            return definition.LogCost;
        }

        private bool CanPay(BuildingDefinition definition, int logCost, out string reason)
        {
            if (State.Logs + Epsilon < logCost)
                return Reject($"This project needs {logCost} logs.", out reason);
            if (State.Planks + Epsilon < definition.PlankCost)
                return Reject($"This project needs {definition.PlankCost} planks.", out reason);
            if (State.Stone + Epsilon < definition.StoneCost)
                return Reject($"This project needs {definition.StoneCost} stone.", out reason);
            reason = string.Empty;
            return true;
        }

        private void Pay(BuildingDefinition definition, int logCost)
        {
            State.Logs = Math.Max(0, State.Logs - logCost);
            State.Planks = Math.Max(0, State.Planks - definition.PlankCost);
            State.Stone = Math.Max(0, State.Stone - definition.StoneCost);
        }

        private static bool Reject(string issue, out string reason)
        {
            reason = issue;
            return false;
        }

        private static bool IsBuildingKind(BuildingKind kind) => (int)kind >= 0 && (int)kind < Definitions.Length;
        private static bool IsFiniteNonnegative(float value) => value >= 0 && !float.IsInfinity(value);

        private void ValidateState()
        {
            if (State.Version != TownState.CurrentVersion)
                throw new ArgumentException($"Unsupported town save version {State.Version}.");
            if (State.Buildings == null || State.Buildings.Count < StartingLandmarks.Length
                || !IsFiniteNonnegative(State.Day) || State.Day < 1
                || !IsFiniteNonnegative(State.Logs) || !IsFiniteNonnegative(State.Planks)
                || !IsFiniteNonnegative(State.Grain) || !IsFiniteNonnegative(State.Stone)
                || !(State.DayRemainder >= 0 && State.DayRemainder < StepDays)
                || !IsFiniteNonnegative(State.NextArrivalDay))
                throw new ArgumentException("The saved town has invalid time, supplies, or missing buildings.");

            var ids = new HashSet<int>();
            var occupied = new bool[MapWidth, MapHeight];
            foreach (TownBuilding building in State.Buildings)
            {
                if (building == null || !IsBuildingKind(building.Kind)
                    || building.Id <= 0 || building.Id >= State.NextBuildingId || !ids.Add(building.Id))
                    throw new ArgumentException("The saved town has an invalid building ID or type.");
                BuildingDefinition definition = GetDefinition(building.Kind);
                int eastBoundary = building.Kind == BuildingKind.Dock ? MapWidth : RiverStartX;
                if (building.X < WoodlandWidth || building.Z < 0 || building.X > eastBoundary - definition.Width
                    || building.Z > MapHeight - definition.Depth || !(building.Progress >= 0 && building.Progress <= 1)
                    || building.Workers < 0 || building.Workers > GetWorkerLimit(building)
                    || building.Finished != (building.Progress == 1) || (building.Finished && !building.WorkStarted)
                    || (!building.WorkStarted && building.Progress != 0) || (definition.CanBuild && !building.WorkStarted))
                    throw new ArgumentException($"The saved {definition.Name.ToLowerInvariant()} has invalid placement or work.");

                for (int x = building.X; x < building.X + definition.Width; x++)
                    for (int z = building.Z; z < building.Z + definition.Depth; z++)
                    {
                        if (occupied[x, z])
                            throw new ArgumentException("Buildings overlap in the saved town.");
                        occupied[x, z] = true;
                    }
            }

            foreach (Landmark landmark in StartingLandmarks)
            {
                int matches = 0;
                foreach (TownBuilding building in State.Buildings)
                {
                    if (building.Kind != landmark.Kind)
                        continue;
                    if (building.X == landmark.X && building.Z == landmark.Z)
                        matches++;
                    else
                        throw new ArgumentException("A saved landmark moved from its original site.");
                    if (!GetDefinition(building.Kind).CanRestore
                        && building.WorkStarted != (building.Kind == BuildingKind.Stockpile))
                        throw new ArgumentException("A saved landmark has an invalid work state.");
                }
                if (matches != 1)
                    throw new ArgumentException("The saved town is missing a landmark.");
            }

            if (State.Population < StartingSettlers || State.Population > HousingCapacity
                || State.Population % HouseholdSize != 0 || AssignedWorkers > TotalWorkers)
                throw new ArgumentException("The saved town has invalid housing or worker assignments.");

            bool dockFinished = CountFinished(BuildingKind.Dock) > 0;
            bool visitScheduled = VisitDay >= 0;
            if ((dockFinished && (!IsFiniteNonnegative(MerchantArrivalDay)
                    || MerchantDepartureDay != MerchantArrivalDay + MerchantStay || MerchantDepartureDay <= State.Day))
                || (!dockFinished && (MerchantArrivalDay != -1 || MerchantDepartureDay != -1))
                || (PreviousMerchantDepartureDay != -1 && (!dockFinished
                    || PreviousMerchantDepartureDay != MerchantArrivalDay - (MerchantCycle - MerchantStay)
                    || PreviousMerchantDepartureDay > State.Day))
                || (State.TradedThisVisit && (!MerchantPresent || !visitScheduled))
                || (visitScheduled && (!IsFiniteNonnegative(VisitDay) || !dockFinished || VisitResolved != (VisitDay <= State.Day)))
                || (!visitScheduled && (VisitDay != -1 || VisitResolved))
                || State.ReservedGrain < 0 || State.ReservedGrain > Demand || State.ReservedGrain > State.Grain
                || (!VisitPending && State.ReservedGrain != 0) || (ChapterComplete && !VisitResolved)
                || State.GrainDelivered < 0 || State.GrainDelivered > Demand
                || State.GrainProtected < 0 || State.GrainProtected > CellarCapacity
                || !IsFiniteNonnegative(State.GrainLost) || State.GrainLost > Demand * 1.5f)
                throw new ArgumentException("The saved town has invalid trade or chapter progress.");
        }

        private static Rules GetRules(Difficulty difficulty)
        {
            switch (difficulty)
            {
                case Difficulty.Forgiving: return new Rules(20, 10, 48, 1.20f, 0.42f, 8, 6, 14);
                case Difficulty.Standard: return new Rules(16, 8, 36, 1f, StandardGrainDemand, 6, 10, 12);
                case Difficulty.Hard: return new Rules(12, 6, 28, 0.85f, 0.60f, 4, 14, 10);
                default: throw new ArgumentOutOfRangeException(nameof(difficulty));
            }
        }

        private readonly struct Landmark
        {
            public readonly BuildingKind Kind;
            public readonly int X;
            public readonly int Z;

            public Landmark(BuildingKind kind, int x, int z)
            {
                Kind = kind;
                X = x;
                Z = z;
            }
        }

        private readonly struct Rules
        {
            public readonly int StartingLogs;
            public readonly int StartingPlanks;
            public readonly int StartingGrain;
            public readonly float Yield;
            public readonly float GrainDemandPerPerson;
            public readonly int VisitWarningDays;
            public readonly int VisitDemand;
            public readonly int BarterGrain;

            public Rules(int logs, int planks, int grain, float yield, float consumption, int warning, int demand, int barter)
            {
                StartingLogs = logs;
                StartingPlanks = planks;
                StartingGrain = grain;
                Yield = yield;
                GrainDemandPerPerson = consumption;
                VisitWarningDays = warning;
                VisitDemand = demand;
                BarterGrain = barter;
            }
        }
    }
}
