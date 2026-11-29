using System;

namespace CraftFilter
{
    [Flags]
    internal enum FoodPreset
    {
        None = 0,
        Health = 1,
        Stamina = 2,
        Eitr = 4
    }

    internal static class FoodPresets
    {
        public static FoodPreset FromFood(float health, float stamina, float eitr)
        {
            float largest = Math.Max(health, Math.Max(stamina, eitr));
            return largest <= 0f ? FoodPreset.None : FromEffects(health == largest, stamina == largest, eitr == largest);
        }

        public static FoodPreset FromEffects(bool health, bool stamina, bool eitr)
        {
            return (health ? FoodPreset.Health : FoodPreset.None)
                | (stamina ? FoodPreset.Stamina : FoodPreset.None)
                | (eitr ? FoodPreset.Eitr : FoodPreset.None);
        }
    }
}
