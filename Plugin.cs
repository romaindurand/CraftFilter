using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using HarmonyLib;

namespace CraftFilter
{
    [BepInPlugin(Guid, "CraftFilter", Version)]
    public sealed class Plugin : BaseUnityPlugin
    {
        private const string Guid = "fr.romain.valheim.craftfilter";
        private const string Version = "1.1.2";

        private static Plugin instance;
        private Harmony harmony;
        private MethodInfo updateCraftingPanel;
        private InventoryGui inventory;
        private FilterBar bar;
        private RecipeSearch search;
        private CraftingStation presetStation;
        private string selectedPreset;
        private readonly Dictionary<Recipe, HashSet<string>> recipeTags = new Dictionary<Recipe, HashSet<string>>();

        private void Awake()
        {
            updateCraftingPanel = AccessTools.Method(typeof(InventoryGui), "UpdateCraftingPanel", new[] { typeof(bool) });
            if (updateCraftingPanel == null)
            {
                Logger.LogError("CraftFilter: InventoryGui.UpdateCraftingPanel introuvable.");
                return;
            }

            instance = this;
            harmony = new Harmony(Guid);
            harmony.PatchAll(typeof(Plugin).Assembly);
            Logger.LogInfo($"CraftFilter {Version} chargé.");
        }

        private void OnDestroy()
        {
            harmony?.UnpatchSelf();
            bar?.Remove();
            instance = null;
        }

        private void Attach(InventoryGui gui)
        {
            if (inventory == gui)
            {
                return;
            }

            bar?.Remove();
            search = default;
            selectedPreset = null;
            presetStation = null;
            recipeTags.Clear();
            inventory = gui;
            bar = FilterBar.Create(gui, OnSearchChanged, OnPresetChanged);
            if (bar == null)
            {
                Logger.LogWarning("CraftFilter: liste de recettes introuvable.");
            }
        }

        private void OnSearchChanged(string text)
        {
            search = new RecipeSearch(text);
            RefreshRecipes();
        }

        private void OnPresetChanged(string id)
        {
            selectedPreset = id;
            RefreshRecipes();
        }

        private void RefreshRecipes()
        {
            if (bar != null && inventory && Player.m_localPlayer)
            {
                bar.ResetScroll();
                updateCraftingPanel.Invoke(inventory, new object[] { true });
            }
        }

        private void UpdatePresets(List<Recipe> recipes, ref float recipeListBaseSize)
        {
            var player = Player.m_localPlayer;
            var station = player ? player.GetCurrentCraftingStation() : null;
            if (presetStation != station)
            {
                presetStation = station;
                selectedPreset = null;
                recipeTags.Clear();
            }

            float previousHeight = bar.PresetReservedHeight;
            PresetStation family = RecipeCategories.GetStation(station);
            if (family == PresetStation.None)
            {
                selectedPreset = null;
                bar.SetPresets(Array.Empty<PresetOption>(), null);
            }
            else
            {
                bool crafting = inventory.InCraftTab();
                var upgradableNames = new HashSet<string>(StringComparer.Ordinal);
                if (!crafting)
                {
                    foreach (var item in player.GetInventory().GetAllItems())
                    {
                        if (item.m_quality < item.m_shared.m_maxQuality)
                        {
                            upgradableNames.Add(item.m_shared.m_name);
                        }
                    }
                }

                var availableTags = new HashSet<string>(StringComparer.Ordinal);
                foreach (var recipe in recipes)
                {
                    if (!recipe || !recipe.m_item || (crafting ? recipe.m_noCraftOnlyUpgrade
                        : !upgradableNames.Contains(recipe.m_item.m_itemData.m_shared.m_name)))
                    {
                        continue;
                    }

                    if (!recipeTags.TryGetValue(recipe, out var tags))
                    {
                        tags = RecipeCategories.GetTags(recipe, family);
                        recipeTags.Add(recipe, tags);
                    }

                    availableTags.UnionWith(tags);
                }

                if (selectedPreset != null && !availableTags.Contains(selectedPreset))
                {
                    selectedPreset = null;
                }

                bool french = Localization.instance.GetSelectedLanguage() == "French";
                bar.SetPresets(PresetCatalog.GetOptions(family, availableTags, french), selectedPreset);
            }

            recipeListBaseSize += previousHeight - bar.PresetReservedHeight;
        }

        [HarmonyPatch(typeof(InventoryGui), "Awake")]
        private static class InitializeInventory
        {
            // The game measures minimum recipe content height in Awake.
            private static void Prefix(InventoryGui __instance) => instance.Attach(__instance);
        }

        [HarmonyPatch(typeof(InventoryGui), nameof(InventoryGui.Hide))]
        private static class HideInventory
        {
            private static void Postfix(InventoryGui __instance)
            {
                if (instance.inventory == __instance)
                {
                    instance.bar?.Reset();
                    instance.search = default;
                    instance.selectedPreset = null;
                }
            }
        }

        [HarmonyPatch(typeof(InventoryGui), "UpdateRecipeList")]
        private static class PreparePresets
        {
            private static void Prefix(InventoryGui __instance, List<Recipe> __0, ref float ___m_recipeListBaseSize)
            {
                if (instance.inventory == __instance && instance.bar != null)
                {
                    instance.UpdatePresets(__0, ref ___m_recipeListBaseSize);
                }
            }
        }

        [HarmonyPatch(typeof(InventoryGui), "AddRecipeToList")]
        private static class AddRecipe
        {
            private static bool Prefix(InventoryGui __instance, Recipe __1)
            {
                if (instance.inventory != __instance)
                {
                    return true;
                }

                string preset = instance.selectedPreset;
                if (preset != null && (!instance.recipeTags.TryGetValue(__1, out var tags) || !tags.Contains(preset)))
                {
                    return false;
                }

                if (instance.search.IsEmpty)
                {
                    return true;
                }

                string name = Localization.instance.Localize(__1.m_item.m_itemData.m_shared.m_name);
                return instance.search.Matches(name);
            }
        }

        [HarmonyPatch(typeof(PlayerController), "TakeInput")]
        private static class PlayerControls
        {
            private static bool Prefix(ref bool __result)
            {
                if (instance.bar?.IsFocused == true)
                {
                    __result = false;
                    return false;
                }

                return true;
            }
        }

        [HarmonyPatch(typeof(ZInput), nameof(ZInput.GetButtonDown))]
        private static class InventoryShortcuts
        {
            private static bool Prefix(string __0, ref bool __result)
            {
                // Inventory and Use can close the crafting menu. Let the input field handle those keys while typing.
                if ((__0 == "Inventory" || __0 == "Use") && instance.bar?.IsFocused == true)
                {
                    __result = false;
                    return false;
                }

                return true;
            }
        }
    }
}
