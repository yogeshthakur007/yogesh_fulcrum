using RecipeDiscovery.Api.Models;

namespace RecipeDiscovery.Api.Services;

public interface IFavoritesService
{
    User? GetUser(string userId);
    IReadOnlyList<string>? GetFavoriteIds(string userId);
    User? AddFavorite(string userId, string recipeId);
    User? RemoveFavorite(string userId, string recipeId);
}
