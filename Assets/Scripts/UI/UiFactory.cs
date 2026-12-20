using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using RealityStrike.Audio;

namespace RealityStrike.UI
{
    /// <summary>
    /// Builds the interface from code (canvas, layouts, labels, buttons, sliders, toggles, bars),
    /// so no hand-made prefabs or scene wiring are needed. Sizes assume a 1080x1920 reference canvas.
    /// </summary>
    public static class UiFactory
    {
        /// <summary>Creates an EventSystem with the Input System UI module when none exists.</summary>
        public static void EnsureEventSystem()
        {
            if (EventSystem.current != null || UnityEngine.Object.FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            GameObject go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            InputSystemUIInputModule module = go.AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
        }

        /// <summary>Creates a screen-space canvas that scales with the screen size.</summary>
        public static Canvas CreateCanvas(string name, int sortingOrder, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            if (parent != null)
            {
                go.transform.SetParent(parent, false);
            }

            Canvas canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;

            CanvasScaler scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        /// <summary>Creates an empty RectTransform child.</summary>
        public static RectTransform CreateRect(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.localScale = Vector3.one;
            return rect;
        }

        /// <summary>Makes a rect fill its parent completely.</summary>
        public static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        /// <summary>Creates a full-size child that follows the device safe area.</summary>
        public static RectTransform CreateSafeArea(Transform canvasTransform)
        {
            RectTransform rect = CreateRect("SafeArea", canvasTransform);
            Stretch(rect);
            rect.gameObject.AddComponent<SafeAreaFitter>();
            return rect;
        }

        /// <summary>Creates a coloured panel.</summary>
        public static Image CreatePanel(string name, Transform parent, Color color)
        {
            RectTransform rect = CreateRect(name, parent);
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            return image;
        }

        /// <summary>Adds a neon outline to a graphic.</summary>
        public static void AddNeonBorder(GameObject target, Color color)
        {
            Outline outline = target.GetComponent<Outline>();
            if (outline == null)
            {
                outline = target.AddComponent<Outline>();
            }

            outline.effectColor = color;
            outline.effectDistance = new Vector2(3f, -3f);
        }

        /// <summary>Vertical layout container. Children are stretched to its width.</summary>
        public static RectTransform CreateVertical(string name, Transform parent, float spacing, int padding, TextAnchor align)
        {
            RectTransform rect = CreateRect(name, parent);
            VerticalLayoutGroup group = rect.gameObject.AddComponent<VerticalLayoutGroup>();
            group.spacing = spacing;
            group.padding = new RectOffset(padding, padding, padding, padding);
            group.childAlignment = align;
            group.childControlWidth = true;
            group.childControlHeight = true;
            group.childForceExpandWidth = true;
            group.childForceExpandHeight = false;
            return rect;
        }

        /// <summary>Horizontal layout container. Give children flexible width to share space.</summary>
        public static RectTransform CreateHorizontal(string name, Transform parent, float spacing, int padding, TextAnchor align)
        {
            RectTransform rect = CreateRect(name, parent);
            HorizontalLayoutGroup group = rect.gameObject.AddComponent<HorizontalLayoutGroup>();
            group.spacing = spacing;
            group.padding = new RectOffset(padding, padding, padding, padding);
            group.childAlignment = align;
            group.childControlWidth = true;
            group.childControlHeight = true;
            group.childForceExpandWidth = false;
            group.childForceExpandHeight = true;
            return rect;
        }

        /// <summary>Sets layout sizes on an object. Pass -1 for any value that should stay unset.</summary>
        public static LayoutElement SetSize(GameObject target, float preferredWidth, float preferredHeight,
            float flexibleWidth, float flexibleHeight)
        {
            LayoutElement element = target.GetComponent<LayoutElement>();
            if (element == null)
            {
                element = target.AddComponent<LayoutElement>();
            }

            element.preferredWidth = preferredWidth;
            element.preferredHeight = preferredHeight;
            element.flexibleWidth = flexibleWidth;
            element.flexibleHeight = flexibleHeight;
            return element;
        }

        /// <summary>Flexible empty space inside a layout.</summary>
        public static void CreateSpacer(Transform parent, float flexibleHeight)
        {
            RectTransform rect = CreateRect("Spacer", parent);
            SetSize(rect.gameObject, -1f, -1f, -1f, flexibleHeight);
        }

        /// <summary>Creates a localized label. Pass a null key and call SetText later for dynamic text.</summary>
        public static LocalizedLabel CreateLabel(Transform parent, string key, int fontSize, Color color, bool alignStart)
        {
            RectTransform rect = CreateRect("Label", parent);
            Text text = rect.gameObject.AddComponent<Text>();
            text.fontSize = fontSize;
            text.color = color;
            text.raycastTarget = false;
            text.supportRichText = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = Mathf.Max(14, fontSize / 2);
            text.resizeTextMaxSize = fontSize;

            LocalizedLabel label = rect.gameObject.AddComponent<LocalizedLabel>();
            label.Initialize(alignStart);
            if (!string.IsNullOrEmpty(key))
            {
                label.SetKey(key);
            }

            SetSize(rect.gameObject, -1f, fontSize * 1.5f, -1f, -1f);
            return label;
        }

        /// <summary>Creates a large touch-friendly button with a neon border and click sound.</summary>
        public static Button CreateButton(Transform parent, string key, Action onClick, Color accent, float height)
        {
            RectTransform rect = CreateRect("Button_" + key, parent);
            Image background = rect.gameObject.AddComponent<Image>();
            background.color = UiTheme.ButtonFill;
            AddNeonBorder(rect.gameObject, accent);

            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = Color.white;
            colors.pressedColor = new Color(0.65f, 0.9f, 1f, 1f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(1f, 1f, 1f, 0.4f);
            button.colors = colors;

            LocalizedLabel label = CreateLabel(rect, key, UiTheme.FontBody, UiTheme.TextPrimary, false);
            Stretch(label.GetComponent<RectTransform>());
            SetSize(label.gameObject, -1f, -1f, -1f, -1f);

            SetSize(rect.gameObject, -1f, height, -1f, -1f);

            button.onClick.AddListener(() =>
            {
                AudioService.Play(SfxType.Click);
                if (onClick != null)
                {
                    onClick();
                }
            });

            return button;
        }

        /// <summary>Creates a 0..1 slider.</summary>
        public static Slider CreateSlider(Transform parent, float value, Action<float> onChanged, Color accent)
        {
            RectTransform root = CreateRect("Slider", parent);
            SetSize(root.gameObject, -1f, 80f, -1f, -1f);

            RectTransform track = CreateRect("Background", root);
            track.anchorMin = new Vector2(0f, 0.35f);
            track.anchorMax = new Vector2(1f, 0.65f);
            track.offsetMin = Vector2.zero;
            track.offsetMax = Vector2.zero;
            Image trackImage = track.gameObject.AddComponent<Image>();
            trackImage.color = UiTheme.BarBackground;

            RectTransform fillArea = CreateRect("FillArea", root);
            fillArea.anchorMin = new Vector2(0f, 0.35f);
            fillArea.anchorMax = new Vector2(1f, 0.65f);
            fillArea.offsetMin = Vector2.zero;
            fillArea.offsetMax = Vector2.zero;

            RectTransform fill = CreateRect("Fill", fillArea);
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = Vector2.one;
            fill.sizeDelta = Vector2.zero;
            Image fillImage = fill.gameObject.AddComponent<Image>();
            fillImage.color = accent;

            RectTransform handleArea = CreateRect("HandleSlideArea", root);
            Stretch(handleArea);
            handleArea.offsetMin = new Vector2(30f, 0f);
            handleArea.offsetMax = new Vector2(-30f, 0f);

            RectTransform handle = CreateRect("Handle", handleArea);
            handle.anchorMin = new Vector2(0f, 0f);
            handle.anchorMax = new Vector2(0f, 1f);
            handle.sizeDelta = new Vector2(60f, 0f);
            Image handleImage = handle.gameObject.AddComponent<Image>();
            handleImage.color = UiTheme.TextPrimary;

            Slider slider = root.gameObject.AddComponent<Slider>();
            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = handleImage;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = Mathf.Clamp01(value);
            slider.onValueChanged.AddListener(v =>
            {
                if (onChanged != null)
                {
                    onChanged(v);
                }
            });

            return slider;
        }

        /// <summary>Creates a labelled check box row.</summary>
        public static Toggle CreateToggle(Transform parent, string key, bool value, Action<bool> onChanged, Color accent)
        {
            RectTransform root = CreateRect("Toggle_" + key, parent);
            HorizontalLayoutGroup row = root.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.spacing = 24f;
            row.childAlignment = TextAnchor.MiddleCenter;
            row.childControlWidth = true;
            row.childControlHeight = true;
            row.childForceExpandWidth = false;
            row.childForceExpandHeight = false;
            SetSize(root.gameObject, -1f, UiTheme.RowHeight, -1f, -1f);

            RectTransform box = CreateRect("Box", root);
            Image boxImage = box.gameObject.AddComponent<Image>();
            boxImage.color = UiTheme.ButtonFill;
            AddNeonBorder(box.gameObject, accent);
            SetSize(box.gameObject, 90f, 90f, -1f, -1f);

            RectTransform check = CreateRect("Check", box);
            Stretch(check);
            check.offsetMin = new Vector2(16f, 16f);
            check.offsetMax = new Vector2(-16f, -16f);
            Image checkImage = check.gameObject.AddComponent<Image>();
            checkImage.color = accent;

            LocalizedLabel label = CreateLabel(root, key, UiTheme.FontBody, UiTheme.TextPrimary, true);
            SetSize(label.gameObject, -1f, -1f, 1f, -1f);

            Toggle toggle = root.gameObject.AddComponent<Toggle>();
            toggle.targetGraphic = boxImage;
            toggle.graphic = checkImage;
            toggle.isOn = value;
            toggle.onValueChanged.AddListener(isOn =>
            {
                AudioService.Play(SfxType.Click);
                if (onChanged != null)
                {
                    onChanged(isOn);
                }
            });

            return toggle;
        }

        /// <summary>Creates a horizontal bar (health, reload, XP). Starts full.</summary>
        public static UiBar CreateBar(Transform parent, Color fillColor, float height)
        {
            RectTransform root = CreateRect("Bar", parent);
            SetSize(root.gameObject, -1f, height, -1f, -1f);
            Image background = root.gameObject.AddComponent<Image>();
            background.color = UiTheme.BarBackground;
            background.raycastTarget = false;

            RectTransform fill = CreateRect("Fill", root);
            Stretch(fill);
            Image fillImage = fill.gameObject.AddComponent<Image>();
            fillImage.color = fillColor;
            fillImage.raycastTarget = false;

            UiBar bar = root.gameObject.AddComponent<UiBar>();
            bar.Setup(fill, fillImage);
            bar.SetValue(1f);
            return bar;
        }
    }
}
