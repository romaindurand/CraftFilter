namespace CraftFilter
{
    internal static class RecipeBiomes
    {
        public static string GetBiome(Recipe recipe)
        {
            return recipe ? RecipeProgression.GetBiome(recipe.name) : null;
        }
    }
}
