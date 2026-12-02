using System.Collections.Generic;
using UnityEngine;

namespace TownWeKeep
{
    internal sealed class TownWorld
    {
        private const int SelectionLayer = 2;
        private const float Waterline = -0.15f;
        private const float SailingDays = 0.45f;

        private sealed class BuildingView
        {
            public GameObject Root;
            public BoxCollider Selection;
            public GameObject Model;
            public bool Finished;
            public Transform MovingPart;
        }

        private readonly Transform root;
        private readonly float cellSize;
        private readonly Dictionary<int, BuildingView> views = new Dictionary<int, BuildingView>();
        private readonly Dictionary<Collider, int> pickIds = new Dictionary<Collider, int>();
        private readonly Material foundation;
        private readonly Material outline;
        private readonly MaterialPropertyBlock outlineProperties = new MaterialPropertyBlock();
        private readonly LineRenderer selection;
        private readonly LineRenderer preview;
        private GameObject boat;

        public TownWorld(Transform parent, float cellSize)
        {
            this.cellSize = cellSize;
            root = new GameObject("River town").transform;
            root.SetParent(parent, false);
            TownArt.CreateTerrain(root, TownSimulation.MapWidth, TownSimulation.MapHeight,
                TownSimulation.RiverStartX, cellSize);
            foundation = MakeMaterial("Construction timber", new Color(0.39f, 0.28f, 0.17f), "Universal Render Pipeline/Lit");
            outline = MakeMaterial("Grid outline", Color.white, "Universal Render Pipeline/Unlit");
            selection = MakeOutline("Selected site");
            preview = MakeOutline("Placement preview");
        }

        public void Reset()
        {
            foreach (BuildingView view in views.Values)
            {
                view.Root.SetActive(false);
                Object.Destroy(view.Root);
            }

            views.Clear();
            pickIds.Clear();
            selection.enabled = false;
            preview.enabled = false;
            if (boat != null)
                boat.SetActive(false);
        }

        public void Dispose()
        {
            Object.Destroy(foundation);
            Object.Destroy(outline);
        }

        public bool TryPick(Ray ray, out int id)
        {
            id = 0;
            return Physics.Raycast(ray, out RaycastHit hit, 220f, 1 << SelectionLayer, QueryTriggerInteraction.Ignore)
                && pickIds.TryGetValue(hit.collider, out id);
        }

        public void Sync(TownSimulation town, int selectedId, float elapsedDays)
        {
            TownBuilding dock = null;
            TownBuilding selected = null;
            foreach (TownBuilding building in town.State.Buildings)
            {
                if (!views.TryGetValue(building.Id, out BuildingView view))
                    view = AddBuilding(building);

                if (view.Model == null || view.Finished != building.Finished)
                    SetModel(view, building);

                if (building.Kind == BuildingKind.Sawmill && building.Workers > 0
                    && town.State.Logs >= 1f && view.MovingPart != null)
                    view.MovingPart.Rotate(0f, 0f, elapsedDays * 3100f, Space.Self);

                if (building.Kind == BuildingKind.Dock)
                    dock = building;
                if (building.Id == selectedId)
                    selected = building;
            }

            if (selected == null)
                selection.enabled = false;
            else
                DrawOutline(selection, selected.X, selected.Z, selected.Kind, new Color(0.96f, 0.80f, 0.38f));

            UpdateBoat(town, dock);
        }

        public void Preview(BuildingKind? kind, int x, int z, bool allowed)
        {
            if (!kind.HasValue)
            {
                preview.enabled = false;
                return;
            }

            Color color = allowed ? new Color(0.63f, 0.92f, 0.58f) : new Color(0.98f, 0.40f, 0.28f);
            DrawOutline(preview, x, z, kind.Value, color);
        }

        private BuildingView AddBuilding(TownBuilding building)
        {
            BuildingDefinition definition = TownSimulation.GetDefinition(building.Kind);
            var holder = new GameObject(definition.Name);
            holder.layer = SelectionLayer;
            holder.transform.SetParent(root, false);
            holder.transform.localPosition = new Vector3((building.X + definition.Width * 0.5f) * cellSize, 0f,
                (building.Z + definition.Depth * 0.5f) * cellSize);
            BoxCollider collider = holder.AddComponent<BoxCollider>();
            float height = building.Kind == BuildingKind.Field || building.Kind == BuildingKind.Dock ? 0.55f : 2.8f;
            collider.size = new Vector3(definition.Width * cellSize - 0.15f, height, definition.Depth * cellSize - 0.15f);
            collider.center = Vector3.up * (height * 0.5f);
            var view = new BuildingView { Root = holder, Selection = collider };
            views.Add(building.Id, view);
            pickIds.Add(view.Selection, building.Id);
            return view;
        }

        private void SetModel(BuildingView view, TownBuilding building)
        {
            if (view.Model != null)
            {
                view.Model.SetActive(false);
                Object.Destroy(view.Model);
            }

            BuildingDefinition definition = TownSimulation.GetDefinition(building.Kind);
            bool landmark = building.Kind == BuildingKind.Dock || building.Kind == BuildingKind.Cellar
                || building.Kind == BuildingKind.Chapel || building.Kind == BuildingKind.Watermill;
            view.Model = building.Finished || landmark
                ? TownArt.CreateBuilding(building.Kind.ToString(), building.Finished, definition.Width, definition.Depth, cellSize)
                : MakeFoundation(definition);
            view.Model.transform.SetParent(view.Root.transform, false);
            view.Finished = building.Finished;
            view.MovingPart = view.Model.transform.Find("SawBlade");
        }

        private GameObject MakeFoundation(BuildingDefinition definition)
        {
            var site = new GameObject("Construction site");
            float x = definition.Width * cellSize * 0.46f;
            float z = definition.Depth * cellSize * 0.46f;
            Timber(site.transform, new Vector3(0f, 0.13f, -z), new Vector3(x * 2f, 0.22f, 0.16f));
            Timber(site.transform, new Vector3(0f, 0.13f, z), new Vector3(x * 2f, 0.22f, 0.16f));
            Timber(site.transform, new Vector3(-x, 0.13f, 0f), new Vector3(0.16f, 0.22f, z * 2f));
            Timber(site.transform, new Vector3(x, 0.13f, 0f), new Vector3(0.16f, 0.22f, z * 2f));
            Timber(site.transform, new Vector3(-x * 0.48f, 0.23f, -z * 0.42f), new Vector3(1.05f, 0.42f, 0.62f));
            return site;
        }

        private void Timber(Transform site, Vector3 position, Vector3 scale)
        {
            GameObject plank = GameObject.CreatePrimitive(PrimitiveType.Cube);
            plank.name = "Foundation timber";
            plank.transform.SetParent(site, false);
            plank.transform.localPosition = position;
            plank.transform.localScale = scale;
            plank.GetComponent<Collider>().enabled = false;
            Object.Destroy(plank.GetComponent<Collider>());
            plank.GetComponent<Renderer>().sharedMaterial = foundation;
        }

        private void UpdateBoat(TownSimulation town, TownBuilding dock)
        {
            float day = (float)(town.State.Day + town.State.DayRemainder);
            float arrival = town.MerchantArrivalDay;
            float departure = town.PreviousMerchantDepartureDay;
            bool departing = departure > 0f && day >= departure && day < departure + SailingDays;
            bool visible = dock != null && dock.Finished && arrival > 0f
                && (departing || day >= arrival - SailingDays);
            if (!visible)
            {
                if (boat != null)
                    boat.SetActive(false);
                return;
            }

            if (boat == null)
            {
                boat = TownArt.CreateBoat(cellSize);
                boat.transform.SetParent(root, false);
                boat.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            }

            BuildingDefinition definition = TownSimulation.GetDefinition(BuildingKind.Dock);
            float mooringZ = (dock.Z + definition.Depth * 0.5f) * cellSize;
            float mooringX = (dock.X + definition.Width + 0.65f) * cellSize;
            float positionZ = mooringZ;
            if (departing)
                positionZ = Mathf.Lerp(mooringZ, mooringZ - 24f, Mathf.SmoothStep(0f, 1f, (day - departure) / SailingDays));
            else if (day < arrival)
                positionZ = Mathf.Lerp(mooringZ + 22f, mooringZ, Mathf.SmoothStep(0f, 1f, 1f - (arrival - day) / SailingDays));

            boat.SetActive(true);
            boat.transform.localPosition = new Vector3(mooringX, Waterline + Mathf.Sin(day * 20f) * 0.035f, positionZ);
        }

        private LineRenderer MakeOutline(string name)
        {
            var marker = new GameObject(name);
            marker.transform.SetParent(root, false);
            LineRenderer line = marker.AddComponent<LineRenderer>();
            line.sharedMaterial = outline;
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = 4;
            line.widthMultiplier = 0.065f;
            line.alignment = LineAlignment.View;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.enabled = false;
            return line;
        }

        private void DrawOutline(LineRenderer line, int x, int z, BuildingKind kind, Color color)
        {
            BuildingDefinition definition = TownSimulation.GetDefinition(kind);
            float left = x * cellSize;
            float right = (x + definition.Width) * cellSize;
            float bottom = z * cellSize;
            float top = (z + definition.Depth) * cellSize;
            const float elevation = 0.08f;
            outlineProperties.SetColor("_BaseColor", color);
            line.SetPropertyBlock(outlineProperties);
            line.SetPosition(0, new Vector3(left, elevation, bottom));
            line.SetPosition(1, new Vector3(left, elevation, top));
            line.SetPosition(2, new Vector3(right, elevation, top));
            line.SetPosition(3, new Vector3(right, elevation, bottom));
            line.enabled = true;
        }

        private static Material MakeMaterial(string name, Color color, string shaderName)
        {
            Shader shader = Shader.Find(shaderName) ?? Shader.Find("Unlit/Color");
            return new Material(shader) { name = name, color = color };
        }
    }
}
