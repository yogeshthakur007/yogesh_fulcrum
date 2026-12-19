using RecipeDiscovery.Api.Data;
using RecipeDiscovery.Api.Models;

namespace RecipeDiscovery.Api.Services;

public sealed class StaticFallbackRecipeProvider : IFallbackRecipeProvider
{
    public IReadOnlyList<Recipe> GetRecipes() => FallbackRecipes.All;

    public Recipe? GetById(string id) =>
        FallbackRecipes.All.FirstOrDefault(
            r => string.Equals(r.Id, id, StringComparison.OrdinalIgnoreCase));
}
