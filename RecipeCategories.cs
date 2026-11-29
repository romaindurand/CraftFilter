using System;
using System.Collections.Generic;
using ItemType = ItemDrop.ItemData.ItemType;
using Skill = Skills.SkillType;

namespace CraftFilter
{
    internal enum PresetStation
    {
        None,
        Food,
        Equipment
    }

    internal static class RecipeCategories
    {
        public static PresetStation GetStation(CraftingStation station)
        {
            switch (station ? station.m_name : null)
            {
                case "$piece_meadcauldron":
                case "$piece_cauldron":
                case "$piece_preptable":
                    return PresetStation.Food;
                case "$piece_workbench":
                case "$piece_forge":
                case "$piece_blackforge":
                case "$piece_magetable":
                    return PresetStation.Equipment;
                default:
                    return PresetStation.None;
            }
        }

        public static HashSet<string> GetTags(Recipe recipe, PresetStation station)
        {
            var tags = new HashSet<string>(StringComparer.Ordinal);
            if (!recipe || !recipe.m_item)
            {
                return tags;
            }

            string biome = RecipeBiomes.GetBiome(recipe);
            if (biome != null)
            {
                tags.Add(biome);
            }

            if (station == PresetStation.Food)
            {
                AddFoodTags(recipe.m_item, tags);
            }
            else
            {
                AddEquipmentTags(recipe.m_item, tags);
            }

            return tags;
        }

        private static void AddFoodTags(ItemDrop item, HashSet<string> tags)
        {
            if (item.name.StartsWith("FishingBait", StringComparison.OrdinalIgnoreCase))
            {
                tags.Add("Bait");
                return;
            }

            ItemDrop result = GetConsumable(item);
            var food = result.m_itemData.m_shared;
            FoodPreset effect = FoodPresets.FromFood(food.m_food, food.m_foodStamina, food.m_foodEitr);
            var status = food.m_consumeStatusEffect;
            if (effect == FoodPreset.None && status is SE_Stats stats)
            {
                effect = FoodPresets.FromEffects(
                    stats.m_healthUpFront > 0f || stats.m_healthOverTime > 0f || stats.m_healthPerTick > 0f || stats.m_healthRegenMultiplier > 1f,
                    stats.m_staminaUpFront > 0f || stats.m_staminaOverTime > 0f || stats.m_staminaRegenMultiplier > 1f,
                    stats.m_eitrUpFront > 0f || stats.m_eitrOverTime > 0f || stats.m_eitrRegenMultiplier > 1f);
            }

            if (effect == FoodPreset.None && status)
            {
                tags.Add("Potions");
            }

            if ((effect & FoodPreset.Stamina) != 0) tags.Add(nameof(FoodPreset.Stamina));
            if ((effect & FoodPreset.Health) != 0) tags.Add(nameof(FoodPreset.Health));
            if ((effect & FoodPreset.Eitr) != 0) tags.Add(nameof(FoodPreset.Eitr));
        }

        private static ItemDrop GetConsumable(ItemDrop item)
        {
            var data = item.m_itemData.m_shared;
            if (data.m_food > 0f || data.m_foodStamina > 0f || data.m_foodEitr > 0f || data.m_consumeStatusEffect)
            {
                return item;
            }

            var scene = ZNetScene.instance;
            if (!scene)
            {
                return item;
            }

            const string materialSuffix = "_Material";
            if (item.name.StartsWith("Feast", StringComparison.Ordinal) && item.name.EndsWith(materialSuffix, StringComparison.Ordinal))
            {
                string feastName = item.name.Substring(0, item.name.Length - materialSuffix.Length);
                var feast = scene.GetPrefab(feastName)?.GetComponent<ItemDrop>();
                if (feast)
                {
                    return feast;
                }
            }

            var fermenter = scene.GetPrefab("fermenter")?.GetComponent<Fermenter>();
            if (fermenter)
            {
                foreach (var conversion in fermenter.m_conversion)
                {
                    if (conversion.m_from && conversion.m_from.name == item.name && conversion.m_to)
                    {
                        return conversion.m_to;
                    }
                }
            }

            var oven = scene.GetPrefab("piece_oven")?.GetComponent<CookingStation>();
            if (oven)
            {
                foreach (var conversion in oven.m_conversion)
                {
                    if (conversion.m_from && conversion.m_from.name == item.name && conversion.m_to)
                    {
                        return conversion.m_to;
                    }
                }
            }

            return item;
        }

        private static void AddEquipmentTags(ItemDrop item, HashSet<string> tags)
        {
            var data = item.m_itemData.m_shared;
            if (item.name.StartsWith("Bomb", StringComparison.OrdinalIgnoreCase)
                || item.name.StartsWith("Tankard", StringComparison.OrdinalIgnoreCase))
            {
                tags.Add("BombsAndMisc");
                return;
            }

            if (item.name == "GrapplingHook" || item.name == "KnifeButcher")
            {
                tags.Add("Tool");
                return;
            }

            switch (data.m_itemType)
            {
                case ItemType.Helmet:
                case ItemType.Chest:
                case ItemType.Legs:
                case ItemType.Hands:
                case ItemType.Shoulder:
                    tags.Add("Armor");
                    tags.Add(data.m_itemType.ToString());
                    return;
                case ItemType.Trinket:
                    tags.Add("Trinket");
                    return;
                case ItemType.Tool:
                case ItemType.Torch:
                    tags.Add("Tool");
                    return;
                case ItemType.OneHandedWeapon:
                case ItemType.TwoHandedWeapon:
                case ItemType.TwoHandedWeaponLeft:
                case ItemType.Attach_Atgeir:
                    if (data.m_skillType == Skill.Pickaxes || data.m_skillType == Skill.Fishing || data.m_skillType == Skill.WoodCutting)
                    {
                        tags.Add("Tool");
                        return;
                    }

                    if (data.m_skillType == Skill.Axes && data.m_damages.m_chop > 0f) tags.Add("Tool");
                    AddWeaponTags(data.m_skillType.ToString(), data.m_damages, tags);
                    return;
                case ItemType.Bow:
                    AddWeaponTags(data.m_skillType == Skill.Crossbows ? "Crossbows" : "Bows", data.m_damages, tags);
                    return;
                case ItemType.Shield:
                    AddWeaponTags("Shield", data.m_damages, tags);
                    return;
                case ItemType.Ammo:
                case ItemType.AmmoNonEquipable:
                    AddWeaponTags("Ammo", data.m_damages, tags);
                    return;
                default:
                    tags.Add("BombsAndMisc");
                    return;
            }
        }

        private static void AddWeaponTags(string type, HitData.DamageTypes damage, HashSet<string> tags)
        {
            tags.Add("Weapons");
            tags.Add(type);
            if (damage.m_blunt > 0f) tags.Add("Blunt");
            if (damage.m_slash > 0f) tags.Add("Slash");
            if (damage.m_pierce > 0f) tags.Add("Pierce");
            if (damage.m_fire > 0f) tags.Add("Fire");
            if (damage.m_frost > 0f) tags.Add("Frost");
            if (damage.m_lightning > 0f) tags.Add("Lightning");
            if (damage.m_poison > 0f) tags.Add("Poison");
            if (damage.m_spirit > 0f) tags.Add("Spirit");
        }
    }
}
