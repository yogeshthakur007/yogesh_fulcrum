using RecipeDiscovery.Api.Models;
using RecipeDiscovery.Api.Services;

namespace RecipeDiscovery.Api.GraphQL;

/// <summary>
/// GraphQL orchestration layer: resolves enriched nutrition and favorite status
/// lazily only when those fields are selected by the client (ISP/SRP).
/// </summary>
[ExtendObjectType(typeof(Recipe))]
public sealed class RecipeExtensions
{
    [GraphQLDescription("Estimated per-serving nutrition orchestrated lazily only when requested.")]
    public Task<Nutrition> GetNutritionAsync(
        [Parent] Recipe recipe,
        [Service] INutritionService nutritionService,
        CancellationToken cancellationToken) =>
        recipe.Nutrition is not null
            ? Task.FromResult(recipe.Nutrition)
            : nutritionService.GetNutritionForRecipeAsync(recipe, cancellationToken);

    [GraphQLDescription("Indicates whether the given user has saved this recipe as a favorite.")]
    public bool GetIsFavorite(
        [Parent] Recipe recipe,
        string userId = "1",
        [Service] IFavoritesReader favoritesReader = default!)
    {
        var favoriteIds = favoritesReader.GetFavoriteIds(userId);
        return favoriteIds?.Contains(recipe.Id, StringComparer.OrdinalIgnoreCase) ?? false;
    }
}
