using UnityEngine;
using UnityEngine.UI;
using RealityStrike.Settings;

namespace RealityStrike.UI
{
    /// <summary>
    /// Text that follows the interface language. Set a localization key with <see cref="SetKey"/>
    /// or plain text with <see cref="SetText"/>. Arabic is shaped automatically.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LocalizedLabel : MonoBehaviour
    {
        private Text text;
        private string key;
        private string raw;
        private object[] args;
        private bool alignStart;

        /// <summary>The underlying UI Text (created by <see cref="UiFactory"/>).</summary>
        public Text Text
        {
            get
            {
                EnsureText();
                return text;
            }
        }

        /// <summary>When true the text aligns to the start of the reading direction (left in English, right in Arabic).</summary>
        public void Initialize(bool alignToStart)
        {
            alignStart = alignToStart;
            Refresh();
        }

        /// <summary>Shows a localized string, optionally formatted with arguments.</summary>
        public void SetKey(string newKey, params object[] formatArgs)
        {
            key = newKey;
            raw = null;
            args = formatArgs;
            Refresh();
        }

        /// <summary>Shows plain text (still shaped for Arabic when the language is Arabic).</summary>
        public void SetText(string value)
        {
            key = null;
            raw = value;
            args = null;
            Refresh();
        }

        public void SetColor(Color color)
        {
            EnsureText();
            if (text != null)
            {
                text.color = color;
            }
        }

        private void Awake()
        {
            EnsureText();
        }

        private void OnEnable()
        {
            Localization.LanguageChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            Localization.LanguageChanged -= Refresh;
        }

        /// <summary>Re-applies the current language, font and alignment.</summary>
        public void Refresh()
        {
            EnsureText();
            if (text == null)
            {
                return;
            }

            string value = raw ?? string.Empty;
            if (!string.IsNullOrEmpty(key))
            {
                value = (args != null && args.Length > 0) ? Localization.Format(key, args) : Localization.Get(key);
            }

            bool rtl = Localization.IsRtl;
            Font font = UiFonts.Get();
            if (font != null)
            {
                text.font = font;
            }

            text.alignment = alignStart
                ? (rtl ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft)
                : TextAnchor.MiddleCenter;

            string shown = rtl ? ArabicShaper.Shape(value) : value;
            if (text.text != shown)
            {
                text.text = shown;
            }
        }

        private void EnsureText()
        {
            if (text == null)
            {
                text = GetComponent<Text>();
            }
        }
    }
}
