using System;
using CraftFilter;

Check("Pierre", "", true);
Check("Pierre", "   ", true);
Check("Hache en pierre", "  EN PIERRE  ", true);
Check("Épée de bronze", "ÉPÉE", true);
Check("Hache en pierre", "hache pierre", false);
Check("Hache en pierre", "pioche", false);

Console.WriteLine("Les 6 cas de recherche passent.");

static void Check(string name, string input, bool expected)
{
    bool actual = new RecipeSearch(input).Matches(name);
    if (actual != expected)
    {
        throw new InvalidOperationException($"{name} / {input} : attendu {expected}, obtenu {actual}");
    }
}
