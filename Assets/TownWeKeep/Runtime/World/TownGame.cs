using UnityEngine;
using UnityEngine.InputSystem;

namespace TownWeKeep
{
    [DisallowMultipleComponent]
    public sealed class TownGame : MonoBehaviour
    {
        private const float CellSize = 2f;
        private const float SecondsPerDay = 45f;
        private const string VolumeKey = "TownWeKeep.Volume";
        private const string FullscreenKey = "TownWeKeep.Fullscreen";

        private TownCamera townCamera;
        private TownWorld world;
        private TownAudio sound;
        private TownPersistence persistence;
        private TownHud hud;
        private float feedbackTime;
        private bool merchantPresent;
        private bool warningActive;
        private bool visitResolved;
        private bool finishedChapter;

        public TownSimulation Simulation { get; private set; }
        public int SelectedId { get; private set; }
        public BuildingKind? Placement { get; private set; }
        public bool MenuOpen { get; private set; } = true;
        public float Speed { get; private set; } = 1f;
        public float Volume { get; private set; }
        public bool Fullscreen { get; private set; }
        public string Feedback { get; private set; } = string.Empty;
        public string PlacementHint { get; private set; } = string.Empty;
        public bool HasSave => persistence != null && persistence.HasSave;

        private void Awake()
        {
            Camera mainCamera = Camera.main;
            if (mainCamera == null)
            {
                Debug.LogError("The town scene requires a camera tagged MainCamera.");
                enabled = false;
                return;
            }

            persistence = new TownPersistence();
            townCamera = new TownCamera(mainCamera, CellSize);
            world = new TownWorld(transform, CellSize);
            sound = new TownAudio(transform);
            SetVolume(PlayerPrefs.GetFloat(VolumeKey, 0.7f));
            SetFullscreen(PlayerPrefs.GetInt(FullscreenKey, 0) != 0);
            hud = new TownHud(this);
            hud.Tick();
        }

        private void Update()
        {
            float elapsed = Mathf.Min(0.2f, Time.unscaledDeltaTime);
            if (feedbackTime > 0f)
            {
                feedbackTime -= elapsed;
                if (feedbackTime <= 0f)
                    Feedback = string.Empty;
            }

            Keyboard keyboard = Keyboard.current;
            Mouse mouse = Mouse.current;
            if (Simulation != null && keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                if (Placement.HasValue)
                    SetPlacement(null);
                else
                    SetMenuOpen(!MenuOpen);
            }

            if (Simulation != null && !MenuOpen)
            {
                bool overHud = hud.BlocksWorldPointer;
                townCamera.Move(keyboard, mouse, overHud, elapsed);
                HandleWorldPointer(mouse, overHud);
                float elapsedDays = elapsed * Speed / SecondsPerDay;
                Simulation.Advance(elapsedDays);
                world.Sync(Simulation, SelectedId, elapsedDays);
                CheckTownEvents();
            }
            else
            {
                world.Preview(null, 0, 0, false);
            }

            hud.Tick();
        }

        private void OnDestroy()
        {
            hud?.Dispose();
            world?.Dispose();
            sound?.Dispose();
        }

        private void OnApplicationQuit() => PlayerPrefs.Save();

        public void StartNew(Difficulty difficulty)
        {
            BeginTown(new TownSimulation(difficulty));
            Announce("The families have returned to the old landing.");
        }

        public void Load()
        {
            bool loaded = persistence.TryLoad(out TownSimulation town, out string message);
            if (loaded)
                BeginTown(town);
            Announce(message, loaded);
        }

        public void Save()
        {
            if (Simulation != null)
            {
                bool saved = persistence.TrySave(Simulation, out string message);
                Announce(message, saved);
            }
        }

        public void SetMenuOpen(bool open)
        {
            MenuOpen = open || Simulation == null;
            if (MenuOpen)
                SetPlacement(null);
            else
                PlayerPrefs.Save();
        }

        public void SetSpeed(float speed) => Speed = Mathf.Clamp(speed, 0f, 4f);

        public void SetVolume(float volume)
        {
            Volume = Mathf.Clamp01(volume);
            PlayerPrefs.SetFloat(VolumeKey, Volume);
            sound?.SetVolume(Volume);
        }

        public void SetFullscreen(bool fullscreen)
        {
            Fullscreen = fullscreen;
            PlayerPrefs.SetInt(FullscreenKey, fullscreen ? 1 : 0);
#if !UNITY_EDITOR
            Screen.fullScreenMode = fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
#endif
        }

        public void SetPlacement(BuildingKind? kind)
        {
            Placement = kind;
            if (kind.HasValue)
            {
                SelectedId = 0;
                BuildingDefinition definition = TownSimulation.GetDefinition(kind.Value);
                PlacementHint = definition.CostText;
            }
            else
            {
                PlacementHint = string.Empty;
                world?.Preview(null, 0, 0, false);
            }
        }

        public void SetWorkers(int count)
        {
            if (Simulation == null || SelectedId == 0)
                return;
            bool success = Simulation.TrySetWorkers(SelectedId, count, out string reason);
            Announce(success ? "Worker assignment updated." : reason, success);
        }

        public void RestoreSelected()
        {
            if (Simulation == null || SelectedId == 0)
                return;
            bool success = Simulation.TryRestore(SelectedId, out string reason);
            Announce(!success ? reason : Simulation.FindBuilding(SelectedId).Workers > 0
                ? "Materials committed. Repair started."
                : "Materials committed. Assign labor to begin the repair.", success);
        }

        public void Trade()
        {
            if (Simulation == null)
                return;
            bool success = Simulation.TryTrade(out string reason);
            Announce(success ? $"Traded {Simulation.TradePlanks} planks for {Simulation.TradeGrain} grain." : reason, success);
            CheckTownEvents();
        }

        public void SetReservedGrain(int amount)
        {
            if (Simulation == null)
                return;
            bool success = Simulation.TrySetReservedGrain(amount, out string reason);
            Announce(success ? $"{Simulation.State.ReservedGrain} grain set aside for the demand." : reason, success);
        }

        public void Quit()
        {
            PlayerPrefs.Save();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void BeginTown(TownSimulation town)
        {
            Simulation = town;
            SelectedId = 0;
            Speed = 1f;
            MenuOpen = false;
            SetPlacement(null);
            townCamera.Reset();
            world.Reset();
            world.Sync(town, 0, 0f);
            merchantPresent = town.MerchantPresent;
            warningActive = town.VisitPending;
            visitResolved = town.VisitResolved;
            finishedChapter = town.ChapterComplete;
        }

        private void HandleWorldPointer(Mouse mouse, bool overHud)
        {
            if (mouse == null || overHud)
            {
                world.Preview(null, 0, 0, false);
                return;
            }

            if (mouse.rightButton.wasPressedThisFrame)
            {
                SetPlacement(null);
                SelectedId = 0;
            }

            Vector2 point = mouse.position.ReadValue();
            if (!townCamera.TryGridPosition(point, out int x, out int z))
            {
                world.Preview(null, 0, 0, false);
                return;
            }

            if (Placement.HasValue)
            {
                BuildingKind kind = Placement.Value;
                bool allowed = Simulation.CanPlace(kind, x, z, out string reason);
                PlacementHint = allowed ? TownSimulation.GetDefinition(kind).CostText : reason;
                world.Preview(kind, x, z, allowed);
                if (!mouse.leftButton.wasPressedThisFrame)
                    return;

                if (Simulation.TryPlace(kind, x, z, out int id, out reason))
                {
                    SetPlacement(null);
                    SelectedId = id;
                    Announce(Simulation.FindBuilding(id).Workers > 0
                        ? "Construction started. You can reassign its labor here."
                        : "Site marked. Assign a worker to build it.");
                    sound.Play(TownAudio.Cue.Build);
                }
                else
                {
                    Announce(reason, false);
                }
            }
            else if (mouse.leftButton.wasPressedThisFrame)
            {
                if (world.TryPick(townCamera.PointerRay(point), out int id))
                    SelectedId = id;
                else
                    SelectedId = Simulation.FindBuildingAt(x, z)?.Id ?? 0;
            }
        }

        private void CheckTownEvents()
        {
            if (Simulation.MerchantPresent && !merchantPresent)
                sound.Play(TownAudio.Cue.Merchant);
            if (Simulation.VisitPending && !warningActive)
                sound.Play(TownAudio.Cue.Warning);
            if (Simulation.VisitResolved && !visitResolved)
                sound.Play(TownAudio.Cue.Build);
            if (Simulation.ChapterComplete && !finishedChapter)
                sound.Play(TownAudio.Cue.Relief);

            merchantPresent = Simulation.MerchantPresent;
            warningActive = Simulation.VisitPending;
            visitResolved = Simulation.VisitResolved;
            finishedChapter = Simulation.ChapterComplete;
        }

        private void Announce(string message, bool success = true)
        {
            Feedback = message ?? string.Empty;
            feedbackTime = 6f;
            sound?.Play(success ? TownAudio.Cue.Confirm : TownAudio.Cue.Reject);
        }
    }
}
