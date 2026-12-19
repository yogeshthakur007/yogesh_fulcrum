using RecipeDiscovery.Api.Models;

namespace RecipeDiscovery.Api.Services;

/// <summary>
/// Provides fallback recipes when external recipe sources are unavailable (DIP/LSP).
/// </summary>
public interface IFallbackRecipeProvider
{
    IReadOnlyList<Recipe> GetRecipes();
    Recipe? GetById(string id);
}

/// <summary>
/// Pure query engine responsible for filtering, sorting, and paginating recipes (SRP/OCP).
/// </summary>
public interface IRecipeQueryEngine
{
    PagedResult<Recipe> Execute(IReadOnlyList<Recipe> source, RecipeFilter filter);
}

/// <summary>
/// Enriches a recipe with derived nutritional details (SRP/DIP).
/// </summary>
public interface IRecipeEnricher
{
    Task<Recipe> EnrichWithNutritionAsync(Recipe recipe, CancellationToken cancellationToken = default);
}

/// <summary>
/// Looks up macro nutrition profiles for individual ingredients (SRP/OCP).
/// </summary>
public interface IIngredientNutritionProvider
{
    IngredientMacroProfile GetProfile(string ingredientName);
}

public sealed record IngredientMacroProfile(
    double Calories,
    double Protein,
    double Carbohydrates,
    double Fat,
    double Fiber);

/// <summary>
/// Segregated read interface for user lookup (ISP).
/// </summary>
public interface IUserReader
{
    User? GetUser(string userId);
}

/// <summary>
/// Segregated read interface for user favorite IDs (ISP).
/// </summary>
public interface IFavoritesReader
{
    IReadOnlyList<string>? GetFavoriteIds(string userId);
}

/// <summary>
/// Segregated write interface for mutating user favorites (ISP).
/// </summary>
public interface IFavoritesWriter
{
    User? AddFavorite(string userId, string recipeId);
    User? RemoveFavorite(string userId, string recipeId);
}

/// <summary>
/// Shared application workflow for managing and hydrating user favorites across REST and GraphQL (SRP/DRY).
/// </summary>
public interface IFavoriteRecipesWorkflow
{
    Task<FavoriteOperationResult<IReadOnlyList<Recipe>>> GetFavoriteRecipesAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task<FavoriteOperationResult<FavoriteChange>> AddFavoriteAsync(
        string userId,
        string recipeId,
        CancellationToken cancellationToken = default);

    Task<FavoriteOperationResult<FavoriteChange>> RemoveFavoriteAsync(
        string userId,
        string recipeId,
        CancellationToken cancellationToken = default);
}

public enum FavoriteOperationStatus
{
    Success,
    InvalidInput,
    UserNotFound,
    RecipeNotFound
}

public sealed record FavoriteChange(User User, Recipe? Recipe);

public sealed record FavoriteOperationResult<T>(
    FavoriteOperationStatus Status,
    string Message,
    T? Data)
{
    public bool IsSuccess => Status == FavoriteOperationStatus.Success;
}
