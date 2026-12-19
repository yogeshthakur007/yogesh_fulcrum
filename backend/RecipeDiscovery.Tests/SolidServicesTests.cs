using Microsoft.Extensions.Caching.Memory;
using RecipeDiscovery.Api.Models;
using RecipeDiscovery.Api.Services;

namespace RecipeDiscovery.Tests;

public sealed class SolidServicesTests
{
    [Fact]
    public void RecipeQueryEngine_CombinesFiltersAndSortsDescending()
    {
        var engine = new RecipeQueryEngine();
        var source = new StaticFallbackRecipeProvider().GetRecipes();

        var result = engine.Execute(source, new RecipeFilter
        {
            Cuisine = "Italian",
            Ingredient = "Tomato",
            SortBy = "prepTime",
            SortOrder = "desc",
            Page = 1,
            PageSize = 5
        });

        Assert.NotEmpty(result.Items);
        Assert.All(result.Items, r => Assert.Equal("Italian", r.Cuisine));
        for (var i = 1; i < result.Items.Count; i++)
        {
            Assert.True(result.Items[i - 1].PrepTimeMinutes >= result.Items[i].PrepTimeMinutes);
        }
    }

    [Fact]
    public async Task CachedMealDbClient_CachesRepeatedLookups()
    {
        var counting = new CountingMealDbClient();
        var cached = new CachedMealDbClient(counting, new MemoryCache(new MemoryCacheOptions()));

        var first = await cached.GetMealByIdAsync("52771");
        var second = await cached.GetMealByIdAsync("52771");

        Assert.NotNull(first);
        Assert.Equal(first!.IdMeal, second!.IdMeal);
        Assert.Equal(1, counting.LookupCalls);
    }

    private sealed class CountingMealDbClient : IMealDbClient
    {
        public int LookupCalls { get; private set; }

        public Task<IReadOnlyList<MealDbMeal>> SearchMealsAsync(string? query, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<MealDbMeal>>([]);

        public Task<IReadOnlyList<MealDbMeal>> GetMealsByAreaAsync(string area, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<MealDbMeal>>([]);

        public Task<IReadOnlyList<MealDbMeal>> GetMealsByIngredientAsync(string ingredient, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<MealDbMeal>>([]);

        public Task<MealDbMeal?> GetMealByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            LookupCalls++;
            return Task.FromResult<MealDbMeal?>(new MealDbMeal { IdMeal = id, StrMeal = "Test Meal" });
        }

        public Task<IReadOnlyList<string>> GetAreasAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<string>>([]);
    }
}
