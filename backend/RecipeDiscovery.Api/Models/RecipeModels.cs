namespace RecipeDiscovery.Api.Models;

public sealed record Ingredient(string Name, string Measure);

public sealed record Nutrition(
    double Calories,
    double Protein,
    double Carbohydrates,
    double Fat,
    double Fiber,
    string Source);

public sealed class Recipe
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyList<Ingredient> Ingredients { get; init; }
    public required string Cuisine { get; init; }
    public int PrepTimeMinutes { get; init; }
    public required string Difficulty { get; init; }
    public string Category { get; init; } = "General";
    public string? ImageUrl { get; init; }
    public string? Instructions { get; init; }
    public string? SourceUrl { get; init; }
    public string? YoutubeUrl { get; init; }
    public Nutrition? Nutrition { get; init; }
}

public sealed record RecipeFilter
{
    public string? Cuisine { get; init; }
    public string? Ingredient { get; init; }
    public string? Search { get; init; }
    public string? SortBy { get; init; }
    public string? SortOrder { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 9;
}

public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed class User
{
    public required string Id { get; init; }
    public required string Username { get; init; }
    public required IReadOnlyList<string> FavoriteRecipeIds { get; init; }
}

public sealed record AddFavoriteRequest(string RecipeId);

public sealed record FavoritePayload(
    bool Success,
    string Message,
    User? User,
    Recipe? Recipe);
