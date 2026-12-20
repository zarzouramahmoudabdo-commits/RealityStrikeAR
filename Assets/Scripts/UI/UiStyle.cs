using UnityEngine;
using UnityEngine.UI;

namespace RealityStrike.UI
{
    /// <summary>Small shared styling helpers.</summary>
    public static class UiStyle
    {
        public static readonly Color SelectedFill = new Color(0.12f, 0.30f, 0.40f, 1f);

        /// <summary>Highlights a button as selected or normal.</summary>
        public static void SetSelected(Button button, bool selected)
        {
            if (button == null)
            {
                return;
            }

            Image image = button.GetComponent<Image>();
            if (image != null)
            {
                image.color = selected ? SelectedFill : UiTheme.ButtonFill;
            }
        }
    }
}
