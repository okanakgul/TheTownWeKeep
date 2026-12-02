using System;
using System.Collections.Generic;
using UnityEngine;
using static TownWeKeep.TownPaint;

namespace TownWeKeep
{
    public static partial class TownArt
    {
        private readonly struct ValleyModel
        {
            public readonly TownMesh.Model Land;
            public readonly TownMesh.Model Water;
            public readonly TownMesh.Model Trees;

            public ValleyModel(TownMesh.Model land, TownMesh.Model water, TownMesh.Model trees)
            {
                Land = land;
                Water = water;
                Trees = trees;
            }
        }

        private static readonly Dictionary<(int, int, int, float), ValleyModel> Valleys =
            new Dictionary<(int, int, int, float), ValleyModel>();

        public static void CreateTerrain(Transform parent, int mapWidth, int mapHeight, int riverStartX, float cellSize)
        {
            var key = (mapWidth, mapHeight, riverStartX, cellSize);
            if (!Valleys.TryGetValue(key, out ValleyModel valley) || valley.Land.Mesh == null)
            {
                valley = BuildValley(mapWidth, mapHeight, riverStartX, cellSize);
                Valleys[key] = valley;
            }
            valley.Land.Instantiate("Valley floor").transform.SetParent(parent, false);
            valley.Water.Instantiate("The river").transform.SetParent(parent, false);
            valley.Trees.Instantiate("Woodland").transform.SetParent(parent, false);
        }

        private static ValleyModel BuildValley(int mapWidth, int mapHeight, int riverStartX, float cellSize)
        {
            var land = new TownMesh();
            var water = new TownMesh();
            var trees = new TownMesh();
            var random = new System.Random(223);
            float riverLeft = riverStartX * cellSize;
            float riverRight = (mapWidth + 3.2f) * cellSize;
            float townLength = mapHeight * cellSize;
            float south = -15 * cellSize;
            float north = (mapHeight + 16) * cellSize;
            const float waterline = -.15f;
            float step = cellSize * 2f;
            for (float z = south; z < north; z += step)
            {
                float nextZ = Mathf.Min(z + step, north);
                for (float x = -24f * cellSize; x < riverLeft - .01f; x += step)
                {
                    float nextX = Mathf.Min(x + step, riverLeft);
                    TownPaint main = ChooseGround(random, x, z, riverLeft, townLength, cellSize);
                    TownPaint tint = random.NextDouble() > .83 ? ChooseGround(random, x, z, riverLeft, townLength, cellSize) : main;
                    float splitX = Mathf.Lerp(x, nextX, Range(random, .32f, .68f));
                    float splitZ = Mathf.Lerp(z, nextZ, Range(random, .36f, .72f));
                    var center = Point(splitX, OffMapHeight(splitX, splitZ, townLength, cellSize), splitZ);
                    var nearLeft = Point(x, OffMapHeight(x, z, townLength, cellSize), z);
                    var farLeft = Point(x, OffMapHeight(x, nextZ, townLength, cellSize), nextZ);
                    var farRight = Point(nextX, OffMapHeight(nextX, nextZ, townLength, cellSize), nextZ);
                    var nearRight = Point(nextX, OffMapHeight(nextX, z, townLength, cellSize), z);
                    land.Triangle(nearLeft, farLeft, center, main);
                    land.Triangle(farLeft, farRight, center, tint);
                    land.Triangle(farRight, nearRight, center, main);
                    land.Triangle(nearRight, nearLeft, center, main);
                }

                float bankA = riverLeft + BankOffset(z, cellSize);
                float bankB = riverLeft + BankOffset(nextZ, cellSize);
                land.Quad(Point(riverLeft, OffMapHeight(riverLeft, z, townLength, cellSize), z),
                    Point(riverLeft, OffMapHeight(riverLeft, nextZ, townLength, cellSize), nextZ),
                    Point(bankB, -.48f, nextZ), Point(bankA, -.48f, z), Soil);
                water.Quad(Point(riverLeft, waterline, z), Point(riverLeft, waterline, nextZ),
                    Point(riverRight, waterline, nextZ), Point(riverRight, waterline, z), Water);
                land.Quad(Point(riverRight - .28f * cellSize, -.37f, z), Point(riverRight - .28f * cellSize, -.37f, nextZ),
                    Point(riverRight + .58f * cellSize, 0, nextZ), Point(riverRight + .58f * cellSize, 0, z), Soil);
                for (float x = riverRight + .58f * cellSize; x < riverRight + cellSize * 25f; x += step)
                {
                    land.Quad(Point(x, 0, z), Point(x, 0, nextZ), Point(x + step, 0, nextZ),
                        Point(x + step, 0, z), random.Next(4) == 0 ? GrassShadow : Grass);
                }
            }
            AddRiverDetails(water, land, riverLeft, riverRight, townLength, cellSize, waterline, random);
            AddWoodland(trees, riverLeft, riverRight, townLength, cellSize, random);
            return new ValleyModel(land.Build("Valley floor mesh"), water.Build("River mesh"), trees.Build("Woodland mesh"));
        }

        private static float OffMapHeight(float x, float z, float length, float size)
        {
            float west = Mathf.Max(0, -x - size * 1.8f);
            float farEnd = Mathf.Max(0, Mathf.Max(-z - size * 1.8f, z - length - size * 1.8f));
            float slope = Mathf.Min(.23f * (west + farEnd), size * 4f);
            return slope * RangeForHeight(x, z);
        }

        private static float RangeForHeight(float x, float z)
        {
            return 0.62f + Mathf.Sin(z * .12f + x * .29f) * .17f + Mathf.Cos(x * .18f - z * .07f) * .15f;
        }

        private static float BankOffset(float z, float size)
        {
            return size * (.29f + .12f * Mathf.Sin(z * .39f) + .11f * Mathf.Sin(z * 1.22f));
        }

        private static TownPaint ChooseGround(System.Random random, float x, float z, float riverLeft,
            float length, float size)
        {
            float pathX = riverLeft * .49f + Mathf.Sin(z * .14f) * size * 1.9f;
            if (z > -size * 1.5f && z < length + size * 2f && Mathf.Abs(pathX - x) < size * 1.65f)
                return random.Next(4) == 1 ? Meadow : DryGrass;

            if (x < size * 1.6f || x > riverLeft - size * 1.1f)
                return random.Next(5) == 0 ? Grass : GrassShadow;

            return random.Next(5) switch
            {
                0 => Meadow,
                1 => DryGrass,
                _ => Grass
            };
        }

        private static void AddRiverDetails(TownMesh water, TownMesh land, float riverLeft, float riverRight,
            float length, float size, float waterline, System.Random random)
        {
            int details = Mathf.Max(65, Mathf.RoundToInt(length * 2.8f / size));
            for (int i = 0; i < details; i++)
            {
                float x = Range(random, riverLeft + size * .62f, riverRight - size * .48f);
                float z = Range(random, -size * 12f, length + size * 12f);
                float span = Range(random, .20f, .97f) * size;
                float bend = Range(random, -.11f, .11f) * size;
                float startWidth = Range(random, .022f, .086f) * size;
                float y = waterline + .006f;
                water.Quad(Point(x, y, z), Point(x + bend, y, z + span), Point(x + bend + startWidth * .4f, y, z + span),
                    Point(x + startWidth, y, z), i % 17 == 0 ? Foam : WaterLight);
            }
            for (float z = -size; z < length + size; z += .63f * size)
            {
                float nextZ = z + Range(random, .18f, .49f) * size;
                float x = riverLeft + BankOffset(z, size) * .82f;
                float nextX = riverLeft + BankOffset(nextZ, size) * .84f;
                float y = waterline + .014f;
                water.Quad(Point(x, y, z), Point(nextX, y, nextZ), Point(nextX + .071f * size, y, nextZ),
                    Point(x + .049f * size, y, z), WaterLight);
                if (Mathf.Abs(z - length * .43f) < size * 2.4f || random.Next(4) == 0)
                    continue;

                float height = Range(random, .13f, .37f) * size;
                land.Stone(Point(x - .19f * size, -.08f, z), Point(.47f * size, height, .29f * size),
                    random.Next(3) == 0 ? StoneLight : StoneShade, 5);
            }
        }

        private static void AddWoodland(TownMesh trees, float riverLeft, float riverRight, float length,
            float cellSize, System.Random random)
        {
            for (float z = -12f * cellSize; z < length + 12 * cellSize; z += 1.13f * cellSize)
            {
                for (int row = 0; row < 6; row++)
                {
                    float x = (1.96f - row * 1.18f + Range(random, -.32f, .32f)) * cellSize;
                    if (random.Next(6) == 0)
                        continue;

                    float rootZ = z + Range(random, -.46f, .46f) * cellSize;
                    float rootY = OffMapHeight(x, rootZ, length, cellSize);
                    Tree(trees, Point(x, rootY, rootZ), Range(random, 1.29f, 2.65f) * cellSize,
                        Range(random, .39f, .64f) * cellSize, random.Next(4) == 0);
                }
                for (int row = 0; row < 3; row++)
                {
                    if (random.Next(5) <= 1)
                        continue;

                    float x = riverRight + (1.3f + row * 1.6f + Range(random, -.29f, .28f)) * cellSize;
                    Tree(trees, Point(x, 0, z + Range(random, -.48f, .53f) * cellSize),
                        Range(random, 1.4f, 2.7f) * cellSize, Range(random, .36f, .64f) * cellSize, random.Next(4) == 0);
                }
            }
            for (int i = 0; i < 80; i++)
            {
                float x = Range(random, -2f * cellSize, 2.37f * cellSize);
                float z = Range(random, -cellSize, length + cellSize);
                float y = OffMapHeight(x, z, length, cellSize);
                trees.Stone(Point(x, y + .09f, z), Point(.37f, .24f, .32f) * cellSize,
                    i % 7 == 0 ? StoneLight : GrassShadow, 5);
            }
            for (int i = 0; i < 42; i++)
            {
                float x = Range(random, cellSize * 4.1f, riverLeft - cellSize * .5f);
                bool farEnd = i % 2 == 0;
                float margin = Range(random, cellSize * 1.9f, cellSize * 10f);
                float z = farEnd ? length + margin : -margin;
                float y = OffMapHeight(x, z, length, cellSize);
                Tree(trees, Point(x, y, z), Range(random, 1.27f, 2.41f) * cellSize,
                    Range(random, .33f, .58f) * cellSize, i % 3 == 0);
            }
        }

        private static void Tree(TownMesh mesh, Vector3 root, float height, float radius, bool broadleaf)
        {
            mesh.RoundBeam(root, root + Point(0, height * .77f, 0), radius * .15f, radius * .07f, 6, Bark, Wood);
            if (broadleaf)
            {
                Vector3 center = root + Point(radius * .06f, height * .65f, -radius * .13f);
                mesh.Stone(center, Point(radius * 1.82f, height * .52f, radius * 1.96f), Pine, 6);
                mesh.Stone(center + Point(radius * .46f, height * .03f, radius * .37f),
                    Point(radius * 1.31f, height * .36f, radius * 1.41f), PineLight, 6);
                mesh.Stone(center + Point(-radius * .39f, height * .11f, -radius * .36f),
                    Point(radius * 1.47f, height * .32f, radius * 1.63f), Pine, 7);
                return;
            }

            for (int layer = 0; layer < 3; layer++)
            {
                float begin = height * (.26f + layer * .20f);
                float end = Mathf.Min(height, begin + height * .43f);
                mesh.RoundBeam(root + Point(0, begin, 0), root + Point(0, end, 0),
                    radius * (1f - layer * .25f), .015f * radius, 6, layer == 0 ? Spruce : Pine, Spruce);
            }
        }
    }
}
