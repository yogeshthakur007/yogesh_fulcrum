using RecipeDiscovery.Api.Models;

namespace RecipeDiscovery.Api.Services;

public interface IRecipeService
{
    Task<PagedResult<Recipe>> GetRecipesAsync(RecipeFilter filter, CancellationToken cancellationToken = default);
    Task<Recipe?> GetRecipeByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<Recipe?> GetRecipeByIdAsync(string id, bool includeNutrition, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetCuisinesAsync(CancellationToken cancellationToken = default);
}
