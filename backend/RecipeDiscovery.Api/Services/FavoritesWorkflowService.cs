using RecipeDiscovery.Api.Models;

namespace RecipeDiscovery.Api.Services;

/// <summary>
/// Unified application workflow for reading and mutating favorites, shared by
/// both REST controllers and GraphQL resolvers (SRP/DRY/DIP).
/// </summary>
public sealed class FavoritesWorkflowService(
    IUserReader userReader,
    IFavoritesReader favoritesReader,
    IFavoritesWriter favoritesWriter,
    IRecipeService recipeService) : IFavoriteRecipesWorkflow
{
    public async Task<FavoriteOperationResult<IReadOnlyList<Recipe>>> GetFavoriteRecipesAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var favoriteIds = favoritesReader.GetFavoriteIds(userId);
        if (favoriteIds is null)
        {
            return new(FavoriteOperationStatus.UserNotFound, $"No user with ID '{userId}' was found.", null);
        }

        var tasks = favoriteIds.Select(id => recipeService.GetRecipeByIdAsync(id, cancellationToken));
        var recipes = (await Task.WhenAll(tasks))
            .Where(r => r is not null)
            .Select(r => r!)
            .ToList();

        return new(FavoriteOperationStatus.Success, "Favorites retrieved.", recipes);
    }

    public async Task<FavoriteOperationResult<FavoriteChange>> AddFavoriteAsync(
        string userId,
        string recipeId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(recipeId))
        {
            return new(FavoriteOperationStatus.InvalidInput, "The 'recipeId' field is required.", null);
        }

        if (userReader.GetUser(userId) is null)
        {
            return new(FavoriteOperationStatus.UserNotFound, $"No user with ID '{userId}' was found.", null);
        }

        var recipe = await recipeService.GetRecipeByIdAsync(recipeId, cancellationToken);
        if (recipe is null)
        {
            return new(FavoriteOperationStatus.RecipeNotFound, $"No recipe with ID '{recipeId}' was found.", null);
        }

        var updatedUser = favoritesWriter.AddFavorite(userId, recipe.Id)!;
        return new(
            FavoriteOperationStatus.Success,
            $"Added '{recipe.Name}' to favorites.",
            new FavoriteChange(updatedUser, recipe));
    }

    public async Task<FavoriteOperationResult<FavoriteChange>> RemoveFavoriteAsync(
        string userId,
        string recipeId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(recipeId))
        {
            return new(FavoriteOperationStatus.InvalidInput, "The 'recipeId' value is required.", null);
        }

        var updatedUser = favoritesWriter.RemoveFavorite(userId, recipeId);
        if (updatedUser is null)
        {
            return new(FavoriteOperationStatus.UserNotFound, $"No user with ID '{userId}' was found.", null);
        }

        var recipe = await recipeService.GetRecipeByIdAsync(recipeId, cancellationToken);
        return new(
            FavoriteOperationStatus.Success,
            "Removed recipe from favorites.",
            new FavoriteChange(updatedUser, recipe));
    }
}
