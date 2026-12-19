using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using RecipeDiscovery.Api.Controllers;
using RecipeDiscovery.Api.Models;
using RecipeDiscovery.Api.Services;

namespace RecipeDiscovery.Tests;

public sealed class RecipesControllerTests
{
    internal static IRecipeService CreateRecipeService(IMealDbClient? mealDbClient = null)
    {
        var fallback = new StaticFallbackRecipeProvider();
        var queryEngine = new RecipeQueryEngine();
        var nutritionProvider = new InMemoryIngredientNutritionProvider();
        var nutritionService = new NutritionService(nutritionProvider, new MemoryCache(new MemoryCacheOptions()));
        var enricher = new RecipeEnricher(nutritionService);

        return new RecipeService(
            mealDbClient ?? new EmptyMealDbClient(),
            fallback,
            queryEngine,
            enricher,
            NullLogger<RecipeService>.Instance);
    }

    private static RecipesController CreateController() =>
        new(CreateRecipeService())
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };

    [Fact]
    public async Task GetRecipes_FiltersByCuisine_ReturnsOnlyMatchingRecipes()
    {
        var controller = CreateController();

        var actionResult = await controller.GetRecipes(
            cuisine: "Italian",
            ingredient: null,
            search: null,
            sortBy: "name",
            sortOrder: "asc",
            page: 1,
            pageSize: 10);

        var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
        var payload = Assert.IsType<PagedResult<Recipe>>(ok.Value);
        Assert.NotEmpty(payload.Items);
        Assert.All(payload.Items, recipe => Assert.Equal("Italian", recipe.Cuisine, ignoreCase: true));
    }

    [Fact]
    public async Task GetRecipes_AppliesPaginationAndSorting()
    {
        var controller = CreateController();

        var actionResult = await controller.GetRecipes(
            cuisine: null,
            ingredient: null,
            search: null,
            sortBy: "prepTime",
            sortOrder: "asc",
            page: 1,
            pageSize: 3);

        var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
        var payload = Assert.IsType<PagedResult<Recipe>>(ok.Value);
        Assert.Equal(3, payload.Items.Count);
        Assert.True(payload.TotalCount >= 10);
        Assert.True(payload.Items[0].PrepTimeMinutes <= payload.Items[1].PrepTimeMinutes);
        Assert.True(payload.Items[1].PrepTimeMinutes <= payload.Items[2].PrepTimeMinutes);
    }

    [Fact]
    public async Task GetRecipeById_ExistingId_ReturnsRecipeWithNutrition()
    {
        var controller = CreateController();

        var actionResult = await controller.GetRecipeById("52771", includeNutrition: true);

        var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
        var recipe = Assert.IsType<Recipe>(ok.Value);
        Assert.Equal("52771", recipe.Id);
        Assert.NotNull(recipe.Nutrition);
        Assert.True(recipe.Nutrition!.Calories > 0);
    }

    [Fact]
    public async Task GetRecipeById_UnknownId_Returns404ProblemDetails()
    {
        var controller = CreateController();

        var actionResult = await controller.GetRecipeById("does-not-exist");

        var notFound = Assert.IsType<NotFoundObjectResult>(actionResult.Result);
        var problem = Assert.IsType<ProblemDetails>(notFound.Value);
        Assert.Equal(StatusCodes.Status404NotFound, problem.Status);
    }
}

internal sealed class EmptyMealDbClient : IMealDbClient
{
    public Task<IReadOnlyList<MealDbMeal>> SearchMealsAsync(string? query, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<MealDbMeal>>([]);

    public Task<IReadOnlyList<MealDbMeal>> GetMealsByAreaAsync(string area, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<MealDbMeal>>([]);

    public Task<IReadOnlyList<MealDbMeal>> GetMealsByIngredientAsync(string ingredient, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<MealDbMeal>>([]);

    public Task<MealDbMeal?> GetMealByIdAsync(string id, CancellationToken cancellationToken = default) =>
        Task.FromResult<MealDbMeal?>(null);

    public Task<IReadOnlyList<string>> GetAreasAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<string>>([]);
}
