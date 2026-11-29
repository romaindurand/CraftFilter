using System;
using System.Collections.Generic;
using GUIFramework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CraftFilter
{
    internal sealed partial class FilterBar
    {
        private const float Height = 28f;
        private const float Gap = 4f;
        private const float ClearWidth = 26f;
        private const float ReservedHeight = Height + 2f * Gap;

        private readonly ScrollRect scroll;
        private readonly RectTransform frame;
        private readonly RectTransform header;
        private readonly TMP_InputField input;
        private readonly PresetMenu presets;

        public bool IsFocused => input && input.isActiveAndEnabled && input.isFocused;
        public float PresetReservedHeight { get; private set; }

        public static FilterBar Create(InventoryGui gui, Action<string> onTextChanged, Action<string> onPresetChanged)
        {
            if (!gui.m_recipeEnsureVisible)
            {
                return null;
            }

            var scroll = gui.m_recipeEnsureVisible.GetComponent<ScrollRect>();
            if (!scroll || !(scroll.transform.parent is RectTransform frame) || !frame.parent)
            {
                return null;
            }

            return new FilterBar(gui, scroll, frame, onTextChanged, onPresetChanged);
        }

        private FilterBar(InventoryGui gui, ScrollRect scroll, RectTransform frame, Action<string> onTextChanged, Action<string> onPresetChanged)
        {
            this.scroll = scroll;
            this.frame = frame;

            header = CreateRect("CraftFilter", frame.parent);
            header.gameObject.SetActive(false);
            header.anchorMin = new Vector2(frame.anchorMin.x, frame.anchorMax.y);
            header.anchorMax = frame.anchorMax;
            float scrollbarWidth = gui.m_recipeListScroll && gui.m_recipeListScroll.transform is RectTransform scrollbar
                ? scrollbar.rect.width : 0f;
            header.offsetMin = new Vector2(frame.offsetMin.x, frame.offsetMax.y - Gap - Height);
            header.offsetMax = new Vector2(frame.offsetMax.x - scrollbarWidth, frame.offsetMax.y - Gap);

            var fontSource = gui.m_recipeElementPrefab.transform.Find("name").GetComponent<TMP_Text>();
            var fieldRect = CreateRect("Filter", header);
            Inset(fieldRect, 0f, 0f, 0f, 0f);
            var fieldBackground = fieldRect.gameObject.AddComponent<Image>();
            fieldBackground.color = new Color32(42, 36, 33, 255);
            var tabBackground = gui.m_tabCraft.image;
            if (tabBackground && tabBackground.sprite)
            {
                fieldBackground.sprite = tabBackground.sprite;
                fieldBackground.type = tabBackground.type;
                fieldBackground.pixelsPerUnitMultiplier = tabBackground.pixelsPerUnitMultiplier;
                fieldBackground.color = new Color32(181, 171, 157, 255);
            }

            var textViewport = CreateRect("Text Area", fieldRect);
            Inset(textViewport, 9f, 1f, ClearWidth + 2f, 1f);
            textViewport.gameObject.AddComponent<RectMask2D>();
            var placeholder = CreateText("Placeholder", textViewport, fontSource, TextAlignmentOptions.MidlineLeft);
            bool isFrench = Localization.instance.GetSelectedLanguage() == "French";
            placeholder.text = isFrench ? "Filtrer" : "Filter";
            placeholder.color = new Color32(185, 177, 162, 255);
            var text = CreateText("Text", textViewport, fontSource, TextAlignmentOptions.MidlineLeft);
            text.color = new Color32(241, 232, 215, 255);

            input = fieldRect.gameObject.AddComponent<GuiInputField>();
            input.targetGraphic = fieldBackground;
            input.textViewport = textViewport;
            input.textComponent = text;
            input.placeholder = placeholder;
            input.lineType = TMP_InputField.LineType.SingleLine;
            input.richText = false;
            input.navigation = new Navigation { mode = Navigation.Mode.None };
            input.onValueChanged.AddListener(onTextChanged.Invoke);

            var clearRect = CreateRect("Clear", fieldRect);
            clearRect.anchorMin = new Vector2(1f, 0f);
            clearRect.anchorMax = Vector2.one;
            clearRect.offsetMin = new Vector2(-ClearWidth, 0f);
            clearRect.offsetMax = Vector2.zero;
            var clearIcon = clearRect.gameObject.AddComponent<ControlIcon>();
            clearIcon.SetShape(IconShape.Close);
            clearIcon.raycastTarget = true;
            var clear = clearRect.gameObject.AddComponent<Button>();
            clear.targetGraphic = clearIcon;
            var clearColors = clear.colors;
            clearColors.normalColor = new Color32(185, 177, 162, 255);
            clearColors.highlightedColor = new Color32(255, 195, 99, 255);
            clearColors.pressedColor = new Color32(224, 149, 61, 255);
            clear.colors = clearColors;
            clear.navigation = new Navigation { mode = Navigation.Mode.None };
            clear.onClick.AddListener(() => input.text = string.Empty);

            presets = new PresetMenu(header, fontSource, fieldBackground, scroll, isFrench, onPresetChanged);
            frame.offsetMax -= new Vector2(0f, ReservedHeight);
            header.gameObject.SetActive(true);
        }

        public void SetPresets(IReadOnlyList<PresetOption> options, string selectedId)
        {
            if (!header || !frame)
            {
                return;
            }

            presets.SetOptions(options, selectedId);
            float height = options.Count == 0 ? 0f : PresetMenu.RowHeight + Gap;
            if (height != PresetReservedHeight)
            {
                frame.offsetMax -= new Vector2(0f, height - PresetReservedHeight);
                PresetReservedHeight = height;
            }
        }

        public void ResetScroll()
        {
            scroll.StopMovement();
            scroll.verticalNormalizedPosition = 1f;
        }

        public void Reset()
        {
            presets.Close();
            if (!input)
            {
                return;
            }

            input.DeactivateInputField();
            input.SetTextWithoutNotify(string.Empty);
        }

        public void Remove()
        {
            if (header)
            {
                header.gameObject.SetActive(false);
                UnityEngine.Object.Destroy(header.gameObject);
            }

            if (frame)
            {
                frame.offsetMax += new Vector2(0f, ReservedHeight + PresetReservedHeight);
            }
        }

        private static RectTransform CreateRect(string name, Transform parent)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.gameObject.layer = parent.gameObject.layer;
            return rect;
        }

        private static void Inset(RectTransform rect, float left, float bottom, float right, float top)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
        }

        private static TextMeshProUGUI CreateText(string name, RectTransform parent, TMP_Text source, TextAlignmentOptions alignment)
        {
            var rect = CreateRect(name, parent);
            Inset(rect, 0f, 0f, 0f, 0f);
            var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = source.font;
            text.fontSharedMaterial = source.fontSharedMaterial;
            text.fontSize = source.fontSize;
            text.alignment = alignment;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.raycastTarget = false;
            return text;
        }
    }
}
