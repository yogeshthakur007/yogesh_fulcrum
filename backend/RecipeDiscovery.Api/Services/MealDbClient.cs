using System.Net.Http.Json;
using System.Text.Json;
using RecipeDiscovery.Api.Models;

namespace RecipeDiscovery.Api.Services;

/// <summary>
/// Pure HTTP client for TheMealDB REST API (SRP). Caching is added via <see cref="CachedMealDbClient"/>.
/// </summary>
public sealed class MealDbClient(
    HttpClient httpClient,
    ILogger<MealDbClient> logger) : IMealDbClient
{
    public Task<IReadOnlyList<MealDbMeal>> SearchMealsAsync(
        string? query,
        CancellationToken cancellationToken = default)
    {
        var normalized = query?.Trim() ?? string.Empty;
        return FetchMealsAsync($"search.php?s={Uri.EscapeDataString(normalized)}", cancellationToken);
    }

    public async Task<IReadOnlyList<MealDbMeal>> GetMealsByAreaAsync(
        string area,
        CancellationToken cancellationToken = default)
    {
        var summaries = await FetchMealsAsync($"filter.php?a={Uri.EscapeDataString(area.Trim())}", cancellationToken);
        return await HydrateSummariesAsync(summaries.Take(12), cancellationToken);
    }

    public async Task<IReadOnlyList<MealDbMeal>> GetMealsByIngredientAsync(
        string ingredient,
        CancellationToken cancellationToken = default)
    {
        var summaries = await FetchMealsAsync($"filter.php?i={Uri.EscapeDataString(ingredient.Trim())}", cancellationToken);
        return await HydrateSummariesAsync(summaries.Take(12), cancellationToken);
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

        var meals = await FetchMealsAsync($"lookup.php?i={Uri.EscapeDataString(normalized)}", cancellationToken);
        return meals.FirstOrDefault();
    }

    public async Task<IReadOnlyList<string>> GetAreasAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await httpClient.GetFromJsonAsync<MealDbAreaResponse>(
                "list.php?a=list",
                cancellationToken);

            return response?.Meals?
                .Select(m => m.Area?.Trim())
                .Where(a => !string.IsNullOrWhiteSpace(a))
                .Select(a => a!)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(a => a, StringComparer.OrdinalIgnoreCase)
                .ToList() ?? [];
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or NotSupportedException or JsonException)
        {
            logger.LogWarning(ex, "Unable to fetch cuisine areas from TheMealDB; falling back to defaults.");
            return [];
        }
    }

    private async Task<IReadOnlyList<MealDbMeal>> HydrateSummariesAsync(
        IEnumerable<MealDbMeal> summaries,
        CancellationToken cancellationToken)
    {
        var ids = summaries
            .Select(s => s.IdMeal)
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Select(id => id!)
            .ToList();

        var results = await Task.WhenAll(ids.Select(id => GetMealByIdAsync(id, cancellationToken)));
        return results.Where(m => m is not null).Select(m => m!).ToList();
    }

    private async Task<IReadOnlyList<MealDbMeal>> FetchMealsAsync(
        string relativeUrl,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await httpClient.GetFromJsonAsync<MealDbSearchResponse>(
                relativeUrl,
                cancellationToken);

            return response?.Meals ?? [];
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or NotSupportedException or JsonException)
        {
            logger.LogWarning(ex, "TheMealDB request failed for {RelativeUrl}; caller will apply fallback data.", relativeUrl);
            return [];
        }
    }
}
