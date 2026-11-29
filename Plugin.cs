using System.Reflection;
using BepInEx;
using HarmonyLib;

namespace CraftFilter
{
    [BepInPlugin(Guid, "CraftFilter", Version)]
    public sealed class Plugin : BaseUnityPlugin
    {
        private const string Guid = "fr.romain.valheim.craftfilter";
        private const string Version = "1.0.1";

        private static Plugin instance;
        private Harmony harmony;
        private MethodInfo updateCraftingPanel;
        private InventoryGui inventory;
        private FilterBar bar;
        private RecipeSearch search;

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
            inventory = gui;
            bar = FilterBar.Create(gui, RefreshRecipes);
            if (bar == null)
            {
                Logger.LogWarning("CraftFilter: liste de recettes introuvable.");
            }
        }

        private void RefreshRecipes(string text)
        {
            search = new RecipeSearch(text);
            if (inventory && Player.m_localPlayer)
            {
                bar.ResetScroll();
                updateCraftingPanel.Invoke(inventory, new object[] { true });
            }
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
                }
            }
        }

        [HarmonyPatch(typeof(InventoryGui), "AddRecipeToList")]
        private static class AddRecipe
        {
            private static bool Prefix(InventoryGui __instance, Recipe __1)
            {
                if (instance.inventory != __instance || instance.search.IsEmpty)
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
