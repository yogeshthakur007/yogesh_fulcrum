using RecipeDiscovery.Api.Models;

namespace RecipeDiscovery.Api.Services;

public sealed class InMemoryIngredientNutritionProvider : IIngredientNutritionProvider
{
    private static readonly Dictionary<string, IngredientMacroProfile> Profiles = new(StringComparer.OrdinalIgnoreCase)
    {
        ["chicken"] = new(165, 31.0, 0.0, 3.6, 0.0),
        ["beef"] = new(215, 26.0, 0.0, 12.0, 0.0),
        ["salmon"] = new(208, 20.0, 0.0, 13.0, 0.0),
        ["fish"] = new(145, 22.0, 0.0, 5.5, 0.0),
        ["pork"] = new(210, 25.0, 0.0, 12.0, 0.0),
        ["lamb"] = new(230, 24.0, 0.0, 14.5, 0.0),
        ["prawn"] = new(99, 24.0, 0.2, 0.3, 0.0),
        ["shrimp"] = new(99, 24.0, 0.2, 0.3, 0.0),
        ["egg"] = new(78, 6.3, 0.6, 5.3, 0.0),
        ["tofu"] = new(120, 12.0, 3.0, 7.0, 1.5),
        ["pasta"] = new(185, 6.5, 36.0, 1.2, 2.0),
        ["penne"] = new(185, 6.5, 36.0, 1.2, 2.0),
        ["lasagne"] = new(180, 6.0, 34.0, 1.5, 1.8),
        ["rice"] = new(190, 4.0, 42.0, 0.5, 1.0),
        ["flour"] = new(140, 4.0, 29.0, 0.5, 1.2),
        ["bread"] = new(125, 4.2, 23.0, 1.5, 1.5),
        ["baguette"] = new(130, 4.5, 25.0, 1.2, 1.2),
        ["tortilla"] = new(110, 2.5, 20.0, 2.0, 2.0),
        ["pita"] = new(135, 4.5, 27.0, 0.8, 1.4),
        ["potato"] = new(115, 3.0, 26.0, 0.2, 2.8),
        ["olive oil"] = new(95, 0.0, 0.0, 10.5, 0.0),
        ["butter"] = new(85, 0.1, 0.0, 9.5, 0.0),
        ["coconut milk"] = new(145, 1.5, 3.5, 14.5, 0.5),
        ["cheese"] = new(105, 7.0, 0.8, 8.2, 0.0),
        ["mozzarella"] = new(95, 6.8, 0.7, 7.2, 0.0),
        ["parmigiano"] = new(85, 7.6, 0.7, 5.8, 0.0),
        ["gruyere"] = new(100, 7.2, 0.2, 7.8, 0.0),
        ["yogurt"] = new(65, 5.0, 4.5, 2.8, 0.0),
        ["milk"] = new(60, 3.2, 4.8, 3.0, 0.0),
        ["avocado"] = new(115, 1.5, 6.0, 10.5, 4.8),
        ["tomato"] = new(24, 1.1, 5.2, 0.2, 1.5),
        ["onion"] = new(28, 0.8, 6.5, 0.1, 1.2),
        ["eggplant"] = new(35, 1.2, 8.0, 0.2, 3.8),
        ["cabbage"] = new(22, 1.1, 5.0, 0.1, 2.2),
        ["pepper"] = new(25, 0.8, 5.5, 0.2, 1.8),
        ["cucumber"] = new(12, 0.5, 2.8, 0.1, 0.6),
        ["edamame"] = new(95, 9.0, 7.5, 4.0, 4.0),
        ["soy sauce"] = new(12, 1.5, 1.0, 0.0, 0.1),
        ["sugar"] = new(45, 0.0, 11.5, 0.0, 0.0),
        ["garlic"] = new(8, 0.3, 1.8, 0.0, 0.1),
        ["ginger"] = new(6, 0.2, 1.4, 0.0, 0.2),
        ["lime"] = new(10, 0.2, 3.2, 0.0, 0.8),
        ["lemon"] = new(10, 0.3, 3.0, 0.1, 0.8),
        ["sesame"] = new(35, 1.1, 1.4, 3.0, 0.7),
        ["cornstarch"] = new(30, 0.0, 7.2, 0.0, 0.0)
    };

    private static readonly IngredientMacroProfile DefaultHerbOrSpice = new(8, 0.3, 1.5, 0.2, 0.5);

    public IngredientMacroProfile GetProfile(string ingredientName)
    {
        foreach (var (key, profile) in Profiles)
        {
            if (ingredientName.Contains(key, StringComparison.OrdinalIgnoreCase))
            {
                return profile;
            }
        }

        return DefaultHerbOrSpice;
    }
}
