using Microsoft.Extensions.Caching.Memory;
using RecipeDiscovery.Api.Data;
using RecipeDiscovery.Api.Services;

namespace RecipeDiscovery.Tests;

public sealed class NutritionServiceTests
{
    [Fact]
    public async Task GetNutritionForRecipeAsync_ReturnsConsistentCachedEstimate()
    {
        var provider = new InMemoryIngredientNutritionProvider();
        var service = new NutritionService(provider, new MemoryCache(new MemoryCacheOptions()));
        var recipe = FallbackRecipes.All[0];

        var first = await service.GetNutritionForRecipeAsync(recipe);
        var second = await service.GetNutritionForRecipeAsync(recipe);

        Assert.True(first.Calories > 0);
        Assert.True(first.Protein > 0);
        Assert.Equal(first, second);
    }
}
