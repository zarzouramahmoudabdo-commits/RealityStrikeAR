using UnityEngine;
using UnityEngine.UI;

namespace RealityStrike.UI
{
    /// <summary>Horizontal progress/health bar. Works without a sprite by resizing the fill with anchors.</summary>
    public sealed class UiBar : MonoBehaviour
    {
        private RectTransform fillRect;
        private Image fillImage;

        /// <summary>Connects the fill objects (called by <see cref="UiFactory"/>).</summary>
        public void Setup(RectTransform fill, Image image)
        {
            fillRect = fill;
            fillImage = image;
        }

        /// <summary>Sets the filled fraction from 0 to 1.</summary>
        public void SetValue(float value)
        {
            if (fillRect != null)
            {
                fillRect.anchorMax = new Vector2(Mathf.Clamp01(value), 1f);
            }
        }

        public void SetColor(Color color)
        {
            if (fillImage != null)
            {
                fillImage.color = color;
            }
        }
    }
}
