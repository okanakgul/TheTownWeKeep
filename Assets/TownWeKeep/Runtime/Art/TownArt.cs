using System;
using System.Collections.Generic;
using UnityEngine;
using static TownWeKeep.TownPaint;

namespace TownWeKeep
{
    public static partial class TownArt
    {
        private readonly struct BuildingModel
        {
            public readonly TownMesh.Model Body;
            public readonly TownMesh.Model MovingPiece;
            public readonly Vector3 Pivot;

            public BuildingModel(TownMesh.Model body, TownMesh.Model movingPiece, Vector3 pivot)
            {
                Body = body;
                MovingPiece = movingPiece;
                Pivot = pivot;
            }
        }

        private static readonly Dictionary<(string, bool, int, int, float), BuildingModel> Buildings =
            new Dictionary<(string, bool, int, int, float), BuildingModel>();

        public static GameObject CreateBuilding(string kind, bool finished, int width, int depth, float cellSize)
        {
            var key = (kind, finished, width, depth, cellSize);
            if (!Buildings.TryGetValue(key, out BuildingModel model) || model.Body.Mesh == null)
            {
                model = BuildBuilding(kind, finished, width * cellSize, depth * cellSize, cellSize * .5f);
                Buildings[key] = model;
            }

            GameObject root = model.Body.Instantiate(kind);
            if (model.MovingPiece != null)
            {
                var attachment = model.MovingPiece.Instantiate(kind == "Sawmill" ? "SawBlade" : "MillWheel");
                attachment.transform.SetParent(root.transform, false);
                attachment.transform.localPosition = model.Pivot;
            }
            return root;
        }

        private static BuildingModel BuildBuilding(string kind, bool finished, float width, float depth, float unit)
        {
            var body = new TownMesh();
            TownMesh.Model movingPiece = null;
            Vector3 pivot = Vector3.zero;
            switch (kind)
            {
                case "Stockpile":
                    Stockpile(body, width, depth, unit);
                    break;
                case "Cottage":
                    Cottage(body, width, depth, unit);
                    break;
                case "LoggingCamp":
                    LoggingCamp(body, width, depth, unit);
                    break;
                case "Sawmill":
                    Sawmill(body, width, depth, unit, out movingPiece, out pivot);
                    break;
                case "Field":
                    Field(body, width, depth, unit);
                    break;
                case "Dock":
                    Dock(body, finished, width, depth, unit);
                    break;
                case "Cellar":
                    Cellar(body, finished, width, depth, unit);
                    break;
                case "Chapel":
                    Chapel(body, finished, width, depth, unit);
                    break;
                case "Watermill":
                    Watermill(body, finished, width, depth, unit, out movingPiece, out pivot);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown town building.");
            }
            return new BuildingModel(body.Build($"{kind} art"), movingPiece, pivot);
        }

        private static Vector3 Point(float x, float y, float z)
        {
            return new Vector3(x, y, z);
        }

        private static void Box(TownMesh mesh, float x, float y, float z, float w, float h, float d, TownPaint paint)
        {
            mesh.Box(Point(x, y, z), Point(w, h, d), paint);
        }

        private static float Range(System.Random random, float min, float max)
        {
            return Mathf.Lerp(min, max, (float)random.NextDouble());
        }

        private static void Foundation(TownMesh mesh, float x, float z, float width, float depth, float unit)
        {
            Box(mesh, x, .13f * unit, z, width, .26f * unit, depth, StoneShade);
            int stones = Mathf.Max(3, Mathf.RoundToInt(width / (.44f * unit)));
            float span = width / stones;
            for (int i = 0; i < stones; i++)
            {
                float brickX = x - width * .5f + span * (i + .5f);
                Box(mesh, brickX, .095f * unit, z - depth * .5f, span * .9f, .17f * unit, .075f * unit,
                    i % 3 == 0 ? StoneLight : Stone);
                Box(mesh, brickX, .095f * unit, z + depth * .5f, span * .9f, .17f * unit, .075f * unit,
                    i % 2 == 0 ? Stone : StoneLight);
            }
        }

        private static void GableRoof(TownMesh mesh, Vector3 center, float width, float depth, float rise,
            float unit, TownPaint covering, TownPaint accent)
        {
            float halfWidth = width * .5f;
            float halfDepth = depth * .5f;
            Vector3 nearLeft = center + Point(-halfWidth, 0, -halfDepth);
            Vector3 farLeft = center + Point(-halfWidth, 0, halfDepth);
            Vector3 nearRight = center + Point(halfWidth, 0, -halfDepth);
            Vector3 farRight = center + Point(halfWidth, 0, halfDepth);
            Vector3 nearTop = center + Point(0, rise, -halfDepth);
            Vector3 farTop = center + Point(0, rise, halfDepth);
            mesh.Quad(nearLeft, farLeft, farTop, nearTop, covering);
            mesh.Quad(nearTop, farTop, farRight, nearRight, covering);
            mesh.Triangle(nearLeft, nearTop, nearRight, Plaster);
            mesh.Triangle(farRight, farTop, farLeft, Plaster);
            mesh.Beam(nearLeft, nearTop, .10f * unit, .13f * unit, Timber);
            mesh.Beam(nearRight, nearTop, .10f * unit, .13f * unit, Timber);
            mesh.Beam(farLeft, farTop, .10f * unit, .13f * unit, Timber);
            mesh.Beam(farRight, farTop, .10f * unit, .13f * unit, Timber);
            mesh.Beam(nearTop + Point(0, .04f * unit, -.04f * unit),
                farTop + Point(0, .04f * unit, .04f * unit), .12f * unit, .11f * unit, accent);
            int ridgeCount = Mathf.Max(4, Mathf.RoundToInt(width / (.47f * unit)));
            for (int i = 1; i < ridgeCount; i++)
            {
                float row = i / (float)ridgeCount;
                mesh.Beam(Vector3.Lerp(nearLeft, nearTop, row), Vector3.Lerp(farLeft, farTop, row),
                    .034f * unit, .044f * unit, accent);
                mesh.Beam(Vector3.Lerp(nearRight, nearTop, row), Vector3.Lerp(farRight, farTop, row),
                    .034f * unit, .044f * unit, accent);
            }
        }

        private static void Door(TownMesh mesh, float x, float z, float baseY, float width, float height, float unit)
        {
            Box(mesh, x, baseY + height * .5f, z, width, height, .09f * unit, Wood);
            for (int i = 1; i < 5; i++)
                Box(mesh, x - width * .5f + width * i / 5f, baseY + height * .5f, z - .048f * unit,
                    .018f * unit, height, .015f * unit, Timber);
            for (int i = -1; i <= 1; i += 2)
                Box(mesh, x + width * i * .5f, baseY + height * .5f, z - .03f * unit,
                    .105f * unit, height + .075f * unit, .09f * unit, Timber);
            Box(mesh, x, baseY + height, z - .035f * unit, width + .13f * unit, .10f * unit, .10f * unit, Timber);
            Box(mesh, x + width * .27f, baseY + height * .43f, z - .064f * unit, .08f * unit, .08f * unit,
                .06f * unit, Iron);
        }

        private static void Window(TownMesh mesh, float x, float y, float z, float unit)
        {
            Box(mesh, x, y, z, .43f * unit, .45f * unit, .074f * unit, Soot);
            Box(mesh, x, y, z, .045f * unit, .46f * unit, .089f * unit, FreshWood);
            Box(mesh, x, y, z, .44f * unit, .047f * unit, .089f * unit, FreshWood);
            Box(mesh, x, y - .24f * unit, z, .51f * unit, .069f * unit, .133f * unit, Timber);
            Box(mesh, x, y + .24f * unit, z, .48f * unit, .064f * unit, .099f * unit, Timber);
        }

        private static void Cottage(TownMesh mesh, float width, float depth, float unit)
        {
            width *= .72f;
            depth *= .66f;
            float wall = 1.74f * unit;
            float baseY = .23f * unit;
            float eave = baseY + wall;
            Foundation(mesh, 0, 0, width + .03f * unit, depth + .03f * unit, unit);
            Box(mesh, 0, baseY + wall * .5f, 0, width, wall, depth, Plaster);
            for (int side = -1; side <= 1; side += 2)
            {
                float z = depth * side * .5f;
                Box(mesh, 0, baseY + wall * .67f, z, width, .13f * unit, .10f * unit, Timber);
                Window(mesh, -width * .28f, baseY + wall * .56f, z, unit);
                Window(mesh, width * .28f, baseY + wall * .56f, z, unit);
                Box(mesh, width * side * .5f, baseY + wall * .68f, 0, .10f * unit, .13f * unit, depth, Timber);
                for (int edge = -1; edge <= 1; edge += 2)
                {
                    float x = edge * width * .46f;
                    Box(mesh, x, baseY + wall * .5f, z, .13f * unit, wall, .13f * unit, Timber);
                    var start = Point(x, baseY + .07f * unit, z);
                    var end = Point(x - edge * width * .16f, baseY + wall * .64f, z);
                    mesh.Beam(start, end, .105f * unit, .085f * unit, Timber);
                }
            }
            Door(mesh, 0, -depth * .507f, baseY, .66f * unit, 1.08f * unit, unit);
            Box(mesh, 0, .09f * unit, -depth * .52f - .16f * unit, .81f * unit, .18f * unit,
                .45f * unit, StoneLight);
            GableRoof(mesh, Point(0, eave, 0), width + .32f * unit, depth + .37f * unit,
                1.04f * unit, unit, Tile, TileLight);
            Box(mesh, width * .27f, eave + .61f * unit, depth * .23f, .38f * unit, 1.17f * unit,
                .39f * unit, StoneShade);
            Box(mesh, width * .27f, eave + 1.17f * unit, depth * .23f, .48f * unit, .14f * unit,
                .48f * unit, StoneLight);
        }

        private static void OpenShelter(TownMesh mesh, float centerX, float centerZ, float width, float depth,
            float height, float unit)
        {
            float left = centerX - width * .5f;
            float right = centerX + width * .5f;
            float front = centerZ - depth * .5f;
            float back = centerZ + depth * .5f;
            float backY = height * .74f;
            for (int side = -1; side <= 1; side += 2)
            {
                float x = centerX + width * .43f * side;
                Box(mesh, x, height * .49f, front + .15f * unit, .17f * unit, height, .17f * unit, Timber);
                Box(mesh, x, backY * .48f, back - .14f * unit, .16f * unit, backY, .16f * unit, Timber);
                mesh.Beam(Point(x, backY * .73f, back - .14f * unit),
                    Point(x, backY + .08f * unit, back - .66f * unit), .12f * unit, .10f * unit, Wood);
            }
            mesh.Quad(Point(left, height, front), Point(left, backY, back), Point(right, backY, back),
                Point(right, height, front), Tile);
            for (int slat = 0; slat <= 6; slat++)
            {
                float x = Mathf.Lerp(left, right, slat / 6f);
                mesh.Beam(Point(x, height + .018f * unit, front), Point(x, backY + .018f * unit, back),
                    .054f * unit, .052f * unit, slat is 0 or 6 ? Timber : TileLight);
            }
            mesh.Beam(Point(left, height, front), Point(right, height, front), .11f * unit, .10f * unit, Timber);
            mesh.Beam(Point(left, backY, back), Point(right, backY, back), .10f * unit, .10f * unit, Timber);
        }

        private static void Logs(TownMesh mesh, float x, float z, float length, float unit)
        {
            float radius = .14f * unit;
            for (int row = 0; row < 2; row++)
            {
                for (int log = 0; log < 3 - row; log++)
                {
                    float logX = x + (log - (2 - row) * .5f) * .27f * unit;
                    float y = radius + row * .235f * unit;
                    float end = z + length * .5f - log * .036f * unit;
                    mesh.RoundBeam(Point(logX, y, z - length * .5f), Point(logX, y, end), radius,
                        radius * .95f, 7, Bark, FreshWood);
                }
            }
        }

        private static void LoggingCamp(TownMesh mesh, float width, float depth, float unit)
        {
            Box(mesh, 0, .025f * unit, 0, width * .86f, .055f * unit, depth * .80f, Soil);
            OpenShelter(mesh, -.48f * unit, .43f * unit, width * .59f, depth * .45f, 1.70f * unit, unit);
            Logs(mesh, -.55f * unit, .45f * unit, 1.0f * unit, unit);
            Logs(mesh, width * .29f, -.26f * unit, 1.42f * unit, unit);
            mesh.RoundBeam(Point(-width * .24f, 0, -depth * .25f),
                Point(-width * .24f, .34f * unit, -depth * .25f), .20f * unit, .18f * unit, 7, Bark, FreshWood);
            BulkCrate(mesh, .12f * unit, 0, -depth * .29f, .43f * unit);
        }

        private static void Sawmill(TownMesh mesh, float width, float depth, float unit,
            out TownMesh.Model blade, out Vector3 pivot)
        {
            float west = -width * .145f;
            float mainWidth = width * .54f;
            float mainDepth = depth * .64f;
            float wall = 1.72f * unit;
            Foundation(mesh, west, 0, mainWidth, mainDepth, unit);
            Box(mesh, west, .22f * unit + wall * .5f, 0, mainWidth, wall, mainDepth, Plaster);
            float front = -mainDepth * .5f;
            Door(mesh, west, front, .19f * unit, .78f * unit, 1.15f * unit, unit);
            Box(mesh, west, .18f * unit + wall * .69f, front, mainWidth, .13f * unit, .09f * unit, Timber);
            Window(mesh, west - mainWidth * .31f, 1.17f * unit, front, unit);
            Window(mesh, west + mainWidth * .31f, 1.17f * unit, front, unit);
            for (int i = -1; i <= 1; i += 2)
                Box(mesh, west + i * mainWidth * .48f, .22f * unit + wall * .5f, front,
                    .14f * unit, wall, .12f * unit, Timber);
            GableRoof(mesh, Point(west, wall + .20f * unit, 0), mainWidth + .29f * unit,
                mainDepth + .33f * unit, .85f * unit, unit, Tile, TileLight);
            float workX = width * .27f;
            OpenShelter(mesh, workX, .23f * unit, width * .31f, depth * .63f, 1.76f * unit, unit);
            Box(mesh, workX, .62f * unit, -.20f * unit, .98f * unit, .15f * unit, .65f * unit, Wood);
            for (int leg = -1; leg <= 1; leg += 2)
                Box(mesh, workX + leg * .35f * unit, .31f * unit, -.20f * unit, .14f * unit, .62f * unit,
                    .58f * unit, Timber);
            pivot = Point(workX, .81f * unit, -.18f * unit);
            var saw = new TownMesh();
            saw.RoundBeam(Point(0, 0, -.047f * unit), Point(0, 0, .047f * unit),
                .24f * unit, .24f * unit, 12, StoneLight, Iron);
            for (int tooth = 0; tooth < 12; tooth++)
            {
                float angle = tooth * Mathf.PI / 6f;
                var radial = Point(Mathf.Cos(angle), Mathf.Sin(angle), 0);
                saw.Box(radial * (unit * .243f), Point(.098f, .065f, .055f) * unit,
                    Quaternion.Euler(0, 0, angle * Mathf.Rad2Deg + 24f), StoneLight);
            }
            blade = saw.Build("Sawmill blade");
            for (int plank = 0; plank < 5; plank++)
                Box(mesh, workX - .18f * unit + plank * .085f * unit, .15f * unit + plank * .055f * unit,
                    depth * .36f, 1.24f * unit, .064f * unit, .18f * unit, plank % 2 == 0 ? Wood : FreshWood);
            Logs(mesh, west, depth * .37f, .76f * unit, unit * .8f);
        }

        private static void BulkCrate(TownMesh mesh, float x, float y, float z, float size)
        {
            Box(mesh, x, y + size * .5f, z, size, size, size, Wood);
            for (int i = -1; i <= 1; i += 2)
            {
                Box(mesh, x, y + size * (.5f + i * .41f), z, size * 1.05f, size * .105f, size * 1.05f, Timber);
                Box(mesh, x + size * .43f * i, y + size * .5f, z - size * .5f,
                    size * .1f, size, size * .05f, FreshWood);
            }
            mesh.Beam(Point(x - size * .37f, y + size * .13f, z - size * .516f),
                Point(x + size * .37f, y + size * .86f, z - size * .516f),
                size * .11f, size * .046f, FreshWood);
        }

        private static void GrainSack(TownMesh mesh, float x, float y, float z, float unit)
        {
            mesh.RoundBeam(Point(x, y + .015f * unit, z), Point(x, y + .24f * unit, z),
                .18f * unit, .25f * unit, 7, Burlap, Burlap);
            mesh.RoundBeam(Point(x, y + .24f * unit, z), Point(x, y + .43f * unit, z),
                .25f * unit, .13f * unit, 7, Burlap, Linen);
            mesh.RoundBeam(Point(x, y + .43f * unit, z), Point(x, y + .48f * unit, z),
                .10f * unit, .12f * unit, 7, Timber, Burlap);
        }

        private static void Stockpile(TownMesh mesh, float width, float depth, float unit)
        {
            float left = -width * .42f;
            float front = -depth * .38f;
            Box(mesh, 0, .045f * unit, 0, width * .84f, .09f * unit, depth * .76f, Timber);
            int boards = Mathf.Max(8, Mathf.RoundToInt(width * 3 / unit));
            for (int i = 0; i < boards; i++)
            {
                float spacing = width * .84f / boards;
                Box(mesh, left + spacing * (i + .5f), .105f * unit, 0, spacing * .92f, .065f * unit,
                    depth * .76f, i % 4 == 0 ? Timber : Wood);
            }
            BulkCrate(mesh, -width * .25f, .14f * unit, depth * .17f, .82f * unit);
            BulkCrate(mesh, -.29f * unit, .14f * unit, depth * .22f, .59f * unit);
            BulkCrate(mesh, -width * .25f, .96f * unit, depth * .17f, .55f * unit);
            Logs(mesh, width * .18f, depth * .10f, depth * .35f, .80f * unit);
            for (int i = 0; i < 4; i++)
                GrainSack(mesh, left + (.5f + i * .41f) * unit, .14f * unit, front + .49f * unit, .82f * unit);
        }

        private static void Field(TownMesh mesh, float width, float depth, float unit)
        {
            Box(mesh, 0, .041f * unit, 0, width * .89f, .082f * unit, depth * .89f, Soil);
            int rows = Mathf.Max(4, Mathf.RoundToInt(width * 1.42f / unit));
            int plants = Mathf.Max(5, Mathf.RoundToInt(depth * 1.95f / unit));
            var random = new System.Random(2871);
            for (int row = 0; row < rows; row++)
            {
                float x = width * .80f * ((row + .5f) / rows - .5f);
                Box(mesh, x, .091f * unit, 0, width * .62f / rows, .08f * unit, depth * .80f, Wood);
                for (int seed = 0; seed < plants; seed++)
                {
                    float z = depth * .77f * ((seed + .5f) / plants - .5f);
                    float top = Range(random, .22f, .45f) * unit;
                    float lean = Range(random, -.078f, .078f) * unit;
                    Vector3 stem = Point(x + lean, .13f * unit, z);
                    Vector3 head = stem + Point(-lean * .45f, top, .036f * unit);
                    mesh.Beam(stem, head, .027f * unit, .025f * unit, Rye);
                    mesh.Stone(head, Point(.090f, .16f, .078f) * unit, Grain, 4);
                }
            }
            for (int end = -1; end <= 1; end += 2)
            {
                for (int side = -1; side <= 1; side += 2)
                    Box(mesh, width * side * .435f, .30f * unit, depth * end * .438f,
                        .13f * unit, .59f * unit, .13f * unit, Timber);
                Box(mesh, 0, .35f * unit, depth * end * .438f, width * .89f, .082f * unit,
                    .096f * unit, Wood);
            }
        }
    }
}
