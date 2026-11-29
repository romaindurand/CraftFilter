using System;

namespace CraftFilter
{
    internal readonly struct RecipeSearch
    {
        private readonly string text;

        public RecipeSearch(string input)
        {
            text = input.Trim();
        }

        public bool IsEmpty => string.IsNullOrEmpty(text);

        public bool Matches(string localizedName)
        {
            return IsEmpty || localizedName.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
