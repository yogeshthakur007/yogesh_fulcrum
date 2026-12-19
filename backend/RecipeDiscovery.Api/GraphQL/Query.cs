using RecipeDiscovery.Api.Models;
using RecipeDiscovery.Api.Services;

namespace RecipeDiscovery.Api.GraphQL;

[GraphQLDescription("Root query operations for discovering recipes and reading user favorites.")]
public sealed class Query
{
    [GraphQLDescription("Fetches recipes with optional cuisine, ingredient, search, sorting, and pagination filters.")]
    public async Task<IReadOnlyList<Recipe>> GetRecipes(
        string? cuisine,
        string? ingredient,
        string? search,
        string? sortBy,
        string? sortOrder,
        int? page,
        int? pageSize,
        [Service] IRecipeService recipeService,
        CancellationToken cancellationToken)
    {
        var filter = new RecipeFilter
        {
            Cuisine = cuisine,
            Ingredient = ingredient,
            Search = search,
            SortBy = sortBy,
            SortOrder = sortOrder,
            Page = page ?? 1,
            PageSize = pageSize ?? 24
        };

        var result = await recipeService.GetRecipesAsync(filter, cancellationToken);
        return result.Items;
    }

    [GraphQLDescription("Fetches a paginated envelope of recipes with totalCount and totalPages metadata.")]
    public Task<PagedResult<Recipe>> GetRecipesPage(
        string? cuisine,
        string? ingredient,
        string? search,
        string? sortBy,
        string? sortOrder,
        int page = 1,
        int pageSize = 9,
        [Service] IRecipeService recipeService = default!,
        CancellationToken cancellationToken = default)
    {
        var filter = new RecipeFilter
        {
            Cuisine = cuisine,
            Ingredient = ingredient,
            Search = search,
            SortBy = sortBy,
            SortOrder = sortOrder,
            Page = page,
            PageSize = pageSize
        };

        return recipeService.GetRecipesAsync(filter, cancellationToken);
    }

    [GraphQLDescription("Fetches a single recipe by ID, including nested ingredients and optional nutrition orchestration.")]
    public Task<Recipe?> GetRecipe(
        [ID] string id,
        [Service] IRecipeService recipeService,
        CancellationToken cancellationToken) =>
        recipeService.GetRecipeByIdAsync(id, cancellationToken);

    [GraphQLDescription("Returns available cuisine names for filtering.")]
    public Task<IReadOnlyList<string>> GetCuisines(
        [Service] IRecipeService recipeService,
        CancellationToken cancellationToken) =>
        recipeService.GetCuisinesAsync(cancellationToken);

    [GraphQLDescription("Fetches a user profile by ID (demo user '1' is pre-seeded).")]
    public User? GetUser(
        [ID] string id,
        [Service] IUserReader userReader) =>
        userReader.GetUser(id);

    [GraphQLDescription("Fetches all favorite recipes saved by a user.")]
    public async Task<IReadOnlyList<Recipe>> GetFavoriteRecipes(
        [ID] string userId,
        [Service] IFavoriteRecipesWorkflow favoritesWorkflow,
        CancellationToken cancellationToken)
    {
        var result = await favoritesWorkflow.GetFavoriteRecipesAsync(userId, cancellationToken);
        if (!result.IsSuccess)
        {
            throw GraphQlErrors.FromFavoriteStatus(result.Status, result.Message);
        }

        return result.Data!;
    }
}
