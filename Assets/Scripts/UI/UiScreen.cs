using UnityEngine;
using UnityEngine.UI;

namespace RealityStrike.UI
{
    /// <summary>
    /// Base class of every full-screen interface page. A screen builds its own widgets in
    /// <see cref="Build"/>, lives inside the safe area and starts hidden.
    /// </summary>
    public abstract class UiScreen : MonoBehaviour
    {
        /// <summary>False for screens drawn over the camera image (HUD, placement).</summary>
        protected virtual bool OpaqueBackground
        {
            get { return true; }
        }

        /// <summary>Creates a hidden screen of type T under the given canvas transform.</summary>
        public static T Create<T>(Transform parent) where T : UiScreen
        {
            RectTransform rect = UiFactory.CreateRect(typeof(T).Name, parent);
            UiFactory.Stretch(rect);
            T screen = rect.gameObject.AddComponent<T>();
            screen.Construct(rect);
            rect.gameObject.SetActive(false);
            return screen;
        }

        /// <summary>Makes the screen visible and refreshes its content.</summary>
        public void Show()
        {
            gameObject.SetActive(true);
            OnShown();
        }

        /// <summary>Hides the screen.</summary>
        public void Hide()
        {
            gameObject.SetActive(false);
        }

        /// <summary>Creates the widgets inside the safe-area rectangle.</summary>
        protected abstract void Build(RectTransform content);

        /// <summary>Called each time the screen is shown.</summary>
        protected virtual void OnShown()
        {
        }

        private void Construct(RectTransform rect)
        {
            if (OpaqueBackground)
            {
                Image background = rect.gameObject.AddComponent<Image>();
                background.color = UiTheme.Background;
            }

            RectTransform safe = UiFactory.CreateSafeArea(rect);
            Build(safe);
        }
    }
}
