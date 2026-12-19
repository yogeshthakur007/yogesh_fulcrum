using RecipeDiscovery.Api.Models;

namespace RecipeDiscovery.Api.Services;

public interface INutritionService
{
    Task<Nutrition> GetNutritionForRecipeAsync(Recipe recipe, CancellationToken cancellationToken = default);
}
