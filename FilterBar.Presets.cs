using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CraftFilter
{
    internal sealed partial class FilterBar
    {
        private sealed class PresetMenu
        {
            public const float RowHeight = 24f;
            private const int MaxVisibleRows = 8;
            private static readonly Color32 LabelColor = new Color32(241, 232, 215, 255);
            private static readonly Color32 NavigationColor = new Color32(199, 179, 154, 255);
            private static readonly Color32 SelectedColor = new Color32(255, 195, 99, 255);

            private readonly RectTransform control;
            private readonly TMP_Text caption;
            private readonly TMP_Text fontSource;
            private readonly ScrollRect recipeScroll;
            private readonly Action<string> onChanged;
            private readonly string allRecipes;
            private readonly string back;

            private IReadOnlyList<PresetOption> options = Array.Empty<PresetOption>();
            private string selectedId;
            private RectTransform overlay;
            private RectTransform page;

            public PresetMenu(RectTransform header, TMP_Text fontSource, Image background, ScrollRect recipeScroll,
                bool isFrench, Action<string> onChanged)
            {
                this.fontSource = fontSource;
                this.recipeScroll = recipeScroll;
                this.onChanged = onChanged;
                allRecipes = isFrench ? "Toutes les recettes" : "All recipes";
                back = isFrench ? "Retour" : "Back";

                control = CreateRect("Presets", header);
                control.gameObject.SetActive(false);
                PlaceBelow(control, Gap, RowHeight);
                var image = control.gameObject.AddComponent<Image>();
                image.sprite = background.sprite;
                image.type = background.type;
                image.pixelsPerUnitMultiplier = background.pixelsPerUnitMultiplier;
                image.color = background.color;
                caption = AddButton(control, allRecipes, IconShape.ChevronDown, false, Open);
            }

            public void SetOptions(IReadOnlyList<PresetOption> updated, string selection)
            {
                if (selectedId == selection && HasSameOptions(updated))
                {
                    return;
                }

                Close();
                options = updated.ToArray();
                selectedId = selection;
                var selected = options.FirstOrDefault(option => option.Id == selectedId);
                caption.text = selected?.Label ?? allRecipes;
                var button = control.GetComponent<Button>();
                var colors = button.colors;
                colors.normalColor = selected == null ? LabelColor : SelectedColor;
                button.colors = colors;
                control.gameObject.SetActive(options.Count > 0);
            }

            private bool HasSameOptions(IReadOnlyList<PresetOption> updated)
            {
                if (options.Count != updated.Count)
                {
                    return false;
                }

                for (int i = 0; i < options.Count; i++)
                {
                    var existing = options[i];
                    var next = updated[i];
                    if (existing.Id != next.Id || existing.Label != next.Label || existing.Group != next.Group)
                    {
                        return false;
                    }
                }

                return true;
            }

            private void Open()
            {
                if (overlay)
                {
                    Close();
                    return;
                }

                var canvas = control.GetComponentInParent<Canvas>();
                if (!canvas || !(canvas.rootCanvas.transform is RectTransform screen))
                {
                    return;
                }

                var sortingCanvas = canvas.overrideSorting ? canvas : canvas.rootCanvas;
                overlay = CreateRect("Preset overlay", control);
                Inset(overlay, 0f, 0f, 0f, 0f);
                var overlayCanvas = overlay.gameObject.AddComponent<Canvas>();
                overlayCanvas.overrideSorting = true;
                overlayCanvas.sortingLayerID = sortingCanvas.sortingLayerID;
                overlayCanvas.sortingOrder = sortingCanvas.sortingOrder + 1;
                overlayCanvas.additionalShaderChannels = canvas.additionalShaderChannels;
                overlay.gameObject.AddComponent<GraphicRaycaster>();

                // Keep the popup attached to the row while intercepting clicks elsewhere in the inventory.
                var blocker = CreateRect("Close presets", overlay);
                blocker.anchorMin = overlay.pivot;
                blocker.anchorMax = overlay.pivot;
                blocker.offsetMin = overlay.InverseTransformPoint(screen.TransformPoint(screen.rect.min));
                blocker.offsetMax = overlay.InverseTransformPoint(screen.TransformPoint(screen.rect.max));
                blocker.gameObject.AddComponent<Image>().color = Color.clear;
                var button = blocker.gameObject.AddComponent<Button>();
                button.transition = Selectable.Transition.None;
                button.navigation = new Navigation { mode = Navigation.Mode.None };
                button.onClick.AddListener(Close);

                ShowPage(null);
            }

            public void Close()
            {
                if (overlay)
                {
                    overlay.gameObject.SetActive(false);
                    UnityEngine.Object.Destroy(overlay.gameObject);
                }

                overlay = null;
                page = null;
            }

            private void ShowPage(string group)
            {
                if (page)
                {
                    page.gameObject.SetActive(false);
                    UnityEngine.Object.Destroy(page.gameObject);
                }

                var groups = group == null ? options.GroupBy(option => option.Group).ToArray() : null;
                var choices = group != null ? options.Where(option => option.Group == group).ToArray() : null;
                int rowCount = 1 + (group == null ? groups.Length : choices.Length);
                var content = CreatePage(rowCount);

                if (group == null)
                {
                    AddChoice(content, 0, allRecipes, null, selectedId == null, () => Select(null));
                    for (int i = 0; i < groups.Length; i++)
                    {
                        var category = groups[i];
                        AddChoice(content, i + 1, category.Key, IconShape.ChevronRight, category.Any(option => option.Id == selectedId),
                            () => ShowPage(category.Key));
                    }
                    return;
                }

                AddChoice(content, 0, back, IconShape.ChevronLeft, false, () => ShowPage(null));
                for (int i = 0; i < choices.Length; i++)
                {
                    var option = choices[i];
                    AddChoice(content, i + 1, option.Label, null, option.Id == selectedId, () => Select(option.Id));
                }
            }

            private RectTransform CreatePage(int rowCount)
            {
                bool canScroll = rowCount > MaxVisibleRows;
                page = CreateRect("Preset choices", overlay);
                PlaceBelow(page, 2f, Mathf.Min(rowCount, MaxVisibleRows) * RowHeight + 4f);
                page.gameObject.AddComponent<Image>().color = new Color32(43, 35, 30, 255);

                var viewport = CreateRect("Viewport", page);
                Inset(viewport, 2f, 2f, canScroll ? 11f : 2f, 2f);
                viewport.gameObject.AddComponent<RectMask2D>();
                var content = CreateRect("Choices", viewport);
                content.pivot = new Vector2(0.5f, 1f);
                content.anchorMin = new Vector2(0f, 1f);
                content.anchorMax = Vector2.one;
                content.sizeDelta = new Vector2(0f, rowCount * RowHeight);
                content.anchoredPosition = Vector2.zero;

                var scroll = page.gameObject.AddComponent<ScrollRect>();
                scroll.content = content;
                scroll.viewport = viewport;
                scroll.horizontal = false;
                scroll.vertical = canScroll;
                scroll.movementType = ScrollRect.MovementType.Clamped;
                scroll.scrollSensitivity = recipeScroll.scrollSensitivity;

                if (canScroll)
                {
                    AddScrollbar(scroll);
                }

                return content;
            }

            private void AddScrollbar(ScrollRect scroll)
            {
                var track = CreateRect("Scrollbar", page);
                track.anchorMin = new Vector2(1f, 0f);
                track.anchorMax = Vector2.one;
                track.offsetMin = new Vector2(-9f, 2f);
                track.offsetMax = new Vector2(-2f, -2f);
                track.gameObject.AddComponent<Image>().color = new Color32(58, 46, 39, 255);

                var slidingArea = CreateRect("Sliding area", track);
                Inset(slidingArea, 1f, 1f, 1f, 1f);
                var handle = CreateRect("Handle", slidingArea);
                Inset(handle, 0f, 0f, 0f, 0f);
                var handleImage = handle.gameObject.AddComponent<Image>();
                handleImage.color = new Color32(185, 177, 162, 255);

                var scrollbar = track.gameObject.AddComponent<Scrollbar>();
                scrollbar.targetGraphic = handleImage;
                scrollbar.handleRect = handle;
                scrollbar.direction = Scrollbar.Direction.BottomToTop;
                scrollbar.navigation = new Navigation { mode = Navigation.Mode.None };
                scrollbar.value = 1f;
                scroll.verticalScrollbar = scrollbar;
            }

            private void Select(string id)
            {
                Close();
                if (selectedId != id)
                {
                    onChanged(id);
                }
            }

            private void AddChoice(RectTransform content, int index, string label, IconShape? iconShape, bool selected, Action clicked)
            {
                var row = CreateRect("Choice", content);
                row.anchorMin = new Vector2(0f, 1f);
                row.anchorMax = Vector2.one;
                row.offsetMin = new Vector2(0f, -(index + 1) * RowHeight);
                row.offsetMax = new Vector2(0f, -index * RowHeight);
                row.gameObject.AddComponent<Image>().color = iconShape == IconShape.ChevronLeft
                    ? new Color32(43, 35, 30, 255)
                    : selected ? new Color32(87, 61, 39, 255) : new Color32(58, 46, 39, 255);
                AddButton(row, label, iconShape, selected, clicked);
            }

            private TMP_Text AddButton(RectTransform rect, string label, IconShape? iconShape, bool selected, Action clicked)
            {
                bool isBack = iconShape == IconShape.ChevronLeft;
                var text = CreateText("Label", rect, fontSource, TextAlignmentOptions.MidlineLeft);
                Inset(text.rectTransform, isBack ? 24f : 9f, 0f, iconShape.HasValue && !isBack ? 26f : 9f, 0f);
                text.text = label;
                text.richText = false;
                text.enableAutoSizing = true;
                text.fontSizeMin = text.fontSize * 0.8f;
                text.fontSizeMax = text.fontSize;
                text.overflowMode = TextOverflowModes.Ellipsis;
                if (iconShape.HasValue)
                {
                    var arrowRect = CreateRect("Chevron", rect);
                    float edge = isBack ? 0f : 1f;
                    arrowRect.anchorMin = new Vector2(edge, 0f);
                    arrowRect.anchorMax = new Vector2(edge, 1f);
                    arrowRect.offsetMin = new Vector2(isBack ? 4f : -26f, 0f);
                    arrowRect.offsetMax = new Vector2(isBack ? 24f : -4f, 0f);
                    var arrow = arrowRect.gameObject.AddComponent<ControlIcon>();
                    arrow.SetShape(iconShape.Value);
                    arrow.color = NavigationColor;
                    arrow.raycastTarget = false;
                }

                var button = rect.gameObject.AddComponent<Button>();
                button.targetGraphic = text;
                button.navigation = new Navigation { mode = Navigation.Mode.None };
                var colors = button.colors;
                colors.normalColor = isBack ? NavigationColor : selected ? SelectedColor : LabelColor;
                colors.highlightedColor = SelectedColor;
                colors.pressedColor = new Color32(224, 149, 61, 255);
                button.colors = colors;
                button.onClick.AddListener(clicked.Invoke);
                return text;
            }

            private static void PlaceBelow(RectTransform rect, float top, float height)
            {
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = new Vector2(1f, 0f);
                rect.offsetMin = new Vector2(0f, -top - height);
                rect.offsetMax = new Vector2(0f, -top);
            }
        }
    }
}
