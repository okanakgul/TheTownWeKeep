using System;
using UnityEngine;
using static TownWeKeep.TownPaint;

namespace TownWeKeep
{
    public static partial class TownArt
    {
        private static TownMesh.Model boat;
        private static float boatCellSize;

        private static void Dock(TownMesh mesh, bool repaired, float width, float depth, float unit)
        {
            float left = -width * .49f;
            float end = width * .46f;
            float deckWidth = depth * .67f;
            float deck = .28f * unit;
            float postSpacing = width * .225f;
            int boards = Mathf.Max(12, Mathf.RoundToInt((end - left) / (.30f * unit)));
            float spacing = (end - left) / boards;
            var random = new System.Random(4129);
            for (int i = 0; i < boards; i++)
            {
                bool broken = !repaired && i > boards * .38f && (i > boards * .61f || i % 3 != 1);
                if (broken && i % 3 != 0)
                    continue;

                float x = left + spacing * (i + .5f);
                float length = broken ? deckWidth * Range(random, .24f, .43f) : deckWidth;
                float height = broken ? deck * Range(random, -.15f, .35f) : deck;
                float z = broken ? Range(random, -deckWidth * .28f, deckWidth * .30f) : 0;
                float rotation = broken ? Range(random, -42, 42) : Range(random, -.9f, .9f);
                mesh.Box(Point(x, height, z), Point(spacing * .95f, .11f * unit, length),
                    Quaternion.Euler(0, rotation, broken ? -9f : 0),
                    repaired ? (i % 5 == 0 ? FreshWood : Wood) : (i % 2 == 0 ? Wood : Timber));
            }

            for (int side = -1; side <= 1; side += 2)
            {
                float z = side * deckWidth * .435f;
                float supportEnd = repaired ? end : end - width * .30f;
                mesh.Beam(Point(left, deck - .15f * unit, z), Point(supportEnd, deck - .15f * unit, z),
                    .15f * unit, .17f * unit, Timber);
                for (int i = 0; i < 4; i++)
                {
                    if (!repaired && (side + i) % 4 == 2)
                        continue;

                    float x = left + width * .12f + i * postSpacing;
                    float cap = repaired || i < 2 ? deck + .42f * unit : deck - .07f * unit;
                    float lean = repaired ? 0f : Range(random, -.16f, .16f) * unit;
                    mesh.RoundBeam(Point(x - lean, -.72f * unit, z), Point(x + lean, cap, z),
                        .113f * unit, .124f * unit, 7, Timber, FreshWood);
                    if (repaired || i < 2)
                        mesh.RoundBeam(Point(x + lean, cap - .16f * unit, z),
                            Point(x + lean, cap - .10f * unit, z), .138f * unit, .138f * unit, 7, Burlap, Burlap);
                    if (repaired && side > 0 && i < 3)
                    {
                        Vector3 low = Point(x + postSpacing * .5f, cap - .28f * unit, z);
                        mesh.Beam(Point(x, cap - .13f * unit, z), low, .038f * unit, .042f * unit, Burlap);
                        mesh.Beam(low, Point(x + postSpacing, cap - .13f * unit, z),
                            .038f * unit, .042f * unit, Burlap);
                    }
                }
            }
            Box(mesh, left + .21f * unit, deck * .36f, 0, .56f * unit, deck * .75f, deckWidth * 1.07f, Stone);
            if (repaired)
            {
                BulkCrate(mesh, left + width * .24f, deck + .06f * unit, deckWidth * .20f, .44f * unit);
                GrainSack(mesh, left + width * .35f, deck + .06f * unit, deckWidth * .25f, .75f * unit);
            }
        }

        private static void Cellar(TownMesh mesh, bool repaired, float width, float depth, float unit)
        {
            var front = -depth * .24f;
            var rear = depth * .42f;
            float side = width * .40f;
            Box(mesh, 0, .081f * unit, 0, width * .86f, .16f * unit, depth * .85f, StoneShade);
            mesh.Stone(Point(0, .25f * unit, depth * .17f), Point(width * .86f, 1.32f * unit, depth * .77f), Moss, 8);
            mesh.Stone(Point(0, .42f * unit, depth * .25f), Point(width * .72f, .96f * unit, depth * .63f), Grass, 7);
            Box(mesh, 0, .58f * unit, front + .16f * unit, width * .56f, 1.12f * unit, .37f * unit, StoneShade);
            float doorW = width * .28f;
            if (repaired)
            {
                Door(mesh, 0, front - .045f * unit, .12f * unit, doorW, 1.02f * unit, unit);
                Box(mesh, 0, 1.18f * unit, front - .02f * unit, width * .64f, .12f * unit, .43f * unit, StoneLight);
            }
            else
            {
                Box(mesh, 0, .60f * unit, front - .042f * unit, doorW, 1.01f * unit, .105f * unit, Soot);
                mesh.Beam(Point(-doorW * .25f, .16f * unit, front - .125f * unit),
                    Point(doorW * .36f, .97f * unit, front - .11f * unit), .13f * unit, .075f * unit, Timber);
                mesh.Beam(Point(-doorW * .30f, .83f * unit, front - .16f * unit),
                    Point(doorW * .48f, .51f * unit, front - .24f * unit), .12f * unit, .065f * unit, Wood);
                mesh.Stone(Point(-doorW * .76f, .19f * unit, front - .39f * unit),
                    Point(.51f, .39f, .53f) * unit, Stone, 5);
            }
            for (int sign = -1; sign <= 1; sign += 2)
            {
                for (int stone = 0; stone < 4; stone++)
                    Box(mesh, sign * (doorW * .5f + .12f * unit), (.22f + stone * .255f) * unit, front,
                        .25f * unit, .23f * unit, .44f * unit, stone % 2 == 0 ? StoneLight : Stone);
                mesh.Stone(Point(side * sign, .12f * unit, (front + rear) * .5f), Point(.64f, .57f, 1.27f) * unit, Stone, 5);
            }
            Box(mesh, 0, .08f * unit, front - .26f * unit, doorW + .26f * unit, .15f * unit, .54f * unit, StoneLight);
        }

        private static void Chapel(TownMesh mesh, bool finished, float width, float depth, float unit)
        {
            float naveWidth = width * .60f;
            float naveDepth = depth * .75f;
            float front = -naveDepth * .5f;
            float back = naveDepth * .5f;
            Foundation(mesh, 0, 0, naveWidth + .13f * unit, naveDepth + .11f * unit, unit);
            float wall = 2.19f * unit;
            float towerW = .90f * unit;
            float towerX = -width * .24f;
            float towerZ = depth * .33f;
            float wallWidth = .26f * unit;
            int blocks = Mathf.Max(5, Mathf.RoundToInt(naveDepth / (.51f * unit)));
            float blockSize = naveDepth / blocks;
            var random = new System.Random(1735);
            for (int sign = -1; sign <= 1; sign += 2)
            {
                for (int block = 0; block < blocks; block++)
                {
                    float z = front + (block + .5f) * blockSize;
                    float height = finished ? wall : Range(random, .52f, 1.68f) * unit;
                    if (!finished && z > 0 && sign < 0)
                        height *= .52f;

                    Box(mesh, sign * naveWidth * .5f, height * .5f + .26f * unit, z, wallWidth,
                        height, blockSize * .983f, block % 4 == 0 ? StoneShade : Stone);
                    Box(mesh, sign * (naveWidth * .5f + .04f * unit), height + .25f * unit, z,
                        .33f * unit, .13f * unit, blockSize * .89f, StoneLight);
                }
            }
            Box(mesh, 0, .49f * unit, back, naveWidth, .50f * unit, wallWidth, Stone);
            float facade = finished ? wall : 1.80f * unit;
            for (int sign = -1; sign <= 1; sign += 2)
                Box(mesh, sign * naveWidth * .34f, facade * .5f + .23f * unit, front,
                    naveWidth * .34f, facade, wallWidth, Stone);

            float archR = naveWidth * .153f;
            float archY = .98f * unit;
            float archDepth = front - .075f * unit;
            for (int sign = -1; sign <= 1; sign += 2)
                Box(mesh, sign * archR, .61f * unit, archDepth, .24f * unit, .94f * unit, .40f * unit, StoneLight);

            for (int i = 0; i < 7; i++)
            {
                float a = Mathf.PI * i / 7f;
                float b = Mathf.PI * (i + 1) / 7f;
                mesh.Beam(Point(Mathf.Cos(a) * archR, archY + Mathf.Sin(a) * archR, archDepth),
                    Point(Mathf.Cos(b) * archR, archY + Mathf.Sin(b) * archR, archDepth),
                    .28f * unit, .32f * unit, i % 2 == 0 ? StoneLight : Stone);
            }
            float heightTower = (finished ? 3.38f : 2.64f) * unit;
            Box(mesh, towerX, heightTower * .5f, towerZ, towerW, heightTower, towerW, StoneShade);
            Box(mesh, towerX, heightTower - .12f * unit, towerZ, towerW * 1.16f, .24f * unit, towerW * 1.15f, StoneLight);
            Box(mesh, towerX, heightTower - .46f * unit, towerZ - towerW * .505f,
                towerW * .37f, .41f * unit, .065f * unit, Soot);
            if (finished)
            {
                GableRoof(mesh, Point(0, wall + .25f * unit, 0), naveWidth + .34f * unit, naveDepth + .34f * unit,
                    1.01f * unit, unit, Tile, TileLight);
                GableRoof(mesh, Point(towerX, heightTower, towerZ), towerW * 1.30f, towerW * 1.29f,
                    .72f * unit, unit, Tile, TileLight);
                Door(mesh, 0, front - .10f * unit, .24f * unit, archR * 1.63f, 1.06f * unit, unit);
            }
            else
            {
                mesh.Beam(Point(-naveWidth * .43f, 1.14f * unit, depth * .20f),
                    Point(-.10f * unit, .32f * unit, depth * .09f), .19f * unit, .15f * unit, Timber);
                mesh.Beam(Point(naveWidth * .40f, 1.16f * unit, -depth * .19f),
                    Point(.26f * unit, .38f * unit, -depth * .02f), .18f * unit, .16f * unit, Soot);
                for (int i = 0; i < 14; i++)
                {
                    float x = Range(random, -.36f, .36f) * width;
                    float z = Range(random, -.52f, .39f) * depth;
                    mesh.Stone(Point(x, .12f * unit, z), Point(.52f, .43f, .50f) * (Range(random, .5f, 1f) * unit),
                        i % 4 == 0 ? StoneLight : Stone);
                }
            }
        }

        private static void Watermill(TownMesh mesh, bool repaired, float width, float depth, float unit,
            out TownMesh.Model wheel, out Vector3 pivot)
        {
            float x = -width * .15f;
            float bodyW = width * .55f;
            float bodyD = depth * .60f;
            float sideX = x + bodyW * .5f;
            Foundation(mesh, x, 0, bodyW, bodyD, unit);
            float shellHeight = 1.81f * unit;
            if (repaired)
            {
                Box(mesh, x, shellHeight * .5f + .27f * unit, 0, bodyW, shellHeight, bodyD, Stone);
                Door(mesh, x, -bodyD * .509f, .26f * unit, .76f * unit, 1.12f * unit, unit);
                Window(mesh, x - bodyW * .29f, 1.25f * unit, -bodyD * .502f, unit);
                GableRoof(mesh, Point(x, shellHeight + .26f * unit, 0), bodyW + .33f * unit, bodyD + .36f * unit,
                    1.05f * unit, unit, Tile, TileLight);
            }
            else
            {
                Box(mesh, x, .48f * unit, -bodyD * .48f, bodyW, .45f * unit, .25f * unit, Stone);
                Box(mesh, x, .75f * unit, bodyD * .48f, bodyW, 1.01f * unit, .28f * unit, Stone);
                Box(mesh, x - bodyW * .48f, .67f * unit, 0, .29f * unit, .83f * unit, bodyD, StoneShade);
                Box(mesh, sideX, .55f * unit, 0, .29f * unit, .59f * unit, bodyD, Stone);
                mesh.Beam(Point(-width * .38f, 1.38f * unit, bodyD * .42f),
                    Point(x, .37f * unit, bodyD * .06f), .22f * unit, .14f * unit, Timber);
                mesh.Beam(Point(-width * .38f, .50f * unit, -.37f * unit),
                    Point(x + .24f * unit, .31f * unit, -bodyD * .43f), .18f * unit, .15f * unit, Soot);
                for (int i = 0; i < 5; i++)
                    mesh.Stone(Point(x + bodyW * (i / 5f - .5f), .18f * unit, -bodyD * .65f),
                        Point(.50f, .43f, .52f) * unit, i % 2 == 0 ? Stone : StoneLight, 5);
            }
            pivot = Point(sideX + .43f * unit, 1.15f * unit, 0);
            Box(mesh, pivot.x + .46f * unit, .56f * unit, 0, .22f * unit, 1.12f * unit, .29f * unit, Timber);
            var moving = new TownMesh();
            float radius = 1.07f * unit;
            float half = .23f * unit;
            int spokes = 12;
            moving.RoundBeam(Point(-half * 2.1f, 0, 0), Point(half * 2.3f, 0, 0), .119f * unit,
                .119f * unit, 8, Timber, Iron);
            for (int i = 0; i < spokes; i++)
            {
                if (!repaired && i >= 2 && i <= 5)
                    continue;

                float theta = Mathf.PI * 2f * i / spokes;
                float nextTheta = Mathf.PI * 2f * (i + 1) / spokes;
                Vector3 edge = Point(0, Mathf.Cos(theta) * radius, Mathf.Sin(theta) * radius);
                Vector3 next = Point(0, Mathf.Cos(nextTheta) * radius, Mathf.Sin(nextTheta) * radius);
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    Vector3 rim = edge + Point(half * sign, 0, 0);
                    moving.Beam(rim, next + Point(half * sign, 0, 0), .13f * unit, .13f * unit, Wood);
                    if (i % 2 == 0 || !repaired)
                        moving.Beam(Point(sign * half, 0, 0), rim, .11f * unit, .11f * unit, Timber);
                }
                moving.Box(edge * .95f, Point(half * 2.3f, .085f * unit, .26f * unit),
                    Quaternion.Euler(-theta * Mathf.Rad2Deg, 0, 0), i % 3 == 0 ? FreshWood : Wood);
            }
            wheel = moving.Build("Watermill wheel");
        }

        public static GameObject CreateBoat(float cellSize)
        {
            if (boat == null || boat.Mesh == null || Mathf.Abs(boatCellSize - cellSize) > .001f)
            {
                boat = BuildBoat(cellSize * .5f);
                boatCellSize = cellSize;
            }
            return boat.Instantiate("Merchant boat art");
        }

        private static TownMesh.Model BuildBoat(float unit)
        {
            var mesh = new TownMesh();
            Vector3[] outline =
            {
                Point(-.76f, .34f, -1.75f), Point(-.94f, .42f, -.86f), Point(-.88f, .44f, .59f),
                Point(-.58f, .55f, 1.63f), Point(0, .77f, 2.26f), Point(.58f, .55f, 1.63f),
                Point(.88f, .44f, .59f), Point(.94f, .42f, -.86f), Point(.76f, .34f, -1.75f)
            };
            for (int i = 0; i < outline.Length; i++)
            {
                Vector3 top = outline[i] * unit;
                Vector3 next = outline[(i + 1) % outline.Length] * unit;
                Vector3 bottom = Point(top.x * .66f, -.21f * unit, top.z * .89f);
                Vector3 bottomNext = Point(next.x * .66f, -.21f * unit, next.z * .89f);
                Vector3 chine = Vector3.Lerp(top, bottom, .62f);
                Vector3 chineNext = Vector3.Lerp(next, bottomNext, .62f);
                mesh.Quad(next, top, chine, chineNext, Wood);
                mesh.Quad(chineNext, chine, bottom, bottomNext, Timber);
                mesh.Triangle(Point(0, .25f * unit, 0), top, next, FreshWood);
                mesh.Beam(top, next, .11f * unit, .12f * unit, Timber);
            }
            for (int plank = 0; plank < 10; plank++)
            {
                float z = (-1.47f + plank * .295f) * unit;
                float width = (plank > 8 ? 1.19f : 1.52f) * unit;
                Box(mesh, 0, .304f * unit, z, width, .058f * unit, .267f * unit,
                    plank % 3 == 0 ? Wood : FreshWood);
            }
            float mast = .24f * unit;
            mesh.RoundBeam(Point(0, .31f * unit, mast), Point(0, 2.27f * unit, mast),
                .075f * unit, .049f * unit, 7, Timber, FreshWood);
            mesh.Beam(Point(-1.06f * unit, 1.91f * unit, mast), Point(1.03f * unit, 2.13f * unit, mast),
                .071f * unit, .07f * unit, Timber);
            Vector3[] sailLeft =
            {
                Point(-.89f, 1.91f, .25f), Point(-.69f, 1.42f, .44f), Point(-.63f, .93f, .31f)
            };
            Vector3[] sailRight =
            {
                Point(.90f, 2.105f, .25f), Point(.72f, 1.49f, .45f), Point(.53f, 1.01f, .28f)
            };
            for (int row = 0; row < sailLeft.Length - 1; row++)
            {
                for (int segment = 0; segment < 4; segment++)
                {
                    float a = segment / 4f;
                    float b = (segment + 1) / 4f;
                    Vector3 first = SailPoint(sailLeft[row], sailRight[row], a) * unit;
                    Vector3 second = SailPoint(sailLeft[row], sailRight[row], b) * unit;
                    Vector3 third = SailPoint(sailLeft[row + 1], sailRight[row + 1], b) * unit;
                    Vector3 fourth = SailPoint(sailLeft[row + 1], sailRight[row + 1], a) * unit;
                    TownPaint fabric = segment % 3 == 1 ? Plaster : Linen;
                    mesh.Quad(first, second, third, fourth, fabric);
                    mesh.Quad(fourth, third, second, first, fabric);
                }
            }
            mesh.Beam(Point(-.65f, .96f, .31f) * unit, Point(-.67f, .45f, .74f) * unit,
                .043f * unit, .039f * unit, Burlap);
            mesh.Beam(Point(.53f, 1.01f, .28f) * unit, Point(.67f, .43f, -.54f) * unit,
                .043f * unit, .039f * unit, Burlap);
            BulkCrate(mesh, -.31f * unit, .34f * unit, -.70f * unit, .53f * unit);
            BulkCrate(mesh, .29f * unit, .34f * unit, -.43f * unit, .48f * unit);
            GrainSack(mesh, .33f * unit, .34f * unit, .98f * unit, .90f * unit);
            GrainSack(mesh, -.23f * unit, .34f * unit, 1.14f * unit, .85f * unit);
            mesh.Beam(Point(0, .0f, -1.86f) * unit, Point(0, .53f, -1.69f) * unit,
                .14f * unit, .12f * unit, Timber);
            return mesh.Build("River merchant boat");
        }

        private static Vector3 SailPoint(Vector3 left, Vector3 right, float fraction)
        {
            return Vector3.Lerp(left, right, fraction) + Point(0, 0, Mathf.Sin(fraction * Mathf.PI) * .16f);
        }
    }
}
