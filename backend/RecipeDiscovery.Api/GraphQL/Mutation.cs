using RecipeDiscovery.Api.Models;
using RecipeDiscovery.Api.Services;

namespace RecipeDiscovery.Api.GraphQL;

[GraphQLDescription("Root mutation operations for managing a user's favorite recipes.")]
public sealed class Mutation
{
    [GraphQLDescription("Adds a recipe to the specified user's favorites list.")]
    public async Task<FavoritePayload> AddFavorite(
        [ID] string userId,
        [ID] string recipeId,
        [Service] IFavoriteRecipesWorkflow favoritesWorkflow,
        CancellationToken cancellationToken)
    {
        var result = await favoritesWorkflow.AddFavoriteAsync(userId, recipeId, cancellationToken);
        if (!result.IsSuccess)
        {
            throw GraphQlErrors.FromFavoriteStatus(result.Status, result.Message);
        }

        return new FavoritePayload(true, result.Message, result.Data!.User, result.Data.Recipe);
    }

    [GraphQLDescription("Removes a recipe from the specified user's favorites list.")]
    public async Task<FavoritePayload> RemoveFavorite(
        [ID] string userId,
        [ID] string recipeId,
        [Service] IFavoriteRecipesWorkflow favoritesWorkflow,
        CancellationToken cancellationToken)
    {
        var result = await favoritesWorkflow.RemoveFavoriteAsync(userId, recipeId, cancellationToken);
        if (!result.IsSuccess)
        {
            throw GraphQlErrors.FromFavoriteStatus(result.Status, result.Message);
        }

        return new FavoritePayload(true, result.Message, result.Data!.User, result.Data.Recipe);
    }
}
