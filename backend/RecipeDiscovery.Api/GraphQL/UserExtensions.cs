using RecipeDiscovery.Api.Models;
using RecipeDiscovery.Api.Services;

namespace RecipeDiscovery.Api.GraphQL;

[ExtendObjectType(typeof(User))]
public sealed class UserExtensions
{
    [GraphQLDescription("Hydrated list of recipes saved in this user's favorites.")]
    public async Task<IReadOnlyList<Recipe>> GetFavoriteRecipesAsync(
        [Parent] User user,
        [Service] IFavoriteRecipesWorkflow favoritesWorkflow,
        CancellationToken cancellationToken)
    {
        var result = await favoritesWorkflow.GetFavoriteRecipesAsync(user.Id, cancellationToken);
        return result.IsSuccess ? result.Data! : [];
    }
}
