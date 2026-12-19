using Microsoft.Extensions.Caching.Memory;
using RecipeDiscovery.Api.Models;

namespace RecipeDiscovery.Api.Services;

/// <summary>
/// Caching decorator for <see cref="IMealDbClient"/> (Decorator pattern: SRP, OCP, LSP).
/// </summary>
public sealed class CachedMealDbClient(
    IMealDbClient inner,
    IMemoryCache cache) : IMealDbClient
{
    private static readonly TimeSpan DefaultTtl = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan AreasTtl = TimeSpan.FromHours(1);

    public Task<IReadOnlyList<MealDbMeal>> SearchMealsAsync(
        string? query,
        CancellationToken cancellationToken = default)
    {
        var key = $"mealdb:search:{(query?.Trim() ?? string.Empty).ToLowerInvariant()}";
        return GetOrCreateListAsync(key, () => inner.SearchMealsAsync(query, cancellationToken), DefaultTtl);
    }

    public Task<IReadOnlyList<MealDbMeal>> GetMealsByAreaAsync(
        string area,
        CancellationToken cancellationToken = default)
    {
        var key = $"mealdb:area:{area.Trim().ToLowerInvariant()}";
        return GetOrCreateListAsync(key, () => inner.GetMealsByAreaAsync(area, cancellationToken), DefaultTtl);
    }

    public Task<IReadOnlyList<MealDbMeal>> GetMealsByIngredientAsync(
        string ingredient,
        CancellationToken cancellationToken = default)
    {
        var key = $"mealdb:ingredient:{ingredient.Trim().ToLowerInvariant()}";
        return GetOrCreateListAsync(key, () => inner.GetMealsByIngredientAsync(ingredient, cancellationToken), DefaultTtl);
    }

    public async Task<MealDbMeal?> GetMealByIdAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        var normalized = id.Trim();
        if (string.IsNullOrEmpty(normalized))
        {
            return null;
        }

        var key = $"mealdb:id:{normalized}";
        if (cache.TryGetValue(key, out MealDbMeal? cached))
        {
            return cached;
        }

        var meal = await inner.GetMealByIdAsync(normalized, cancellationToken);
        if (meal is not null)
        {
            cache.Set(key, meal, DefaultTtl);
        }

        return meal;
    }

    public Task<IReadOnlyList<string>> GetAreasAsync(CancellationToken cancellationToken = default) =>
        GetOrCreateListAsync("mealdb:areas", () => inner.GetAreasAsync(cancellationToken), AreasTtl);

    private async Task<IReadOnlyList<T>> GetOrCreateListAsync<T>(
        string cacheKey,
        Func<Task<IReadOnlyList<T>>> factory,
        TimeSpan ttl)
    {
        if (cache.TryGetValue(cacheKey, out IReadOnlyList<T>? cached) && cached is not null)
        {
            return cached;
        }

        var result = await factory();
        if (result.Count > 0)
        {
            cache.Set(cacheKey, result, ttl);
        }

        return result;
    }
}
