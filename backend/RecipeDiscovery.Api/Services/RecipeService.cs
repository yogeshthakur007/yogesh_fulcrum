using RecipeDiscovery.Api.Models;

namespace RecipeDiscovery.Api.Services;

/// <summary>
/// Coordinates external recipe retrieval, fallback substitution, query execution,
/// and optional nutrition enrichment through abstractions (SRP/DIP).
/// </summary>
public sealed class RecipeService(
    IMealDbClient mealDbClient,
    IFallbackRecipeProvider fallbackProvider,
    IRecipeQueryEngine queryEngine,
    IRecipeEnricher recipeEnricher,
    ILogger<RecipeService> logger) : IRecipeService
{
    public async Task<PagedResult<Recipe>> GetRecipesAsync(
        RecipeFilter filter,
        CancellationToken cancellationToken = default)
    {
        var candidates = await LoadCandidatesAsync(filter, cancellationToken);
        return queryEngine.Execute(candidates, filter);
    }

    public Task<Recipe?> GetRecipeByIdAsync(string id, CancellationToken cancellationToken = default) =>
        GetRecipeByIdAsync(id, includeNutrition: false, cancellationToken);

    public async Task<Recipe?> GetRecipeByIdAsync(
        string id,
        bool includeNutrition,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return null;
        }

        var normalizedId = id.Trim();
        var meal = await mealDbClient.GetMealByIdAsync(normalizedId, cancellationToken);
        var recipe = meal is not null
            ? TheMealDbMapper.Map(meal)
            : fallbackProvider.GetById(normalizedId);

        if (recipe is null || !includeNutrition)
        {
            return recipe;
        }

        return await recipeEnricher.EnrichWithNutritionAsync(recipe, cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetCuisinesAsync(CancellationToken cancellationToken = default)
    {
        var remoteAreas = await mealDbClient.GetAreasAsync(cancellationToken);
        if (remoteAreas.Count > 0)
        {
            return remoteAreas;
        }

        return fallbackProvider.GetRecipes()
            .Select(r => r.Cuisine)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private async Task<IReadOnlyList<Recipe>> LoadCandidatesAsync(
        RecipeFilter filter,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<MealDbMeal> meals;

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            meals = await mealDbClient.SearchMealsAsync(filter.Search, cancellationToken);
        }
        else if (!string.IsNullOrWhiteSpace(filter.Cuisine))
        {
            meals = await mealDbClient.GetMealsByAreaAsync(filter.Cuisine, cancellationToken);
        }
        else if (!string.IsNullOrWhiteSpace(filter.Ingredient))
        {
            meals = await mealDbClient.GetMealsByIngredientAsync(filter.Ingredient, cancellationToken);
        }
        else
        {
            meals = await mealDbClient.SearchMealsAsync(string.Empty, cancellationToken);
        }

        if (meals.Count > 0)
        {
            return meals
                .Select(TheMealDbMapper.Map)
                .DistinctBy(r => r.Id)
                .ToList();
        }

        logger.LogInformation("Using fallback recipes for filter {@Filter}.", filter);
        return fallbackProvider.GetRecipes();
    }
}
