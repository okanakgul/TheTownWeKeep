using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace TownWeKeep
{
    internal enum TownPaint
    {
        Timber, Wood, FreshWood, Bark, Soot, Plaster, Stone, StoneShade, StoneLight,
        Tile, TileLight, Moss, Iron, Burlap, Rye, Grain, Soil, Grass, Meadow,
        DryGrass, GrassShadow, Spruce, Pine, PineLight, Water, WaterLight, Foam, Linen
    }

    internal sealed class TownMesh
    {
        internal sealed class Model
        {
            public readonly Mesh Mesh;
            public readonly Material[] Materials;

            public Model(Mesh mesh, Material[] materials)
            {
                Mesh = mesh;
                Materials = materials;
            }

            public GameObject Instantiate(string name)
            {
                var instance = new GameObject(name);
                instance.AddComponent<MeshFilter>().sharedMesh = Mesh;
                instance.AddComponent<MeshRenderer>().sharedMaterials = Materials;
                return instance;
            }
        }

        private static readonly Color32[] Palette =
        {
            new Color32(70, 50, 37, 255), new Color32(131, 88, 52, 255),
            new Color32(178, 126, 78, 255), new Color32(91, 66, 45, 255),
            new Color32(38, 35, 29, 255), new Color32(207, 183, 142, 255),
            new Color32(125, 127, 108, 255), new Color32(90, 99, 86, 255),
            new Color32(165, 162, 138, 255), new Color32(135, 69, 46, 255),
            new Color32(159, 83, 54, 255), new Color32(104, 120, 71, 255),
            new Color32(81, 87, 82, 255), new Color32(162, 139, 94, 255),
            new Color32(122, 128, 62, 255), new Color32(202, 166, 82, 255),
            new Color32(112, 82, 53, 255), new Color32(104, 126, 74, 255),
            new Color32(117, 135, 79, 255), new Color32(132, 144, 88, 255),
            new Color32(88, 111, 66, 255), new Color32(53, 87, 64, 255),
            new Color32(71, 105, 71, 255), new Color32(91, 120, 75, 255),
            new Color32(55, 107, 111, 255), new Color32(66, 122, 124, 255),
            new Color32(116, 161, 150, 255), new Color32(226, 209, 166, 255)
        };

        private static readonly Material[] Materials = new Material[Palette.Length];
        private readonly List<Vector3> vertices = new List<Vector3>();
        private readonly List<int>[] indices = new List<int>[Palette.Length];

        private static Material GetMaterial(int index)
        {
            if (Materials[index] != null)
                return Materials[index];

            var template = Resources.Load<Material>("TownWeKeep/TownPalette");
            var material = template != null
                ? new Material(template)
                : new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.name = ((TownPaint)index).ToString();
            material.hideFlags = HideFlags.DontSave;
            material.color = Palette[index];
            material.SetFloat("_Smoothness", index == (int)TownPaint.Water ? .33f : .07f);
            Materials[index] = material;
            return material;
        }

        public Model Build(string name)
        {
            var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
            if (vertices.Count > ushort.MaxValue)
                mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(vertices);
            int subMeshes = 0;
            foreach (var faceIndices in indices)
            {
                if (faceIndices != null)
                    subMeshes++;
            }
            mesh.subMeshCount = subMeshes;
            var materials = new Material[subMeshes];
            int currentSubMesh = 0;
            for (int i = 0; i < indices.Length; i++)
            {
                if (indices[i] == null)
                    continue;
                mesh.SetTriangles(indices[i], currentSubMesh, false);
                materials[currentSubMesh] = GetMaterial(i);
                currentSubMesh++;
            }
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return new Model(mesh, materials);
        }

        private List<int> Faces(TownPaint paint)
        {
            int index = (int)paint;
            if (indices[index] == null)
                indices[index] = new List<int>();
            return indices[index];
        }

        public void Triangle(Vector3 a, Vector3 b, Vector3 c, TownPaint paint)
        {
            int start = vertices.Count;
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            var face = Faces(paint);
            face.Add(start);
            face.Add(start + 1);
            face.Add(start + 2);
        }

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, TownPaint paint)
        {
            int start = vertices.Count;
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            vertices.Add(d);
            var face = Faces(paint);
            face.Add(start);
            face.Add(start + 1);
            face.Add(start + 2);
            face.Add(start);
            face.Add(start + 2);
            face.Add(start + 3);
        }

        public void Box(Vector3 center, Vector3 size, TownPaint paint)
        {
            Box(center, size, Quaternion.identity, paint);
        }

        public void Box(Vector3 center, Vector3 size, Quaternion rotation, TownPaint paint)
        {
            var a = center + rotation * new Vector3(-size.x, -size.y, -size.z) * .5f;
            var b = center + rotation * new Vector3(size.x, -size.y, -size.z) * .5f;
            var c = center + rotation * new Vector3(size.x, -size.y, size.z) * .5f;
            var d = center + rotation * new Vector3(-size.x, -size.y, size.z) * .5f;
            var lift = rotation * new Vector3(0, size.y, 0);
            Quad(a, d, d + lift, a + lift, paint);
            Quad(c, b, b + lift, c + lift, paint);
            Quad(b, a, a + lift, b + lift, paint);
            Quad(d, c, c + lift, d + lift, paint);
            Quad(a + lift, d + lift, c + lift, b + lift, paint);
            Quad(d, a, b, c, paint);
        }

        public void Beam(Vector3 start, Vector3 end, float breadth, float thickness, TownPaint paint)
        {
            var offset = end - start;
            if (offset.sqrMagnitude < 0.00001f)
                return;
            var rotation = Quaternion.FromToRotation(Vector3.up, offset);
            Box((start + end) / 2f, new Vector3(breadth, offset.magnitude, thickness), rotation, paint);
        }

        public void RoundBeam(Vector3 start, Vector3 end, float startRadius, float endRadius, int faces,
            TownPaint sides, TownPaint caps)
        {
            var offset = end - start;
            if (offset.sqrMagnitude < 0.00001f)
                return;
            var rotation = Quaternion.FromToRotation(Vector3.up, offset);
            for (int i = 0; i < faces; i++)
            {
                float a = i * Mathf.PI * 2f / faces;
                float b = (i + 1) * Mathf.PI * 2f / faces;
                var first = rotation * new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
                var next = rotation * new Vector3(Mathf.Cos(b), 0, Mathf.Sin(b));
                Quad(start + first * startRadius, end + first * endRadius,
                    end + next * endRadius, start + next * startRadius, sides);
                Triangle(start, start + first * startRadius, start + next * startRadius, caps);
                Triangle(end, end + next * endRadius, end + first * endRadius, caps);
            }
        }

        public void Stone(Vector3 center, Vector3 size, TownPaint paint, int sides = 6)
        {
            for (int i = 0; i < sides; i++)
            {
                float a = i * Mathf.PI * 2f / sides;
                float b = (i + 1) * Mathf.PI * 2f / sides;
                var first = new Vector3(Mathf.Cos(a) * size.x * .5f, 0, Mathf.Sin(a) * size.z * .5f);
                var second = new Vector3(Mathf.Cos(b) * size.x * .5f, 0, Mathf.Sin(b) * size.z * .5f);
                var top = center + new Vector3(size.x * .11f, size.y * .5f, size.z * .08f);
                var bottom = center - new Vector3(0, size.y * .5f, 0);
                Triangle(center + first, top, center + second, paint);
                Triangle(center + second, bottom, center + first, paint);
            }
        }
    }
}
