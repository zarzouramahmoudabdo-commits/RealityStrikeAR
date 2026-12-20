using System;
using UnityEngine;
using UnityEngine.UI;
using RealityStrike.Audio;
using RealityStrike.Core;
using RealityStrike.Progression;
using RealityStrike.SaveSystem;
using RealityStrike.Weapons;

namespace RealityStrike.UI
{
    /// <summary>Weapon choice with its stats, plus the beam colour (cosmetic) selector.</summary>
    public sealed class WeaponSelectScreen : UiScreen
    {
        private const int WeaponCount = 4;

        public event Action<WeaponType> Confirmed;
        public event Action BackRequested;

        private readonly Button[] weaponButtons = new Button[WeaponCount];
        private readonly LocalizedLabel[] weaponNames = new LocalizedLabel[WeaponCount];
        private Button[] cosmeticButtons;
        private Image[] cosmeticImages;
        private Outline[] cosmeticOutlines;
        private LocalizedLabel statsLabel;
        private LocalizedLabel cosmeticName;
        private LocalizedLabel lockedLabel;
        private WeaponType selected = WeaponType.LaserRifle;

        /// <summary>The weapon currently highlighted.</summary>
        public WeaponType Selected
        {
            get { return selected; }
        }

        protected override void Build(RectTransform content)
        {
            RectTransform column = UiFactory.CreateVertical("Column", content, 16f, UiTheme.Padding, TextAnchor.MiddleCenter);
            UiFactory.Stretch(column);

            UiFactory.CreateLabel(column, "weapon_select_title", UiTheme.FontHeader, UiTheme.Cyan, false);

            for (int i = 0; i < WeaponCount; i++)
            {
                int index = i;
                WeaponData data = WeaponLibrary.Get((WeaponType)i);
                Button button = UiFactory.CreateButton(column, string.Empty, () => Select(index), data.beamColor, 120f);
                weaponButtons[i] = button;
                weaponNames[i] = button.GetComponentInChildren<LocalizedLabel>();
            }

            statsLabel = UiFactory.CreateLabel(column, null, UiTheme.FontSmall, UiTheme.TextDim, false);
            UiFactory.SetSize(statsLabel.gameObject, -1f, 90f, -1f, -1f);

            UiFactory.CreateLabel(column, "cosmetic_title", UiTheme.FontSmall, UiTheme.TextPrimary, true);
            BuildCosmeticRow(column);
            cosmeticName = UiFactory.CreateLabel(column, null, UiTheme.FontSmall, UiTheme.Cyan, false);
            lockedLabel = UiFactory.CreateLabel(column, "cosmetic_locked", UiTheme.FontSmall, UiTheme.TextDim, false);

            UiFactory.CreateSpacer(column, 1f);
            UiFactory.CreateButton(column, "common_start", () =>
            {
                if (Confirmed != null)
                {
                    Confirmed(selected);
                }
            }, UiTheme.Green, 130f);
            UiFactory.CreateButton(column, "common_back", () =>
            {
                if (BackRequested != null)
                {
                    BackRequested();
                }
            }, UiTheme.Orange, 130f);
        }

        protected override void OnShown()
        {
            RefreshWeapons();
            RefreshCosmetics();
        }

        private void BuildCosmeticRow(RectTransform column)
        {
            int count = CosmeticCatalog.All.Length;
            cosmeticButtons = new Button[count];
            cosmeticImages = new Image[count];
            cosmeticOutlines = new Outline[count];

            RectTransform row = UiFactory.CreateHorizontal("CosmeticRow", column, 20f, 0, TextAnchor.MiddleCenter);
            UiFactory.SetSize(row.gameObject, -1f, 110f, -1f, -1f);

            for (int i = 0; i < count; i++)
            {
                string id = CosmeticCatalog.All[i].id;
                RectTransform item = UiFactory.CreateRect("Cosmetic_" + id, row);
                Image image = item.gameObject.AddComponent<Image>();
                Outline outline = item.gameObject.AddComponent<Outline>();
                outline.effectColor = Color.white;
                outline.effectDistance = new Vector2(5f, -5f);

                Button button = item.gameObject.AddComponent<Button>();
                button.targetGraphic = image;
                button.onClick.AddListener(() => ChooseCosmetic(id));
                UiFactory.SetSize(item.gameObject, 110f, 110f, -1f, -1f);

                cosmeticButtons[i] = button;
                cosmeticImages[i] = image;
                cosmeticOutlines[i] = outline;
            }
        }

        private void Select(int index)
        {
            selected = (WeaponType)index;
            RefreshWeapons();
        }

        private void ChooseCosmetic(string id)
        {
            AudioService.Play(SfxType.Click);
            ProgressionManager.SelectCosmetic(id);
            RefreshCosmetics();
        }

        private void RefreshWeapons()
        {
            for (int i = 0; i < WeaponCount; i++)
            {
                WeaponData data = WeaponLibrary.Get((WeaponType)i);
                weaponNames[i].SetText(data.LocalizedName);
                UiStyle.SetSelected(weaponButtons[i], i == (int)selected);
            }

            WeaponData chosen = WeaponLibrary.Get(selected);
            statsLabel.SetKey("stat_line",
                Mathf.RoundToInt(chosen.damage),
                chosen.fireRate.ToString("0.#"),
                Mathf.RoundToInt(chosen.range),
                chosen.magazineSize);
        }

        private void RefreshCosmetics()
        {
            SaveData data = SaveService.Data;
            CosmeticDefinition nextLocked = null;

            for (int i = 0; i < CosmeticCatalog.All.Length; i++)
            {
                CosmeticDefinition definition = CosmeticCatalog.All[i];
                bool unlocked = data.unlockedCosmetics.Contains(definition.id);

                Color color = definition.color;
                color.a = unlocked ? 1f : 0.25f;
                cosmeticImages[i].color = color;
                cosmeticButtons[i].interactable = unlocked;
                cosmeticOutlines[i].enabled = unlocked && definition.id == data.selectedCosmetic;

                if (!unlocked && nextLocked == null)
                {
                    nextLocked = definition;
                }
            }

            cosmeticName.SetText(CosmeticCatalog.Find(data.selectedCosmetic).Name);

            lockedLabel.gameObject.SetActive(nextLocked != null);
            if (nextLocked != null)
            {
                lockedLabel.SetKey("cosmetic_locked", nextLocked.unlockLevel);
            }
        }
    }
}
