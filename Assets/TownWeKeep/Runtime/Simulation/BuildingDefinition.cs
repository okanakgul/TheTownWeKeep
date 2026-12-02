using System.Collections.Generic;

namespace TownWeKeep
{
    public sealed class BuildingDefinition
    {
        public string Name { get; }
        public int Width { get; }
        public int Depth { get; }
        public string CostText { get; }
        public int WorkerSlots { get; }
        internal int LogCost { get; }
        internal int PlankCost { get; }
        internal int StoneCost { get; }
        internal float WorkDays { get; }
        internal bool CanBuild { get; }
        internal bool CanRestore { get; }

        internal BuildingDefinition(
            string name, int width, int depth, string costText = null,
            int logCost = 0, int plankCost = 0, int stoneCost = 0,
            float workDays = 1, int workerSlots = 0, bool canBuild = false, bool canRestore = false)
        {
            Name = name;
            Width = width;
            Depth = depth;
            CostText = costText ?? DescribeCost(logCost, plankCost, stoneCost);
            LogCost = logCost;
            PlankCost = plankCost;
            StoneCost = stoneCost;
            WorkDays = workDays;
            WorkerSlots = workerSlots;
            CanBuild = canBuild;
            CanRestore = canRestore;
        }

        private static string DescribeCost(int logs, int planks, int stone)
        {
            var parts = new List<string>(3);
            if (logs > 0) parts.Add($"{logs} logs");
            if (planks > 0) parts.Add($"{planks} planks");
            if (stone > 0) parts.Add($"{stone} stone");
            return parts.Count == 0 ? "Labor only" : string.Join(", ", parts);
        }
    }
}
