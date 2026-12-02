using System;
using System.Collections.Generic;

namespace TownWeKeep
{
    public enum BuildingKind
    {
        Stockpile = 0,
        Cottage = 1,
        LoggingCamp = 2,
        Sawmill = 3,
        Field = 4,
        Dock = 5,
        Cellar = 6,
        Chapel = 7,
        Watermill = 8
    }

    public enum Difficulty
    {
        Forgiving = 0,
        Standard = 1,
        Hard = 2
    }

    [Serializable]
    public sealed class TownBuilding
    {
        public int Id;
        public BuildingKind Kind;
        public int X;
        public int Z;
        public int Workers;
        public bool Finished;
        public bool WorkStarted;
        public float Progress;
    }

    [Serializable]
    public sealed class TownState
    {
        public const int CurrentVersion = 1;

        public int Version;
        public Difficulty Difficulty;
        public float Day;
        public float Logs;
        public float Planks;
        public float Grain;
        public float Stone;
        public int Population;
        public List<TownBuilding> Buildings;
        public int ReservedGrain;
        public int NextBuildingId;
        public double DayRemainder;
        public bool Underfed;
        public float NextArrivalDay;
        public float MerchantArrivalDay = -1;
        public float MerchantDepartureDay = -1;
        public float PreviousMerchantDepartureDay = -1;
        public bool TradedThisVisit;
        public float VisitDay = -1;
        public bool VisitResolved;
        public int GrainDelivered;
        public float GrainLost;
        public int GrainProtected;
        public bool ChapterComplete;
    }
}
