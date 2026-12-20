using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using RealityStrike.AI;
using RealityStrike.AR;
using RealityStrike.Audio;
using RealityStrike.Players;
using RealityStrike.Progression;
using RealityStrike.UI;
using RealityStrike.Weapons;

namespace RealityStrike.Core
{
    /// <summary>
    /// Application entry point placed in the main scene. Builds the interface, the AR rig, the local
    /// player and both game modes from code, then connects screens to the game flow.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameApp : MonoBehaviour
    {
        private const float SplashSeconds = 1.5f;
        private const float ArenaRadius = 1.5f;

        private GameManager manager;
        private UiRoot ui;
        private ArRig rig;
        private LocalPlayer player;
        private PracticeModeController practice;
        private SurvivalModeController survival;
        private GameMode pendingMode = GameMode.None;
        private WeaponType pendingWeapon = WeaponType.LaserRifle;

        private void Start()
        {
            manager = GameManager.Instance;
            if (manager == null)
            {
                manager = gameObject.AddComponent<GameManager>();
            }

            GameObject uiObject = new GameObject("UiRoot");
            ui = uiObject.AddComponent<UiRoot>();
            ui.Build();

            GameObject rigObject = new GameObject("ArRig");
            rig = rigObject.AddComponent<ArRig>();
            rig.Build(ArenaRadius);

            if (LaserEffects.Instance == null)
            {
                new GameObject("LaserEffects").AddComponent<LaserEffects>();
            }

            player = rig.ArCamera.gameObject.AddComponent<LocalPlayer>();
            player.Weapon.SetAimOrigin(rig.ArCamera.transform);
            player.EquipWeapon(WeaponType.LaserRifle);

            BuildModes();
            WireEvents();

            ui.Hud.Bind(player);
            ui.ShowOnly(ui.Splash);
            StartCoroutine(BootRoutine());
        }

        private void OnDestroy()
        {
            GameEvents.FlowStateChanged -= OnFlowStateChanged;

            if (ui != null)
            {
                ui.MainMenu.PlayRequested -= ShowModeSelect;
                ui.MainMenu.SettingsRequested -= ShowSettings;
                ui.MainMenu.QuitRequested -= QuitApp;
                ui.ModeSelect.ModeChosen -= OnModeChosen;
                ui.ModeSelect.BackRequested -= ShowMainMenu;
                ui.WeaponSelect.Confirmed -= OnWeaponConfirmed;
                ui.WeaponSelect.BackRequested -= ShowModeSelect;
                ui.Settings.BackRequested -= ShowMainMenu;
                ui.ArSetup.RetryRequested -= OnRetryRequested;
                ui.ArSetup.BackRequested -= OnReturnToMenu;
                ui.Placement.PlaceRequested -= OnPlaceRequested;
                ui.Placement.BackRequested -= OnReturnToMenu;
                ui.Hud.PauseRequested -= OnPauseRequested;
                ui.Pause.ResumeRequested -= OnResumeRequested;
                ui.Pause.RestartRequested -= OnRestartRequested;
                ui.Pause.MenuRequested -= OnReturnToMenu;
                ui.GameOver.ReplayRequested -= OnRestartRequested;
                ui.GameOver.MenuRequested -= OnReturnToMenu;
            }

            if (rig != null)
            {
                rig.Checker.ReadinessChanged -= OnReadinessChanged;
                rig.Placement.SurfaceAvailabilityChanged -= OnSurfaceAvailabilityChanged;
                rig.Placement.ArenaPlaced -= OnArenaPlaced;
            }

            if (player != null)
            {
                if (player.Weapon != null)
                {
                    player.Weapon.ShotFired -= OnShotFired;
                    player.Weapon.ReloadStarted -= OnReloadStarted;
                }

                if (player.Health != null)
                {
                    player.Health.Damaged -= OnPlayerDamaged;
                }

                if (player.Shield != null)
                {
                    player.Shield.Activated -= OnShieldActivated;
                }
            }
        }

        private void Update()
        {
            // The Android back button is reported as Escape by the Input System.
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame || manager == null)
            {
                return;
            }

            switch (manager.State)
            {
                case GameFlowState.Playing:
                    manager.Pause();
                    break;
                case GameFlowState.Paused:
                    manager.Resume();
                    break;
                case GameFlowState.Setup:
                case GameFlowState.Placement:
                    manager.ReturnToMenu();
                    break;
            }
        }

        private void BuildModes()
        {
            GameObject practiceObject = new GameObject("PracticeMode");
            TargetSpawner targets = practiceObject.AddComponent<TargetSpawner>();
            practice = practiceObject.AddComponent<PracticeModeController>();
            practice.SetSpawner(targets);

            GameObject survivalObject = new GameObject("SurvivalMode");
            DroneSpawner drones = survivalObject.AddComponent<DroneSpawner>();
            survival = survivalObject.AddComponent<SurvivalModeController>();
            survival.SetSpawner(drones);
        }

        private void WireEvents()
        {
            GameEvents.FlowStateChanged += OnFlowStateChanged;

            ui.MainMenu.PlayRequested += ShowModeSelect;
            ui.MainMenu.SettingsRequested += ShowSettings;
            ui.MainMenu.QuitRequested += QuitApp;
            ui.ModeSelect.ModeChosen += OnModeChosen;
            ui.ModeSelect.BackRequested += ShowMainMenu;
            ui.WeaponSelect.Confirmed += OnWeaponConfirmed;
            ui.WeaponSelect.BackRequested += ShowModeSelect;
            ui.Settings.BackRequested += ShowMainMenu;
            ui.ArSetup.RetryRequested += OnRetryRequested;
            ui.ArSetup.BackRequested += OnReturnToMenu;
            ui.Placement.PlaceRequested += OnPlaceRequested;
            ui.Placement.BackRequested += OnReturnToMenu;
            ui.Hud.PauseRequested += OnPauseRequested;
            ui.Pause.ResumeRequested += OnResumeRequested;
            ui.Pause.RestartRequested += OnRestartRequested;
            ui.Pause.MenuRequested += OnReturnToMenu;
            ui.GameOver.ReplayRequested += OnRestartRequested;
            ui.GameOver.MenuRequested += OnReturnToMenu;

            rig.Checker.ReadinessChanged += OnReadinessChanged;
            rig.Placement.SurfaceAvailabilityChanged += OnSurfaceAvailabilityChanged;
            rig.Placement.ArenaPlaced += OnArenaPlaced;

            player.Weapon.ShotFired += OnShotFired;
            player.Weapon.ReloadStarted += OnReloadStarted;
            player.Health.Damaged += OnPlayerDamaged;
            player.Shield.Activated += OnShieldActivated;
        }

        private IEnumerator BootRoutine()
        {
            yield return new WaitForSecondsRealtime(SplashSeconds);
            AudioService.StartAmbience();
            manager.ReturnToMenu();
        }

        // ---- Flow ----

        private void OnFlowStateChanged(GameFlowState state)
        {
            switch (state)
            {
                case GameFlowState.Menu:
                    StopRounds();
                    rig.Placement.EndPlacement();
                    rig.Placement.ClearArena();
                    rig.SetPlaneVisuals(false);
                    rig.Checker.SetSessionEnabled(false);
                    ui.ShowOnly(ui.MainMenu);
                    break;

                case GameFlowState.Setup:
                    ui.ArSetup.ShowReadiness(ArReadiness.Checking);
                    ui.ShowOnly(ui.ArSetup);
                    rig.Checker.Run();
                    break;

                case GameFlowState.Placement:
                    rig.Checker.SetSessionEnabled(true);
                    rig.Placement.TapToPlace = false;
                    rig.Placement.BeginPlacement();
                    rig.SetPlaneVisuals(true);
                    ui.Placement.SetSurfaceAvailable(false);
                    ui.ShowOnly(ui.Placement);
                    break;

                case GameFlowState.Playing:
                    ui.Hud.SetMode(manager.CurrentMode);
                    ui.ShowOnly(ui.Hud);
                    break;

                case GameFlowState.Paused:
                    ui.ShowOnly(ui.Hud, ui.Pause);
                    break;

                case GameFlowState.GameOver:
                    ShowResults();
                    break;
            }
        }

        private void ShowResults()
        {
            MatchRewards rewards = ProgressionManager.LastRewards;
            GameMode mode = manager.CurrentMode;

            if (mode == GameMode.SoloSurvival)
            {
                ui.GameOver.Display(mode, survival.Score, survival.Kills, survival.Wave, survival.SurvivalSeconds, rewards);
            }
            else
            {
                ui.GameOver.Display(mode, practice.Score, practice.Hits, 0, 0f, rewards);
            }

            ui.ShowOnly(ui.GameOver);
        }

        private void StopRounds()
        {
            if (practice != null)
            {
                practice.StopRound();
            }

            if (survival != null)
            {
                survival.StopRound();
            }
        }

        // ---- Menu navigation ----

        private void ShowMainMenu()
        {
            ui.ShowOnly(ui.MainMenu);
        }

        private void ShowModeSelect()
        {
            ui.ShowOnly(ui.ModeSelect);
        }

        private void ShowSettings()
        {
            ui.ShowOnly(ui.Settings);
        }

        private void OnModeChosen(GameMode mode)
        {
            pendingMode = mode;
            ui.ShowOnly(ui.WeaponSelect);
        }

        private void OnWeaponConfirmed(WeaponType type)
        {
            pendingWeapon = type;
            player.EquipWeapon(pendingWeapon);
            manager.StartMode(pendingMode);
        }

        private static void QuitApp()
        {
            Application.Quit();
        }

        // ---- AR setup and placement ----

        private void OnRetryRequested()
        {
            ui.ArSetup.ShowReadiness(ArReadiness.Checking);
            rig.Checker.Run();
        }

        private void OnReadinessChanged(ArReadiness readiness)
        {
            if (manager.State != GameFlowState.Setup)
            {
                return;
            }

            if (readiness == ArReadiness.Ready)
            {
                manager.SetState(GameFlowState.Placement);
                return;
            }

            ui.ArSetup.ShowReadiness(readiness);
        }

        private void OnSurfaceAvailabilityChanged(bool available)
        {
            ui.Placement.SetSurfaceAvailable(available);
        }

        private void OnPlaceRequested()
        {
            rig.Placement.ConfirmPlacement();
        }

        private void OnArenaPlaced(ArenaRoot arena)
        {
            rig.SetPlaneVisuals(false);

            if (manager.CurrentMode == GameMode.SoloSurvival)
            {
                survival.BeginRound(arena, player);
            }
            else
            {
                practice.BeginRound(arena);
            }
        }

        // ---- Pause, restart, menu ----

        private void OnPauseRequested()
        {
            manager.Pause();
        }

        private void OnResumeRequested()
        {
            manager.Resume();
        }

        private void OnRestartRequested()
        {
            if (manager.CurrentMode == GameMode.SoloSurvival)
            {
                survival.Restart();
            }
            else
            {
                practice.Restart();
            }
        }

        private void OnReturnToMenu()
        {
            StopRounds();
            manager.ReturnToMenu();
        }

        // ---- Feedback ----

        private void OnShotFired(ShotResult shot)
        {
            AudioService.Play(SfxType.Laser, Random.Range(0.95f, 1.05f), 0.6f);

            if (!shot.hitSomething)
            {
                return;
            }

            ui.Hud.FlashHit(shot.killed);
            AudioService.Play(shot.killed ? SfxType.Explosion : SfxType.Hit, 1f, 0.8f);
        }

        private void OnReloadStarted()
        {
            AudioService.Play(SfxType.Reload);
        }

        private void OnPlayerDamaged(Combat.DamageInfo info)
        {
            ui.Hud.FlashDamage();
            AudioService.Play(SfxType.Hit, 0.7f, 0.9f);
        }

        private void OnShieldActivated()
        {
            AudioService.Play(SfxType.Shield);
        }
    }
}
