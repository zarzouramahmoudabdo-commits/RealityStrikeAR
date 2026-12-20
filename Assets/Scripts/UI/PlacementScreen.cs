using System;
using UnityEngine;
using UnityEngine.UI;

namespace RealityStrike.UI
{
    /// <summary>Bottom panel shown over the camera image while the arena is being placed.</summary>
    public sealed class PlacementScreen : UiScreen
    {
        public event Action PlaceRequested;
        public event Action BackRequested;

        private LocalizedLabel hint;
        private Button placeButton;

        protected override bool OpaqueBackground
        {
            get { return false; }
        }

        protected override void Build(RectTransform content)
        {
            RectTransform panel = UiFactory.CreateVertical("Panel", content, UiTheme.Spacing, UiTheme.Padding, TextAnchor.MiddleCenter);
            Image background = panel.gameObject.AddComponent<Image>();
            background.color = UiTheme.Panel;
            panel.anchorMin = new Vector2(0f, 0f);
            panel.anchorMax = new Vector2(1f, 0f);
            panel.pivot = new Vector2(0.5f, 0f);
            panel.anchoredPosition = Vector2.zero;
            panel.sizeDelta = new Vector2(0f, 560f);

            hint = UiFactory.CreateLabel(panel, "ar_scanning", UiTheme.FontBody, UiTheme.TextPrimary, false);
            UiFactory.SetSize(hint.gameObject, -1f, 120f, -1f, -1f);

            placeButton = UiFactory.CreateButton(panel, "placement_confirm", () =>
            {
                if (PlaceRequested != null)
                {
                    PlaceRequested();
                }
            }, UiTheme.Green, 140f);
            placeButton.interactable = false;

            UiFactory.CreateButton(panel, "common_back", () =>
            {
                if (BackRequested != null)
                {
                    BackRequested();
                }
            }, UiTheme.Orange, 140f);
        }

        /// <summary>Updates the hint and enables the place button when a floor surface is found.</summary>
        public void SetSurfaceAvailable(bool available)
        {
            hint.SetKey(available ? "placement_ready" : "ar_scanning");
            placeButton.interactable = available;
        }
    }
}
