using System.Collections.Generic;

namespace CraftFilter
{
    internal sealed class PresetOption
    {
        public PresetOption(string id, string label, string group)
        {
            Id = id;
            Label = label;
            Group = group;
        }

        public string Id { get; }
        public string Label { get; }
        public string Group { get; }
    }

    internal static class PresetCatalog
    {
        private static readonly (string Id, string English, string French)[] Food =
        {
            (nameof(FoodPreset.Stamina), "Stamina", "Endurance"),
            (nameof(FoodPreset.Health), "Health", "Santé"),
            (nameof(FoodPreset.Eitr), "Eitr", "Eitr"),
            ("Potions", "Potions and resistances", "Potions et résistances"),
            ("Bait", "Bait", "Appâts")
        };

        private static readonly (string Id, string English, string French)[] Weapons =
        {
            ("Weapons", "All weapons", "Toutes les armes"),
            ("Swords", "Swords", "Épées"),
            ("Knives", "Knives", "Couteaux"),
            ("Clubs", "Clubs and hammers", "Masses et marteaux"),
            ("Axes", "Axes", "Haches"),
            ("Polearms", "Polearms", "Armes d’hast"),
            ("Spears", "Spears", "Lances"),
            ("Bows", "Bows", "Arcs"),
            ("Crossbows", "Crossbows", "Arbalètes"),
            ("ElementalMagic", "Elemental magic", "Magie élémentaire"),
            ("BloodMagic", "Blood magic", "Magie du sang"),
            ("Unarmed", "Fist weapons", "Armes de poing"),
            ("Shield", "Shields", "Boucliers"),
            ("Ammo", "Ammunition", "Munitions")
        };

        private static readonly (string Id, string English, string French)[] Damage =
        {
            ("Blunt", "Blunt", "Contondant"),
            ("Slash", "Slash", "Tranchant"),
            ("Pierce", "Pierce", "Perforant"),
            ("Fire", "Fire", "Feu"),
            ("Frost", "Frost", "Gel"),
            ("Lightning", "Lightning", "Foudre"),
            ("Poison", "Poison", "Poison"),
            ("Spirit", "Spirit", "Esprit")
        };

        private static readonly (string Id, string English, string French)[] Armor =
        {
            ("Armor", "All armor", "Toutes les armures"),
            ("Helmet", "Helmets", "Casques"),
            ("Chest", "Chest armor", "Plastrons"),
            ("Legs", "Leg armor", "Jambières"),
            ("Hands", "Gloves", "Gants"),
            ("Shoulder", "Capes", "Capes")
        };

        private static readonly (string Id, string English, string French)[] Other =
        {
            ("BombsAndMisc", "Bombs and misc.", "Bombes et divers"),
            ("Trinket", "Trinkets", "Breloques"),
            ("Tool", "Tools", "Outils")
        };

        private static readonly (string Id, string English, string French)[] Biomes =
        {
            ("Meadows", "Meadows", "Prairies"),
            ("Black Forest", "Black Forest", "Forêt-Noire"),
            ("Swamp", "Swamp", "Marais"),
            ("Mountain", "Mountains", "Montagnes"),
            ("Ocean", "Ocean", "Océan"),
            ("Plains", "Plains", "Plaines"),
            ("Mistlands", "Mistlands", "Brumes"),
            ("Ashlands", "Ashlands", "Terres de cendres"),
            ("Deep North", "Deep North", "Grand Nord")
        };

        public static IReadOnlyList<PresetOption> GetOptions(PresetStation station, HashSet<string> tags, bool french)
        {
            var options = new List<PresetOption>();
            if (station == PresetStation.Equipment)
            {
                Add(Weapons, french ? "Armes" : "Weapons");
                Add(Damage, french ? "Types de dégâts" : "Damage types");
                Add(Armor, french ? "Armures" : "Armor");
                Add(Other, french ? "Autres types" : "Other types");
            }
            else
            {
                Add(Food, french ? "Effets et usages" : "Effects and uses");
            }

            Add(Biomes, "Biomes");
            return options;

            void Add((string Id, string English, string French)[] entries, string group)
            {
                foreach (var entry in entries)
                {
                    if (tags.Contains(entry.Id))
                    {
                        options.Add(new PresetOption(entry.Id, french ? entry.French : entry.English, group));
                    }
                }
            }
        }
    }
}
