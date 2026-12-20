using System;
using System.Collections.Generic;

namespace RealityStrike.Settings
{
    /// <summary>
    /// Arabic/English string table. Index 0 = English, index 1 = Arabic.
    /// NOTE: TextMeshPro needs Arabic shaping and RTL handling for correct display;
    /// that is added with the UI layer.
    /// </summary>
    public static class Localization
    {
        private static readonly Dictionary<string, string[]> Table = new Dictionary<string, string[]>(128)
        {
            { "app_title", new[] { "RealityStrikeAR", "RealityStrikeAR" } },

            { "menu_play", new[] { "Play", "ابدأ اللعب" } },
            { "menu_settings", new[] { "Settings", "الإعدادات" } },
            { "menu_update", new[] { "Update Game", "تحديث اللعبة" } },
            { "menu_quit", new[] { "Quit", "خروج" } },

            { "mode_select_title", new[] { "Select Mode", "اختر الوضع" } },
            { "mode_practice", new[] { "AR Practice", "تدريب AR" } },
            { "mode_survival", new[] { "Solo Survival", "البقاء الفردي" } },
            { "mode_multiplayer", new[] { "Multiplayer", "اللعب الجماعي" } },

            { "common_back", new[] { "Back", "رجوع" } },
            { "common_start", new[] { "Start", "ابدأ" } },
            { "common_restart", new[] { "Restart", "إعادة" } },
            { "common_resume", new[] { "Resume", "استئناف" } },
            { "common_pause", new[] { "Pause", "إيقاف مؤقت" } },
            { "common_ok", new[] { "OK", "حسناً" } },
            { "common_cancel", new[] { "Cancel", "إلغاء" } },

            { "hud_score", new[] { "Score", "النقاط" } },
            { "hud_time", new[] { "Time", "الوقت" } },
            { "hud_wave", new[] { "Wave", "الموجة" } },
            { "hud_health", new[] { "Health", "الصحة" } },
            { "hud_ammo", new[] { "Ammo", "الذخيرة" } },
            { "hud_reloading", new[] { "Reloading...", "جارٍ إعادة التعبئة..." } },
            { "hud_shield", new[] { "Shield", "الدرع" } },

            { "gameover_title", new[] { "Game Over", "انتهت اللعبة" } },
            { "gameover_replay", new[] { "Play Again", "العب مرة أخرى" } },
            { "gameover_menu", new[] { "Main Menu", "القائمة الرئيسية" } },

            { "ar_scanning", new[] { "Move your phone slowly to scan the floor", "حرّك الهاتف ببطء لمسح الأرض" } },
            { "ar_tap_to_place", new[] { "Tap to place the arena", "اضغط لوضع الساحة" } },
            { "ar_unsupported", new[] { "This device does not support ARCore", "هذا الجهاز لا يدعم ARCore" } },
            { "ar_permission", new[] { "Camera permission is required for AR", "إذن الكاميرا مطلوب لتشغيل AR" } },
            { "ar_permission_grant", new[] { "Grant Permission", "منح الإذن" } },

            { "mp_host", new[] { "Host Game", "استضافة لعبة" } },
            { "mp_join", new[] { "Join Game", "الانضمام للعبة" } },
            { "mp_ip", new[] { "Host IP address", "عنوان IP للمضيف" } },
            { "mp_connect", new[] { "Connect", "اتصال" } },
            { "mp_waiting", new[] { "Waiting for players...", "في انتظار اللاعبين..." } },

            { "settings_title", new[] { "Settings", "الإعدادات" } },
            { "settings_language", new[] { "Language", "اللغة" } },
            { "settings_master_volume", new[] { "Master Volume", "مستوى الصوت الكلي" } },
            { "settings_sfx_volume", new[] { "Effects Volume", "مستوى المؤثرات" } },
            { "settings_music_volume", new[] { "Music Volume", "مستوى الموسيقى" } },
            { "settings_vibration", new[] { "Vibration", "الاهتزاز" } },
            { "settings_quality", new[] { "Graphics Quality", "جودة الرسومات" } },
            { "quality_low", new[] { "Low", "منخفضة" } },
            { "quality_medium", new[] { "Medium", "متوسطة" } },
            { "quality_high", new[] { "High", "عالية" } },

            { "update_checking", new[] { "Checking for updates...", "جارٍ التحقق من التحديثات..." } },
            { "update_latest", new[] { "Your game is up to date", "لعبتك محدثة" } },
            { "update_available", new[] { "Update available", "يتوفر تحديث" } },
            { "update_download", new[] { "Download Update", "تنزيل التحديث" } },
            { "update_downloading", new[] { "Downloading...", "جارٍ التنزيل..." } },
            { "update_install", new[] { "Install", "تثبيت" } },
            { "update_failed", new[] { "Update check failed", "فشل التحقق من التحديث" } },

            { "app_tagline", new[] { "AR Laser Tag", "ليزر تاغ بالواقع المعزز" } },
            { "lang_en", new[] { "English", "English" } },
            { "lang_ar", new[] { "Arabic", "العربية" } },
            { "menu_level_fmt", new[] { "Level {0}", "المستوى {0}" } },
            { "mode_practice_desc", new[] { "Shoot targets before time runs out", "أصب الأهداف قبل انتهاء الوقت" } },
            { "mode_survival_desc", new[] { "Survive endless waves of drones", "اصمد أمام موجات لا تنتهي من الدرونز" } },
            { "weapon_select_title", new[] { "Choose Weapon", "اختر السلاح" } },
            { "stat_line", new[] { "Damage {0} | Rate {1}/s | Range {2}m | Ammo {3}", "الضرر {0} | المعدل {1}/ث | المدى {2}م | الذخيرة {3}" } },
            { "cosmetic_title", new[] { "Beam Colour", "لون الشعاع" } },
            { "cosmetic_locked", new[] { "Next colour unlocks at level {0}", "اللون التالي يفتح عند المستوى {0}" } },
            { "setup_title", new[] { "AR Setup", "إعداد الواقع المعزز" } },
            { "setup_checking", new[] { "Checking camera and AR support...", "جارٍ فحص الكاميرا ودعم AR..." } },
            { "setup_needs_install", new[] { "Google Play Services for AR must be installed", "يجب تثبيت خدمات Google Play للواقع المعزز" } },
            { "setup_retry", new[] { "Try Again", "حاول مرة أخرى" } },
            { "placement_ready", new[] { "Surface found. Press Place Arena", "تم العثور على سطح. اضغط وضع الساحة" } },
            { "placement_confirm", new[] { "Place Arena", "وضع الساحة" } },
            { "hud_score_fmt", new[] { "Score {0}", "النقاط {0}" } },
            { "hud_time_fmt", new[] { "Time {0}", "الوقت {0}" } },
            { "hud_wave_fmt", new[] { "Wave {0}", "الموجة {0}" } },
            { "hud_health_fmt", new[] { "Health {0}", "الصحة {0}" } },
            { "hud_ammo_fmt", new[] { "Ammo {0}/{1}", "الذخيرة {0}/{1}" } },
            { "hud_fire", new[] { "FIRE", "أطلق" } },
            { "hud_reload", new[] { "Reload", "تعبئة" } },
            { "pause_title", new[] { "Paused", "متوقف مؤقتاً" } },
            { "go_score", new[] { "Score: {0}", "النقاط: {0}" } },
            { "go_hits", new[] { "Targets destroyed: {0}", "الأهداف المدمرة: {0}" } },
            { "go_wave_kills", new[] { "Wave {0} | Drones destroyed: {1}", "الموجة {0} | الدرونز المدمرة: {1}" } },
            { "go_time", new[] { "Survived: {0}", "مدة البقاء: {0}" } },
            { "go_xp", new[] { "+{0} XP | Level {1}", "+{0} خبرة | المستوى {1}" } },
            { "go_levelup", new[] { "Level Up!", "ترقية مستوى!" } },
            { "go_best", new[] { "New best score!", "رقم قياسي جديد!" } },
            { "go_achievements", new[] { "Achievements unlocked", "إنجازات جديدة" } },
        };

        /// <summary>Raised after the language changes through <see cref="SetLanguage"/>.</summary>
        public static event Action LanguageChanged;

        public static AppLanguage Current
        {
            get { return UserSettings.Language; }
        }

        /// <summary>True when the current language is written right-to-left.</summary>
        public static bool IsRtl
        {
            get { return Current == AppLanguage.Arabic; }
        }

        /// <summary>Returns the localized string, or the key itself if missing.</summary>
        public static string Get(string key)
        {
            string[] values;
            if (string.IsNullOrEmpty(key) || !Table.TryGetValue(key, out values))
            {
                return key ?? string.Empty;
            }

            int index = (int)Current;
            return index < values.Length ? values[index] : values[0];
        }

        /// <summary>Returns a localized string formatted with the given arguments.</summary>
        public static string Format(string key, params object[] args)
        {
            return string.Format(Get(key), args);
        }

        /// <summary>Changes and persists the language, then notifies listeners.</summary>
        public static void SetLanguage(AppLanguage language)
        {
            UserSettings.Language = language;
            LanguageChanged?.Invoke();
        }
    }
}
