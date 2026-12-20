using System.Collections.Generic;
using UnityEngine;

namespace RealityStrike.UI
{
    /// <summary>
    /// Owns the canvas and every screen. Use <see cref="ShowOnly"/> to switch pages.
    /// Call <see cref="Build"/> once after adding the component.
    /// </summary>
    public sealed class UiRoot : MonoBehaviour
    {
        private readonly List<UiScreen> screens = new List<UiScreen>(12);

        public SplashScreen Splash { get; private set; }
        public MainMenuScreen MainMenu { get; private set; }
        public ModeSelectScreen ModeSelect { get; private set; }
        public WeaponSelectScreen WeaponSelect { get; private set; }
        public ArSetupScreen ArSetup { get; private set; }
        public PlacementScreen Placement { get; private set; }
        public SettingsScreen Settings { get; private set; }
        public HudScreen Hud { get; private set; }
        public PauseScreen Pause { get; private set; }
        public GameOverScreen GameOver { get; private set; }

        /// <summary>Creates the canvas, event system and all screens (all hidden).</summary>
        public void Build()
        {
            UiFactory.EnsureEventSystem();
            Canvas canvas = UiFactory.CreateCanvas("UiCanvas", 100, transform);
            Transform parent = canvas.transform;

            Splash = Add(UiScreen.Create<SplashScreen>(parent));
            MainMenu = Add(UiScreen.Create<MainMenuScreen>(parent));
            ModeSelect = Add(UiScreen.Create<ModeSelectScreen>(parent));
            WeaponSelect = Add(UiScreen.Create<WeaponSelectScreen>(parent));
            ArSetup = Add(UiScreen.Create<ArSetupScreen>(parent));
            Placement = Add(UiScreen.Create<PlacementScreen>(parent));
            Settings = Add(UiScreen.Create<SettingsScreen>(parent));
            Hud = Add(UiScreen.Create<HudScreen>(parent));
            Pause = Add(UiScreen.Create<PauseScreen>(parent));
            GameOver = Add(UiScreen.Create<GameOverScreen>(parent));
        }

        /// <summary>Shows up to two screens (for example HUD + Pause) and hides all others.</summary>
        public void ShowOnly(UiScreen first, UiScreen second = null)
        {
            for (int i = 0; i < screens.Count; i++)
            {
                UiScreen screen = screens[i];
                if (screen == first || screen == second)
                {
                    screen.Show();
                }
                else if (screen.gameObject.activeSelf)
                {
                    screen.Hide();
                }
            }
        }

        private T Add<T>(T screen) where T : UiScreen
        {
            screens.Add(screen);
            return screen;
        }
    }
}
