using Microsoft.Extensions.Caching.Memory;
using RecipeDiscovery.Api.Models;

namespace RecipeDiscovery.Api.Services;

/// <summary>
/// Orchestration enrichment service that aggregates ingredient nutrition profiles
/// from an <see cref="IIngredientNutritionProvider"/> into per-serving estimates (DIP/OCP).
/// </summary>
public sealed class NutritionService(
    IIngredientNutritionProvider profileProvider,
    IMemoryCache cache) : INutritionService
{
    public Task<Nutrition> GetNutritionForRecipeAsync(Recipe recipe, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var cacheKey = $"nutrition:{recipe.Id}:{recipe.Ingredients.Count}";
        if (cache.TryGetValue(cacheKey, out Nutrition? cached) && cached is not null)
        {
            return Task.FromResult(cached);
        }

        double totalCalories = 0;
        double totalProtein = 0;
        double totalCarbs = 0;
        double totalFat = 0;
        double totalFiber = 0;

        foreach (var ingredient in recipe.Ingredients)
        {
            var profile = profileProvider.GetProfile(ingredient.Name);
            totalCalories += profile.Calories;
            totalProtein += profile.Protein;
            totalCarbs += profile.Carbohydrates;
            totalFat += profile.Fat;
            totalFiber += profile.Fiber;
        }

        var servingDivisor = Math.Max(1.0, recipe.Ingredients.Count >= 9 ? 1.8 : 1.4);
        var nutrition = new Nutrition(
            Calories: Math.Round(totalCalories / servingDivisor, 0),
            Protein: Math.Round(totalProtein / servingDivisor, 1),
            Carbohydrates: Math.Round(totalCarbs / servingDivisor, 1),
            Fat: Math.Round(totalFat / servingDivisor, 1),
            Fiber: Math.Round(totalFiber / servingDivisor, 1),
            Source: "Orchestrated Ingredient Estimator");

        cache.Set(cacheKey, nutrition, TimeSpan.FromMinutes(30));
        return Task.FromResult(nutrition);
    }
}
