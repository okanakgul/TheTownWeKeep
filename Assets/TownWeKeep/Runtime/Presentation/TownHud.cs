using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace TownWeKeep
{
    public sealed class TownHud : IDisposable
    {
        private readonly TownGame game;
        private readonly UIDocument document;
        private readonly VisualElement hud;
        private readonly VisualElement overlay;
        private readonly ScrollView side;
        private readonly VisualElement inspector;
        private readonly VisualElement merchant;
        private readonly VisualElement visit;
        private readonly VisualElement workerControls;
        private readonly VisualElement reserveControls;
        private readonly List<VisualElement> pointerSurfaces = new List<VisualElement>();
        private readonly Dictionary<BuildingKind, Button> buildButtons = new Dictionary<BuildingKind, Button>();
        private readonly Dictionary<Difficulty, Button> difficultyButtons = new Dictionary<Difficulty, Button>();
        private readonly Dictionary<float, Button> speedButtons = new Dictionary<float, Button>();
        private readonly Label day;
        private readonly Label logs;
        private readonly Label planks;
        private readonly Label grain;
        private readonly Label stone;
        private readonly Label housing;
        private readonly Label workers;
        private readonly Label objective;
        private readonly Label provisions;
        private readonly Label feedback;
        private readonly Label controls;
        private readonly Label inspectorTitle;
        private readonly Label buildingStatus;
        private readonly Label workerCount;
        private readonly Button addWorker;
        private readonly Button removeWorker;
        private readonly Button repair;
        private readonly Label merchantStatus;
        private readonly Button trade;
        private readonly Label visitTitle;
        private readonly Label visitStatus;
        private readonly Label setAside;
        private readonly Button addReserve;
        private readonly Button removeReserve;
        private readonly Button fillReserve;
        private readonly Label overlayTitle;
        private readonly Label introduction;
        private readonly Label difficultyDescription;
        private readonly Label menuFeedback;
        private readonly Button start;
        private readonly Button resume;
        private readonly Button save;
        private readonly Button load;
        private readonly Slider volume;
        private readonly Toggle fullscreen;
        private Difficulty pendingDifficulty = Difficulty.Standard;
        private bool confirmRestart;
        private float refreshAfter;

        public TownHud(TownGame game)
        {
            this.game = game ?? throw new ArgumentNullException(nameof(game));
            PanelSettings settings = Resources.Load<PanelSettings>("TownWeKeep/TownPanelSettings");
            StyleSheet style = Resources.Load<StyleSheet>("TownWeKeep/TownHud");
            if (settings == null || style == null)
                throw new InvalidOperationException("The town HUD panel settings and style sheet are required.");

            var ui = new GameObject("Town HUD");
            ui.transform.SetParent(game.transform, false);
            ui.SetActive(false);
            document = ui.AddComponent<UIDocument>();
            document.panelSettings = settings;
            ui.SetActive(true);

            VisualElement root = document.rootVisualElement;
            root.styleSheets.Add(style);
            root.AddToClassList("town-root");
            root.pickingMode = PickingMode.Ignore;
            root.RegisterCallback<GeometryChangedEvent>(OnPanelResized);
            hud = Container(root, "town-fill");
            hud.pickingMode = PickingMode.Ignore;

            VisualElement header = Surface(hud, "town-card", "town-header");
            VisualElement clock = Container(header, "town-clock");
            Text(clock, "THE TOWN WE KEEP", "town-kicker");
            day = Text(clock, "", "town-day");
            VisualElement resources = Container(header, "town-resources");
            logs = Stat(resources, "Logs", TownHudIcon.Symbol.Logs, new Color32(193, 142, 99, 255));
            planks = Stat(resources, "Planks", TownHudIcon.Symbol.Planks, new Color32(224, 178, 116, 255));
            grain = Stat(resources, "Grain", TownHudIcon.Symbol.Grain, new Color32(231, 197, 107, 255));
            stone = Stat(resources, "Stone", TownHudIcon.Symbol.Stone, new Color32(171, 183, 181, 255));
            housing = Stat(resources, "Beds", TownHudIcon.Symbol.Home, new Color32(230, 177, 154, 255));
            workers = Stat(resources, "Workers", TownHudIcon.Symbol.Workers, new Color32(162, 193, 157, 255));
            VisualElement time = Container(header, "town-time");
            AddSpeed(time, "Pause", 0f);
            AddSpeed(time, "1×", 1f);
            AddSpeed(time, "2×", 2f);
            AddSpeed(time, "4×", 4f);
            ActionButton(time, "Menu", () => game.SetMenuOpen(true), "town-button", "town-menu-button");

            VisualElement journal = Surface(hud, "town-card", "town-journal");
            Text(journal, "RETURN HOME", "town-kicker");
            objective = Text(journal, "", "town-objective");
            provisions = Text(journal, "", "town-caption");

            side = new ScrollView(ScrollViewMode.Vertical)
            {
                verticalScrollerVisibility = ScrollerVisibility.Auto,
                horizontalScrollerVisibility = ScrollerVisibility.Hidden
            };
            side.AddToClassList("town-side");
            hud.Add(side);
            inspector = Surface(side, "town-card", "town-side-card");
            Text(inspector, "BUILDING", "town-kicker");
            inspectorTitle = Text(inspector, "", "town-subtitle");
            buildingStatus = Text(inspector, "", "town-body");
            repair = ActionButton(inspector, "Start repair", game.RestoreSelected, "town-button", "town-primary");
            workerControls = Container(inspector, "town-stepper");
            removeWorker = ActionButton(workerControls, "−", () => AdjustWorkers(-1), "town-button", "town-step");
            removeWorker.tooltip = "Release one worker";
            workerCount = Text(workerControls, "", "town-step-value");
            addWorker = ActionButton(workerControls, "+", () => AdjustWorkers(1), "town-button", "town-step");
            addWorker.tooltip = "Assign one worker";

            merchant = Surface(side, "town-card", "town-side-card");
            Text(merchant, "RIVER TRADE", "town-kicker");
            merchantStatus = Text(merchant, "", "town-body");
            trade = ActionButton(merchant, "Make trade", game.Trade, "town-button", "town-primary");

            visit = Surface(side, "town-card", "town-side-card", "town-visit");
            Text(visit, "THE SOLDIERS’ RETURN", "town-kicker");
            visitTitle = Text(visit, "", "town-subtitle");
            visitStatus = Text(visit, "", "town-body");
            reserveControls = Container(visit, "town-reserve");
            VisualElement reserveStepper = Container(reserveControls, "town-stepper");
            removeReserve = ActionButton(reserveStepper, "−", () => AdjustReserve(-1), "town-button", "town-step");
            removeReserve.tooltip = "Return one grain to general supplies";
            setAside = Text(reserveStepper, "", "town-step-value");
            addReserve = ActionButton(reserveStepper, "+", () => AdjustReserve(1), "town-button", "town-step");
            addReserve.tooltip = "Set aside one grain";
            fillReserve = ActionButton(reserveControls, "Set aside available grain", FillReserve, "town-button");

            VisualElement footer = Container(hud, "town-footer");
            footer.pickingMode = PickingMode.Ignore;
            feedback = Text(footer, "", "town-card", "town-feedback");
            feedback.pickingMode = PickingMode.Ignore;
            VisualElement build = Surface(footer, "town-card", "town-build");
            VisualElement buildTray = Container(build, "town-build-tray");
            AddBuildOption(buildTray, BuildingKind.Cottage);
            AddBuildOption(buildTray, BuildingKind.LoggingCamp);
            AddBuildOption(buildTray, BuildingKind.Sawmill);
            AddBuildOption(buildTray, BuildingKind.Field);
            controls = Text(build, "", "town-caption", "town-controls");

            overlay = Container(root, "town-fill", "town-veil");
            var menuScroll = new ScrollView(ScrollViewMode.Vertical)
            {
                verticalScrollerVisibility = ScrollerVisibility.Auto,
                horizontalScrollerVisibility = ScrollerVisibility.Hidden
            };
            menuScroll.AddToClassList("town-menu-scroll");
            overlay.Add(menuScroll);
            VisualElement menu = Container(menuScroll, "town-card", "town-menu");
            Text(menu, "RETURN HOME", "town-kicker");
            overlayTitle = Text(menu, "", "town-title");
            introduction = Text(menu, "", "town-introduction");

            VisualElement continueActions = Container(menu, "town-actions");
            resume = ActionButton(continueActions, "Resume", () => game.SetMenuOpen(false),
                "town-button", "town-primary");
            save = ActionButton(continueActions, "Save town", game.Save, "town-button");
            load = ActionButton(continueActions, "Load saved town", game.Load, "town-button");

            Text(menu, "DIFFICULTY", "town-kicker", "town-settings-heading");
            VisualElement choices = Container(menu, "town-actions");
            AddDifficulty(choices, Difficulty.Forgiving, "Forgiving");
            AddDifficulty(choices, Difficulty.Standard, "Standard");
            AddDifficulty(choices, Difficulty.Hard, "Hard");
            difficultyDescription = Text(menu, "", "town-caption", "town-difficulty-description");
            start = ActionButton(menu, "Start chapter", StartChapter, "town-button", "town-primary", "town-start");

            VisualElement settingsRow = Container(menu, "town-settings");
            volume = new Slider("Volume", 0f, 1f) { name = "town-volume" };
            volume.AddToClassList("town-volume");
            volume.RegisterValueChangedCallback(change => game.SetVolume(change.newValue));
            settingsRow.Add(volume);
            fullscreen = new Toggle("Fullscreen") { name = "town-fullscreen" };
            fullscreen.AddToClassList("town-fullscreen");
            fullscreen.RegisterValueChangedCallback(change => game.SetFullscreen(change.newValue));
            settingsRow.Add(fullscreen);
            ActionButton(settingsRow, "Quit", game.Quit, "town-button");
            menuFeedback = Text(menu, "", "town-caption", "town-menu-feedback");
            Tick();
        }

        public bool BlocksWorldPointer
        {
            get
            {
                if (game.Simulation == null || game.MenuOpen || overlay.resolvedStyle.display != DisplayStyle.None)
                    return true;

                Mouse mouse = Mouse.current;
                IPanel panel = document.rootVisualElement.panel;
                if (mouse == null || panel == null)
                    return false;

                Vector2 mousePosition = mouse.position.ReadValue();
                var screenPoint = new Vector2(mousePosition.x, Screen.height - mousePosition.y);
                Vector2 point = RuntimePanelUtils.ScreenToPanel(panel, screenPoint);
                foreach (VisualElement surface in pointerSurfaces)
                {
                    if (surface.resolvedStyle.display == DisplayStyle.None || !surface.worldBound.Contains(point))
                        continue;

                    bool sideCard = surface == inspector || surface == merchant || surface == visit;
                    if (!sideCard || side.contentViewport.worldBound.Contains(point))
                        return true;
                }

                return side.verticalScroller.visible && side.verticalScroller.enabledInHierarchy &&
                    side.verticalScroller.resolvedStyle.display != DisplayStyle.None &&
                    side.verticalScroller.worldBound.Contains(point);
            }
        }

        public void Tick()
        {
            TownSimulation town = game.Simulation;
            bool running = town != null;
            bool showMenu = !running || game.MenuOpen;
            Show(hud, running);
            Show(overlay, showMenu);
            if (Time.unscaledTime < refreshAfter)
                return;
            refreshAfter = Time.unscaledTime + 0.08f;

            if (showMenu)
                RefreshMenu(running);
            else
                confirmRestart = false;

            if (!running)
                return;

            TownState state = town.State;
            SetText(day, $"Day {Mathf.FloorToInt(state.Day)}  /  {state.Difficulty}");
            SetText(logs, Whole(state.Logs));
            SetText(planks, Whole(state.Planks));
            SetText(grain, Whole(town.AvailableGrain));
            SetText(stone, Whole(state.Stone));
            SetText(housing, $"{state.Population} / {town.HousingCapacity}");
            SetText(workers, $"{town.AssignedWorkers} / {town.TotalWorkers}");
            SetText(objective, town.Objective);
            SetText(provisions, $"{town.DaysOfFood:0.0} days of grain  ·  {town.GrainPerDay:0.#} used each day");
            provisions.EnableInClassList("town-caution", town.DaysOfFood < 2f);

            foreach (KeyValuePair<float, Button> option in speedButtons)
                option.Value.EnableInClassList("town-active", Mathf.Approximately(game.Speed, option.Key));
            foreach (KeyValuePair<BuildingKind, Button> option in buildButtons)
                option.Value.EnableInClassList("town-active", game.Placement == option.Key);

            RefreshInspector(town);
            RefreshMerchant(town);
            RefreshVisit(town);
            Show(feedback, !string.IsNullOrWhiteSpace(game.Feedback));
            SetText(feedback, game.Feedback);
            SetText(controls, game.Placement.HasValue
                ? (string.IsNullOrWhiteSpace(game.PlacementHint) ? "Click to place  ·  Right click or Esc to cancel"
                    : $"{game.PlacementHint}  ·  Right click or Esc to cancel")
                : "Click to inspect  ·  WASD or arrows to pan  ·  Mouse wheel to zoom");
        }

        public void Dispose()
        {
            if (document != null)
                Object.Destroy(document.gameObject);
        }

        private void RefreshMenu(bool running)
        {
            SetText(overlayTitle, running ? "Town paused" : "The Town We Keep");
            SetText(introduction, running ? "Save your town or choose a difficulty to start again."
                : "Your people have returned to a town in ruins. Rebuild the trading dock, feed the settlement, and prepare for the soldiers’ return.");
            Show(resume, running);
            Show(save, running);
            load.SetEnabled(game.HasSave);
            start.text = confirmRestart ? "Confirm restart" : (running ? "Restart chapter" : "Start chapter");
            volume.SetValueWithoutNotify(game.Volume);
            fullscreen.SetValueWithoutNotify(game.Fullscreen);
            foreach (KeyValuePair<Difficulty, Button> option in difficultyButtons)
                option.Value.EnableInClassList("town-active", option.Key == pendingDifficulty);
            SetText(difficultyDescription, TownSimulation.DescribeDifficulty(pendingDifficulty));
            Show(menuFeedback, !string.IsNullOrWhiteSpace(game.Feedback));
            SetText(menuFeedback, game.Feedback);
        }

        private void RefreshInspector(TownSimulation town)
        {
            TownBuilding building = town.FindBuilding(game.SelectedId);
            Show(inspector, building != null);
            if (building == null)
                return;

            BuildingDefinition definition = TownSimulation.GetDefinition(building.Kind);
            int limit = town.GetWorkerLimit(building);
            bool repairAvailable = !building.Finished && !building.WorkStarted &&
                (building.Kind == BuildingKind.Dock || building.Kind == BuildingKind.Cellar);
            SetText(inspectorTitle, definition.Name);
            SetText(buildingStatus, town.DescribeBuilding(building));
            Show(repair, repairAvailable);
            Show(workerControls, limit > 0);
            SetText(workerCount, $"{building.Workers} / {limit} assigned");
            removeWorker.SetEnabled(building.Workers > 0);
            addWorker.SetEnabled(building.Workers < limit && town.AssignedWorkers < town.TotalWorkers);
        }

        private void RefreshMerchant(TownSimulation town)
        {
            bool present = town.MerchantPresent;
            float arrival = town.MerchantArrivalDay;
            bool scheduled = arrival >= 0f && !float.IsInfinity(arrival) && !float.IsNaN(arrival);
            Show(merchant, present || scheduled);
            if (present)
            {
                string departure = $"Leaves in {TimeRemaining(town.MerchantDepartureDay - town.State.Day)}.";
                string offer = town.State.TradedThisVisit ? "Traded this visit."
                    : $"Trade {town.TradePlanks} planks for {town.TradeGrain} grain.";
                SetText(merchantStatus, $"{offer} {departure}");
            }
            else if (scheduled)
                SetText(merchantStatus, $"The merchant is due in {TimeRemaining(arrival - town.State.Day)}.");
            Show(trade, present && !town.State.TradedThisVisit);
            trade.SetEnabled(town.CanTrade);
        }

        private void RefreshVisit(TownSimulation town)
        {
            Show(visit, town.VisitPending || town.VisitResolved);
            Show(reserveControls, town.VisitPending);
            if (town.VisitPending)
            {
                int reserved = town.State.ReservedGrain;
                int maximum = MaximumReserve(town);
                SetText(visitTitle, $"Due in {TimeRemaining(town.VisitDay - town.State.Day)}");
                SetText(visitStatus, $"The soldiers demand {town.Demand} grain. The cellar currently protects {town.ProtectedGrain}. Grain set aside is held for their visit.");
                SetText(setAside, $"{reserved} / {town.Demand} grain set aside");
                addReserve.SetEnabled(reserved < maximum);
                removeReserve.SetEnabled(reserved > 0);
                fillReserve.SetEnabled(reserved < maximum);
            }
            else if (town.VisitResolved)
            {
                SetText(visitTitle, town.ChapterComplete ? "The town stands" : "The soldiers have left");
                SetText(visitStatus, town.LastVisitSummary);
            }
        }

        private void AddBuildOption(VisualElement parent, BuildingKind kind)
        {
            BuildingDefinition definition = TownSimulation.GetDefinition(kind);
            var button = new Button(() => game.SetPlacement(game.Placement == kind ? (BuildingKind?)null : kind))
            {
                name = $"build-{kind}",
                tooltip = $"Build {definition.Name}. {definition.CostText}"
            };
            button.AddToClassList("town-button");
            button.AddToClassList("town-build-button");
            Text(button, definition.Name, "town-build-name").pickingMode = PickingMode.Ignore;
            Text(button, definition.CostText, "town-build-cost").pickingMode = PickingMode.Ignore;
            parent.Add(button);
            buildButtons.Add(kind, button);
        }

        private void AddSpeed(VisualElement parent, string title, float speed)
        {
            speedButtons.Add(speed, ActionButton(parent, title, () => game.SetSpeed(speed),
                "town-button", "town-speed"));
        }

        private void AddDifficulty(VisualElement parent, Difficulty difficulty, string title)
        {
            difficultyButtons.Add(difficulty, ActionButton(parent, title, () =>
            {
                pendingDifficulty = difficulty;
                confirmRestart = false;
                refreshAfter = 0f;
                Tick();
            }, "town-button", "town-difficulty"));
        }

        private Label Stat(VisualElement parent, string name, TownHudIcon.Symbol symbol, Color color)
        {
            VisualElement stat = Container(parent, "town-stat");
            stat.tooltip = name == "Workers" ? "Assigned workers / total workers"
                : (name == "Beds" ? "Settlers / housing capacity" : name);
            stat.Add(new TownHudIcon(symbol, color));
            VisualElement reading = Container(stat, "town-reading");
            Text(reading, name, "town-stat-name");
            return Text(reading, "0", "town-stat-value");
        }

        private void StartChapter()
        {
            if (game.Simulation != null && !confirmRestart)
            {
                confirmRestart = true;
                refreshAfter = 0f;
                Tick();
                return;
            }

            confirmRestart = false;
            game.StartNew(pendingDifficulty);
        }

        private void AdjustWorkers(int change)
        {
            TownBuilding building = game.Simulation?.FindBuilding(game.SelectedId);
            if (building != null)
                game.SetWorkers(building.Workers + change);
        }

        private void AdjustReserve(int change)
        {
            if (game.Simulation != null)
                game.SetReservedGrain(game.Simulation.State.ReservedGrain + change);
        }

        private void FillReserve()
        {
            if (game.Simulation != null)
                game.SetReservedGrain(MaximumReserve(game.Simulation));
        }

        private VisualElement Surface(VisualElement parent, params string[] classes)
        {
            VisualElement surface = Container(parent, classes);
            pointerSurfaces.Add(surface);
            return surface;
        }

        private static VisualElement Container(VisualElement parent, params string[] classes)
        {
            var element = new VisualElement();
            foreach (string className in classes)
                element.AddToClassList(className);
            parent.Add(element);
            return element;
        }

        private static Label Text(VisualElement parent, string content, params string[] classes)
        {
            var label = new Label(content);
            foreach (string className in classes)
                label.AddToClassList(className);
            parent.Add(label);
            return label;
        }

        private static Button ActionButton(VisualElement parent, string caption, Action action, params string[] classes)
        {
            var button = new Button(action) { text = caption };
            foreach (string className in classes)
                button.AddToClassList(className);
            parent.Add(button);
            return button;
        }

        private static void Show(VisualElement element, bool visible)
        {
            DisplayStyle desired = visible ? DisplayStyle.Flex : DisplayStyle.None;
            if (element.style.display.value != desired || element.style.display.keyword != StyleKeyword.Undefined)
                element.style.display = desired;
        }

        private static void SetText(Label label, string value)
        {
            if (label.text != value)
                label.text = value;
        }

        private static void OnPanelResized(GeometryChangedEvent change)
        {
            if (change.currentTarget is VisualElement panel)
                panel.EnableInClassList("town-compact", change.newRect.width < 1360f);
        }

        private static int MaximumReserve(TownSimulation town) =>
            Mathf.Min(town.Demand, Mathf.FloorToInt(town.State.Grain + 0.0001f));

        private static string TimeRemaining(float days)
        {
            if (days >= 1f)
                return days <= 1.01f ? "1 day" : $"{days:0.#} days";
            int hours = Mathf.Max(1, Mathf.CeilToInt(days * 24f));
            return hours == 1 ? "1 hour" : $"{hours} hours";
        }

        private static string Whole(float value) => Mathf.FloorToInt(value + 0.0001f).ToString();
    }
}
