using HotChocolate;
using RecipeDiscovery.Api.Services;

namespace RecipeDiscovery.Api.GraphQL;

internal static class GraphQlErrors
{
    public static GraphQLException FromFavoriteStatus(FavoriteOperationStatus status, string message)
    {
        var code = status switch
        {
            FavoriteOperationStatus.InvalidInput => "INVALID_INPUT",
            FavoriteOperationStatus.UserNotFound => "USER_NOT_FOUND",
            FavoriteOperationStatus.RecipeNotFound => "RECIPE_NOT_FOUND",
            _ => "INTERNAL_ERROR"
        };

        return new GraphQLException(ErrorBuilder.New()
            .SetMessage(message)
            .SetCode(code)
            .Build());
    }
}
