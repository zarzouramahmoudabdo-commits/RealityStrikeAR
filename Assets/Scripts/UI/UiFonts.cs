using UnityEngine;
using RealityStrike.Settings;

namespace RealityStrike.UI
{
    /// <summary>
    /// Supplies the UI font. English uses Unity's built-in font. Arabic uses an installed
    /// operating system font, because the built-in font has no Arabic letters.
    /// If Arabic shows empty boxes on a device, an Arabic font file must be added to the project.
    /// </summary>
    public static class UiFonts
    {
        private static readonly string[] ArabicFontNames =
        {
            "Noto Naskh Arabic",
            "Noto Sans Arabic",
            "Droid Arabic Naskh",
            "Arial",
            "Roboto"
        };

        private static Font latin;
        private static Font arabic;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            latin = null;
            arabic = null;
        }

        /// <summary>Font for the current interface language. May fall back to the Latin font.</summary>
        public static Font Get()
        {
            if (Localization.IsRtl)
            {
                if (arabic == null)
                {
                    arabic = Font.CreateDynamicFontFromOSFont(ArabicFontNames, 32);
                }

                if (arabic != null)
                {
                    return arabic;
                }
            }

            if (latin == null)
            {
                latin = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            return latin;
        }
    }
}
