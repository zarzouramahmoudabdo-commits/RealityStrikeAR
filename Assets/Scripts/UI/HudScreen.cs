using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using RealityStrike.Core;
using RealityStrike.Players;

namespace RealityStrike.UI
{
    /// <summary>
    /// In-game heads-up display: score, time, wave, health, ammo, crosshair, fire / reload /
    /// shield / pause buttons, damage flash and toast messages. Call <see cref="Bind"/> once.
    /// </summary>
    public sealed class HudScreen : UiScreen
    {
        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Vector2 TopRight = new Vector2(1f, 1f);
        private static readonly Vector2 BottomLeft = new Vector2(0f, 0f);
        private static readonly Vector2 BottomRight = new Vector2(1f, 0f);

        /// <summary>Raised when the pause button is pressed.</summary>
        public event Action PauseRequested;

        private LocalPlayer player;
        private bool bound;

        private LocalizedLabel scoreLabel;
        private LocalizedLabel timeLabel;
        private LocalizedLabel waveLabel;
        private LocalizedLabel healthLabel;
        private LocalizedLabel ammoLabel;
        private LocalizedLabel toastLabel;
        private LocalizedLabel shieldLabel;
        private UiBar healthBar;
        private UiBar reloadBar;
        private Image damageFlash;
        private Image crossHorizontal;
        private Image crossVertical;

        private float toastEnd;
        private float damageUntil;
        private float hitUntil;
        private Color hitColor = Color.white;
        private bool crossIsHit;
        private float lastFlashAlpha;
        private int lastShieldSecond = -1;

        protected override bool OpaqueBackground
        {
            get { return false; }
        }

        protected override void Build(RectTransform content)
        {
            damageFlash = UiFactory.CreatePanel("DamageFlash", content, new Color(1f, 0f, 0f, 0f));
            UiFactory.Stretch(damageFlash.rectTransform);
            damageFlash.raycastTarget = false;

            Vector2 center = new Vector2(0.5f, 0.5f);
            crossHorizontal = UiFactory.CreatePanel("CrossH", content, Color.white);
            crossHorizontal.raycastTarget = false;
            Place(crossHorizontal, center, center, Vector2.zero, new Vector2(60f, 4f));
            crossVertical = UiFactory.CreatePanel("CrossV", content, Color.white);
            crossVertical.raycastTarget = false;
            Place(crossVertical, center, center, Vector2.zero, new Vector2(4f, 60f));

            scoreLabel = UiFactory.CreateLabel(content, null, UiTheme.FontBody, UiTheme.Cyan, true);
            scoreLabel.SetKey("hud_score_fmt", 0);
            Place(scoreLabel, TopLeft, TopLeft, new Vector2(30f, -30f), new Vector2(420f, 60f));

            waveLabel = UiFactory.CreateLabel(content, null, UiTheme.FontBody, UiTheme.Magenta, true);
            waveLabel.SetKey("hud_wave_fmt", 0);
            Place(waveLabel, TopLeft, TopLeft, new Vector2(30f, -95f), new Vector2(420f, 60f));

            timeLabel = UiFactory.CreateLabel(content, null, UiTheme.FontBody, UiTheme.TextPrimary, false);
            timeLabel.SetKey("hud_time_fmt", "0:00");
            Place(timeLabel, TopCenter, TopCenter, new Vector2(60f, -30f), new Vector2(300f, 60f));

            Button pause = UiFactory.CreateButton(content, "common_pause", () =>
            {
                if (PauseRequested != null)
                {
                    PauseRequested();
                }
            }, UiTheme.Orange, 110f);
            Place(pause, TopRight, TopRight, new Vector2(-20f, -20f), new Vector2(230f, 110f));

            toastLabel = UiFactory.CreateLabel(content, null, UiTheme.FontHeader, UiTheme.Orange, false);
            Place(toastLabel, TopCenter, TopCenter, new Vector2(0f, -260f), new Vector2(900f, 90f));
            toastLabel.gameObject.SetActive(false);

            healthBar = UiFactory.CreateBar(content, UiTheme.Green, 36f);
            Place(healthBar, BottomLeft, BottomLeft, new Vector2(30f, 40f), new Vector2(460f, 36f));

            healthLabel = UiFactory.CreateLabel(content, null, UiTheme.FontSmall, UiTheme.TextPrimary, true);
            healthLabel.SetKey("hud_health_fmt", 100);
            Place(healthLabel, BottomLeft, BottomLeft, new Vector2(30f, 85f), new Vector2(460f, 50f));

            ammoLabel = UiFactory.CreateLabel(content, null, UiTheme.FontBody, UiTheme.Cyan, true);
            ammoLabel.SetKey("hud_ammo_fmt", 0, 0);
            Place(ammoLabel, BottomLeft, BottomLeft, new Vector2(30f, 145f), new Vector2(460f, 60f));

            reloadBar = UiFactory.CreateBar(content, UiTheme.Orange, 16f);
            reloadBar.SetValue(0f);
            Place(reloadBar, BottomLeft, BottomLeft, new Vector2(30f, 215f), new Vector2(460f, 16f));
            reloadBar.gameObject.SetActive(false);

            BuildFireButton(content);

            Button reload = UiFactory.CreateButton(content, "hud_reload", () =>
            {
                if (player != null)
                {
                    player.Weapon.Reload();
                }
            }, UiTheme.Orange, 130f);
            Place(reload, BottomRight, BottomRight, new Vector2(-340f, 80f), new Vector2(220f, 130f));

            Button shield = UiFactory.CreateButton(content, "hud_shield", () =>
            {
                if (player != null)
                {
                    player.Shield.TryActivate();
                }
            }, UiTheme.Cyan, 130f);
            Place(shield, BottomRight, BottomRight, new Vector2(-340f, 230f), new Vector2(220f, 130f));
            shieldLabel = shield.GetComponentInChildren<LocalizedLabel>();
        }

        /// <summary>Connects the HUD to the local player. Subsequent calls are ignored.</summary>
        public void Bind(LocalPlayer localPlayer)
        {
            if (bound || localPlayer == null)
            {
                return;
            }

            bound = true;
            player = localPlayer;

            player.Health.HealthChanged += OnHealthChanged;
            player.Weapon.ReloadStarted += OnReloadStarted;
            GameEvents.ScoreChanged += OnScoreChanged;
            GameEvents.WaveChanged += OnWaveChanged;
            GameEvents.TimeRemainingChanged += OnTimeChanged;
            GameEvents.AmmoChanged += OnAmmoChanged;
            GameEvents.ToastRequested += ShowToast;

            OnHealthChanged(player.Health.Current, player.Health.Max);
        }

        /// <summary>Shows the wave counter only in survival mode.</summary>
        public void SetMode(GameMode mode)
        {
            waveLabel.gameObject.SetActive(mode == GameMode.SoloSurvival);
        }

        /// <summary>Flashes the screen red (the player took damage).</summary>
        public void FlashDamage()
        {
            damageUntil = Time.unscaledTime + 0.35f;
        }

        /// <summary>Flashes the crosshair (green = hit, red = destroyed).</summary>
        public void FlashHit(bool destroyed)
        {
            hitUntil = Time.unscaledTime + 0.12f;
            hitColor = destroyed ? UiTheme.Red : UiTheme.Green;
        }

        private void OnDestroy()
        {
            if (!bound)
            {
                return;
            }

            if (player != null)
            {
                if (player.Health != null)
                {
                    player.Health.HealthChanged -= OnHealthChanged;
                }

                if (player.Weapon != null)
                {
                    player.Weapon.ReloadStarted -= OnReloadStarted;
                }
            }

            GameEvents.ScoreChanged -= OnScoreChanged;
            GameEvents.WaveChanged -= OnWaveChanged;
            GameEvents.TimeRemainingChanged -= OnTimeChanged;
            GameEvents.AmmoChanged -= OnAmmoChanged;
            GameEvents.ToastRequested -= ShowToast;
        }

        private void Update()
        {
            float now = Time.unscaledTime;

            if (toastLabel.gameObject.activeSelf && now >= toastEnd)
            {
                toastLabel.gameObject.SetActive(false);
            }

            float alpha = now < damageUntil ? Mathf.Clamp01((damageUntil - now) / 0.35f) * 0.35f : 0f;
            if (!Mathf.Approximately(alpha, lastFlashAlpha))
            {
                lastFlashAlpha = alpha;
                damageFlash.color = new Color(1f, 0f, 0f, alpha);
            }

            bool hitNow = now < hitUntil;
            if (hitNow != crossIsHit)
            {
                crossIsHit = hitNow;
                Color color = hitNow ? hitColor : Color.white;
                crossHorizontal.color = color;
                crossVertical.color = color;
            }

            if (player == null)
            {
                return;
            }

            bool reloading = player.Weapon.IsReloading;
            if (reloadBar.gameObject.activeSelf != reloading)
            {
                reloadBar.gameObject.SetActive(reloading);
            }

            if (reloading)
            {
                reloadBar.SetValue(player.Weapon.ReloadProgress);
            }

            int cooldown = Mathf.CeilToInt(player.Shield.CooldownRemaining);
            if (cooldown != lastShieldSecond)
            {
                lastShieldSecond = cooldown;
                if (cooldown <= 0)
                {
                    shieldLabel.SetKey("hud_shield");
                }
                else
                {
                    shieldLabel.SetText(cooldown.ToString());
                }
            }
        }

        private void BuildFireButton(RectTransform content)
        {
            RectTransform fire = UiFactory.CreateRect("FireButton", content);
            Image image = fire.gameObject.AddComponent<Image>();
            image.color = new Color(1f, 0.25f, 0.3f, 0.35f);
            UiFactory.AddNeonBorder(fire.gameObject, UiTheme.Red);
            Place(fire, BottomRight, BottomRight, new Vector2(-40f, 80f), new Vector2(270f, 270f));

            LocalizedLabel label = UiFactory.CreateLabel(fire, "hud_fire", UiTheme.FontHeader, UiTheme.TextPrimary, false);
            UiFactory.Stretch(label.GetComponent<RectTransform>());

            EventTrigger trigger = fire.gameObject.AddComponent<EventTrigger>();
            AddTrigger(trigger, EventTriggerType.PointerDown, OnFireDown);
            AddTrigger(trigger, EventTriggerType.PointerUp, OnFireUp);
            AddTrigger(trigger, EventTriggerType.PointerExit, OnFireUp);
        }

        private static void AddTrigger(EventTrigger trigger, EventTriggerType type, Action action)
        {
            EventTrigger.Entry entry = new EventTrigger.Entry();
            entry.eventID = type;
            entry.callback.AddListener(data => action());
            trigger.triggers.Add(entry);
        }

        private void OnFireDown()
        {
            if (player != null)
            {
                player.Weapon.PressFire();
            }
        }

        private void OnFireUp()
        {
            if (player != null)
            {
                player.Weapon.ReleaseFire();
            }
        }

        private void OnHealthChanged(float current, float max)
        {
            float fraction = max > 0f ? Mathf.Clamp01(current / max) : 0f;
            healthBar.SetValue(fraction);
            healthBar.SetColor(fraction > 0.5f ? UiTheme.Green : (fraction > 0.25f ? UiTheme.Orange : UiTheme.Red));
            healthLabel.SetKey("hud_health_fmt", Mathf.CeilToInt(current));
        }

        private void OnReloadStarted()
        {
            ammoLabel.SetKey("hud_reloading");
        }

        private void OnScoreChanged(int score)
        {
            scoreLabel.SetKey("hud_score_fmt", score);
        }

        private void OnWaveChanged(int wave)
        {
            waveLabel.SetKey("hud_wave_fmt", wave);
        }

        private void OnTimeChanged(float seconds)
        {
            int total = Mathf.Max(0, Mathf.RoundToInt(seconds));
            timeLabel.SetKey("hud_time_fmt", (total / 60) + ":" + (total % 60).ToString("00"));
        }

        private void OnAmmoChanged(int current, int magazine)
        {
            ammoLabel.SetKey("hud_ammo_fmt", current, magazine);
        }

        private void ShowToast(string message)
        {
            toastLabel.SetText(message);
            toastLabel.gameObject.SetActive(true);
            toastEnd = Time.unscaledTime + 2f;
        }

        private static void Place(Component target, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
        {
            RectTransform rect = target.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }
    }
}
