using System;
using CraftFilter;

Check("Pierre", "", true);
Check("Pierre", "   ", true);
Check("Hache en pierre", "  EN PIERRE  ", true);
Check("Épée de bronze", "ÉPÉE", true);
Check("Hache en pierre", "hache pierre", false);
Check("Hache en pierre", "pioche", false);

CheckFood(14, 40, 0, FoodPreset.Stamina);
CheckFood(23, 23, 0, FoodPreset.Health | FoodPreset.Stamina);
CheckFood(34, 17, 100, FoodPreset.Eitr);
CheckFood(0, 0, 0, FoodPreset.None);
CheckBiome("Recipe_QueensJam", "Black Forest");
CheckBiome("Recipe_UnknownRecipe", null);

Console.WriteLine("Les tests de recherche, de classement des aliments et de progression passent.");

static void Check(string name, string input, bool expected)
{
    bool actual = new RecipeSearch(input).Matches(name);
    if (actual != expected)
    {
        throw new InvalidOperationException($"{name} / {input} : attendu {expected}, obtenu {actual}");
    }
}

static void CheckFood(float health, float stamina, float eitr, FoodPreset expected)
{
    FoodPreset actual = FoodPresets.FromFood(health, stamina, eitr);
    if (actual != expected)
    {
        throw new InvalidOperationException($"Aliment {health}/{stamina}/{eitr} : attendu {expected}, obtenu {actual}");
    }
}

static void CheckBiome(string recipe, string expected)
{
    string actual = RecipeProgression.GetBiome(recipe);
    if (actual != expected)
    {
        throw new InvalidOperationException($"Recette {recipe} : attendu {expected}, obtenu {actual}");
    }
}
