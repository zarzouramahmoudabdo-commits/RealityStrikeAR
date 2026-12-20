using UnityEngine;

namespace RealityStrike.UI
{
    /// <summary>Colours and sizes of the dark sci-fi interface. Sizes are for a 1080x1920 reference canvas.</summary>
    public static class UiTheme
    {
        public static readonly Color Background = new Color(0.03f, 0.05f, 0.08f, 0.94f);
        public static readonly Color Panel = new Color(0.07f, 0.10f, 0.15f, 0.92f);
        public static readonly Color ButtonFill = new Color(0.08f, 0.12f, 0.18f, 0.95f);
        public static readonly Color Transparent = new Color(0f, 0f, 0f, 0f);
        public static readonly Color BarBackground = new Color(0.12f, 0.16f, 0.22f, 0.85f);

        public static readonly Color Cyan = new Color(0.2f, 0.9f, 1f, 1f);
        public static readonly Color Green = new Color(0.3f, 1f, 0.5f, 1f);
        public static readonly Color Magenta = new Color(1f, 0.3f, 0.9f, 1f);
        public static readonly Color Orange = new Color(1f, 0.6f, 0.15f, 1f);
        public static readonly Color Red = new Color(1f, 0.25f, 0.3f, 1f);

        public static readonly Color TextPrimary = new Color(0.92f, 0.98f, 1f, 1f);
        public static readonly Color TextDim = new Color(0.55f, 0.66f, 0.74f, 1f);

        public const float ButtonHeight = 150f;
        public const float RowHeight = 100f;
        public const int FontTitle = 84;
        public const int FontHeader = 56;
        public const int FontBody = 42;
        public const int FontSmall = 32;
        public const int Padding = 40;
        public const float Spacing = 24f;
    }
}
