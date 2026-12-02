using System.Text.Json;
using TownWeKeep;

var json = new JsonSerializerOptions { IncludeFields = true };
foreach (Difficulty difficulty in Enum.GetValues<Difficulty>())
{
    RunChapter(difficulty, buildHomesFirst: false);
    RunChapter(difficulty, buildHomesFirst: true);
}

RecoverFromShortage();
RejectDuplicateBuildingIds();

void RunChapter(Difficulty difficulty, bool buildHomesFirst)
{
    var town = new TownSimulation(difficulty);
    Expect(town.State.Population == 8 && town.State.Buildings.Count == 5, "invalid initial town");
    Expect(!town.CanPlace(BuildingKind.Field, 20, 2, out _), "water placement accepted");
    Expect(!town.CanPlace(BuildingKind.Field, 1, 2, out _), "woodland placement accepted");
    Expect(!town.CanPlace(BuildingKind.Field, int.MaxValue, 0, out _), "invalid position accepted");
    Expect(!town.CanPlace(BuildingKind.LoggingCamp, 11, 11, out _), "occupied placement accepted");

    int farm = Place(town, BuildingKind.Field, 3, 3);
    int camp = Place(town, BuildingKind.LoggingCamp, 3, 10);
    int mill = Place(town, BuildingKind.Sawmill, 8, 4);
    town.Advance(0.33f);
    town = RoundTrip(town);
    Expect(town.FindBuilding(farm).Progress > 0 && !town.FindBuilding(farm).Finished, "lost active work");
    WaitFor(town, () => new[] { farm, camp, mill }.All(id => town.FindBuilding(id).Finished));
    Assign(town, farm, 3);
    Assign(town, camp, 1);
    Assign(town, mill, 1);
    Expect(!town.TrySetWorkers(farm, 4, out _), "worker slots exceeded");

    if (buildHomesFirst)
        BuildTwoHomes(town);

    WaitFor(town, () => town.State.Logs >= 6 && town.State.Planks >= 14);
    int dock = Landmark(town, BuildingKind.Dock);
    int cellar = Landmark(town, BuildingKind.Cellar);
    Expect(town.TryRestore(dock, out string reason), reason);
    float paid = town.State.Planks;
    Expect(!town.TryRestore(dock, out _) && town.State.Planks == paid, "repair was accepted twice");

    WaitFor(town, () => town.MerchantPresent);
    Expect(town.TryTrade(out reason), reason);
    float warningDay = town.VisitDay;
    if (buildHomesFirst)
    {
        WaitFor(town, () => town.State.Grain >= town.Demand);
        Expect(town.TrySetReservedGrain(town.Demand, out reason), reason);
    }
    else
    {
        Expect(town.TryRestore(cellar, out reason), reason);
        WaitFor(town, () => town.FindBuilding(cellar).Finished);
    }

    town = RoundTrip(town);
    Expect(town.VisitPending && town.VisitDay == warningDay, "lost visit schedule");
    Expect(!town.TryTrade(out _), "reload repeated the merchant's offer");
    WaitFor(town, () => town.VisitResolved);
    if (buildHomesFirst)
        Expect(town.State.GrainDelivered == town.Demand && town.State.GrainLost == 0, "paid demand still lost stock");
    else
        Expect(town.State.GrainDelivered == 0 && town.State.GrainProtected > 0, "cellar provided no protection");
    Expect(town.State.ReservedGrain == 0, "resolved event retained reserved grain");

    if (!buildHomesFirst)
        BuildTwoHomes(town);
    WaitFor(town, () => town.ChapterComplete);
    string outcome = town.LastVisitSummary;
    float completion = town.State.Day;
    float food = town.DaysOfFood;

    town = RoundTrip(town);
    float activeDeparture = town.MerchantDepartureDay;
    WaitFor(town, () => town.PreviousMerchantDepartureDay == activeDeparture);
    town = RoundTrip(town);
    Expect(town.PreviousMerchantDepartureDay == activeDeparture, "lost the boat's departure state");
    WaitFor(town, () => town.CanTrade);
    Expect(town.TryTrade(out reason), reason);
    Expect(town.VisitDay == warningDay && town.LastVisitSummary == outcome && town.ChapterComplete,
        "recurring trade repeated a completed story event");

    string route = buildHomesFirst ? "housing-first / paid demand" : "dock-first / cellar";
    Console.WriteLine($"{difficulty,-9} {route,-28} day {completion:0.00}, {food:0.0} days of food");
}

void RecoverFromShortage()
{
    var town = new TownSimulation(Difficulty.Hard);
    town.Advance(25f);
    Expect(town.State.Underfed, "expected a starting food shortage");
    int field = Place(town, BuildingKind.Field, 3, 3);
    Assign(town, field, 2);
    WaitFor(town, () => town.FindBuilding(field).Finished);
    Assign(town, field, 3);
    WaitFor(town, () => !town.State.Underfed && town.DaysOfFood >= 2);
    Console.WriteLine("Hard recovered after depleting starting food.");
}

static void RejectDuplicateBuildingIds()
{
    TownState broken = new TownSimulation(Difficulty.Standard).State;
    broken.Buildings[1].Id = broken.Buildings[0].Id;
    try
    {
        _ = new TownSimulation(broken);
        throw new InvalidOperationException("The save accepted duplicate building IDs.");
    }
    catch (ArgumentException)
    {
        Console.WriteLine("Invalid save with duplicate building IDs was rejected.");
    }
}

TownSimulation RoundTrip(TownSimulation town)
{
    string encoded = JsonSerializer.Serialize(town.State, json);
    return new TownSimulation(JsonSerializer.Deserialize<TownState>(encoded, json)!);
}

static void BuildTwoHomes(TownSimulation town)
{
    WaitFor(town, () => town.State.Planks >= 8);
    int cottage = Place(town, BuildingKind.Cottage, 3, 16);
    WaitFor(town, () => town.FindBuilding(cottage).Finished);
    int field = Place(town, BuildingKind.Field, 7, 17);
    WaitFor(town, () => town.FindBuilding(field).Finished && town.TotalWorkers > town.AssignedWorkers);
    Assign(town, field, 1);
    WaitFor(town, () => town.State.Planks >= 8 && town.TotalWorkers > town.AssignedWorkers);
    int second = Place(town, BuildingKind.Cottage, 3, 20);
    WaitFor(town, () => town.FindBuilding(second).Finished);
    Assign(town, field, Math.Min(3, town.FindBuilding(field).Workers + town.TotalWorkers - town.AssignedWorkers));
}

static int Landmark(TownSimulation town, BuildingKind kind) => town.State.Buildings.Single(building => building.Kind == kind).Id;

static int Place(TownSimulation town, BuildingKind kind, int x, int z)
{
    Expect(town.TryPlace(kind, x, z, out int id, out string reason), $"{kind}: {reason}");
    return id;
}

static void Assign(TownSimulation town, int id, int count) =>
    Expect(town.TrySetWorkers(id, count, out string reason), reason);

static void WaitFor(TownSimulation town, Func<bool> test)
{
    for (int step = 0; step < 1600; step++)
    {
        if (test())
            return;
        town.Advance(0.125f);
    }
    Expect(test(), $"stalled day {town.State.Day:0.00}: {town.Objective}");
}

static void Expect(bool condition, string message)
{
    if (!condition)
        throw new InvalidOperationException(message);
}
