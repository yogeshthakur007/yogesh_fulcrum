using RecipeDiscovery.Api.Models;

namespace RecipeDiscovery.Api.Services;

/// <summary>
/// Pure, deterministic filtering, sorting, and pagination engine.
/// Uses a strategy dictionary so new sort keys can be added cleanly (OCP).
/// </summary>
public sealed class RecipeQueryEngine : IRecipeQueryEngine
{
    private const int DefaultPageSize = 9;
    private const int MaxPageSize = 50;

    private static readonly Dictionary<string, int> DifficultyRank = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Easy"] = 1,
        ["Medium"] = 2,
        ["Hard"] = 3
    };

    private static readonly IReadOnlyDictionary<string, Func<IEnumerable<Recipe>, bool, IOrderedEnumerable<Recipe>>>
        SortStrategies = new Dictionary<string, Func<IEnumerable<Recipe>, bool, IOrderedEnumerable<Recipe>>>(
            StringComparer.OrdinalIgnoreCase)
        {
            ["name"] = (items, desc) => desc
                ? items.OrderByDescending(r => r.Name, StringComparer.OrdinalIgnoreCase)
                : items.OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase),
            ["preptime"] = (items, desc) => desc
                ? items.OrderByDescending(r => r.PrepTimeMinutes).ThenBy(r => r.Name)
                : items.OrderBy(r => r.PrepTimeMinutes).ThenBy(r => r.Name),
            ["prep_time"] = (items, desc) => desc
                ? items.OrderByDescending(r => r.PrepTimeMinutes).ThenBy(r => r.Name)
                : items.OrderBy(r => r.PrepTimeMinutes).ThenBy(r => r.Name),
            ["cuisine"] = (items, desc) => desc
                ? items.OrderByDescending(r => r.Cuisine).ThenBy(r => r.Name)
                : items.OrderBy(r => r.Cuisine).ThenBy(r => r.Name),
            ["difficulty"] = (items, desc) => desc
                ? items.OrderByDescending(r => DifficultyRank.GetValueOrDefault(r.Difficulty, 2)).ThenBy(r => r.Name)
                : items.OrderBy(r => DifficultyRank.GetValueOrDefault(r.Difficulty, 2)).ThenBy(r => r.Name)
        };

    public PagedResult<Recipe> Execute(IReadOnlyList<Recipe> source, RecipeFilter filter)
    {
        var page = Math.Max(1, filter.Page);
        var pageSize = filter.PageSize <= 0 ? DefaultPageSize : Math.Min(filter.PageSize, MaxPageSize);

        var filtered = ApplyFilters(source, filter);
        var sorted = ApplySorting(filtered, filter.SortBy, filter.SortOrder).ToList();

        var totalCount = sorted.Count;
        var totalPages = totalCount == 0 ? 1 : (int)Math.Ceiling(totalCount / (double)pageSize);
        var clampedPage = Math.Min(page, totalPages);
        var items = sorted
            .Skip((clampedPage - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResult<Recipe>(items, totalCount, clampedPage, pageSize, totalPages);
    }

    private static IEnumerable<Recipe> ApplyFilters(IEnumerable<Recipe> recipes, RecipeFilter filter)
    {
        var query = recipes;

        if (!string.IsNullOrWhiteSpace(filter.Cuisine))
        {
            var cuisine = filter.Cuisine.Trim();
            query = query.Where(r => r.Cuisine.Contains(cuisine, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(filter.Ingredient))
        {
            var ingredient = filter.Ingredient.Trim();
            query = query.Where(r => r.Ingredients.Any(
                i => i.Name.Contains(ingredient, StringComparison.OrdinalIgnoreCase)));
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim();
            query = query.Where(r =>
                r.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                r.Description.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                r.Cuisine.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                r.Ingredients.Any(i => i.Name.Contains(search, StringComparison.OrdinalIgnoreCase)));
        }

        return query;
    }

    private static IEnumerable<Recipe> ApplySorting(
        IEnumerable<Recipe> recipes,
        string? sortBy,
        string? sortOrder)
    {
        var descending = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);
        var key = sortBy?.Trim() ?? "name";

        var strategy = SortStrategies.TryGetValue(key, out var found)
            ? found
            : SortStrategies["name"];

        return strategy(recipes, descending);
    }
}
