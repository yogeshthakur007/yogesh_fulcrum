using System.Text.Json;
using HotChocolate;
using HotChocolate.Execution;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using RecipeDiscovery.Api.GraphQL;
using RecipeDiscovery.Api.Services;

namespace RecipeDiscovery.Tests;

public sealed class GraphQlResolverTests
{
    private static async Task<IRequestExecutor> BuildExecutorAsync()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IMemoryCache>(_ => new MemoryCache(new MemoryCacheOptions()));
        services.AddSingleton<IMealDbClient, EmptyMealDbClient>();
        services.AddSingleton<IFallbackRecipeProvider, StaticFallbackRecipeProvider>();
        services.AddSingleton<IRecipeQueryEngine, RecipeQueryEngine>();
        services.AddSingleton<IIngredientNutritionProvider, InMemoryIngredientNutritionProvider>();
        services.AddSingleton<INutritionService, NutritionService>();
        services.AddSingleton<IRecipeEnricher, RecipeEnricher>();
        services.AddSingleton<IRecipeService>(sp => new RecipeService(
            sp.GetRequiredService<IMealDbClient>(),
            sp.GetRequiredService<IFallbackRecipeProvider>(),
            sp.GetRequiredService<IRecipeQueryEngine>(),
            sp.GetRequiredService<IRecipeEnricher>(),
            NullLogger<RecipeService>.Instance));

        services.AddSingleton<FavoritesService>();
        services.AddSingleton<IUserReader>(sp => sp.GetRequiredService<FavoritesService>());
        services.AddSingleton<IFavoritesReader>(sp => sp.GetRequiredService<FavoritesService>());
        services.AddSingleton<IFavoritesWriter>(sp => sp.GetRequiredService<FavoritesService>());
        services.AddSingleton<IFavoriteRecipesWorkflow, FavoritesWorkflowService>();

        return await services
            .AddGraphQL()
            .AddQueryType<Query>()
            .AddMutationType<Mutation>()
            .AddTypeExtension<RecipeExtensions>()
            .AddTypeExtension<UserExtensions>()
            .BuildRequestExecutorAsync();
    }

    [Fact]
    public async Task RecipesQuery_FiltersByCuisine_AndEnrichesNutrition()
    {
        var executor = await BuildExecutorAsync();

        var result = await executor.ExecuteAsync(
            """
            query {
              recipes(cuisine: "Italian") {
                id
                name
                cuisine
                ingredients { name measure }
                nutrition { calories protein carbohydrates fat fiber source }
              }
            }
            """);

        var json = result.ToJson();
        using var doc = JsonDocument.Parse(json);
        Assert.False(doc.RootElement.TryGetProperty("errors", out _), json);

        var recipes = doc.RootElement.GetProperty("data").GetProperty("recipes");
        Assert.True(recipes.GetArrayLength() > 0);
        var first = recipes[0];
        Assert.Equal("Italian", first.GetProperty("cuisine").GetString());
        Assert.True(first.GetProperty("nutrition").GetProperty("calories").GetDouble() > 0);
    }

    [Fact]
    public async Task AddAndRemoveFavoriteMutations_UpdateUserFavorites()
    {
        var executor = await BuildExecutorAsync();

        var addResult = await executor.ExecuteAsync(
            """
            mutation {
              addFavorite(userId: "1", recipeId: "52806") {
                success
                user { id favoriteRecipeIds }
                recipe { id name }
              }
            }
            """);

        using (var addDoc = JsonDocument.Parse(addResult.ToJson()))
        {
            Assert.False(addDoc.RootElement.TryGetProperty("errors", out _), addResult.ToJson());
            var payload = addDoc.RootElement.GetProperty("data").GetProperty("addFavorite");
            Assert.True(payload.GetProperty("success").GetBoolean());
            var ids = payload.GetProperty("user").GetProperty("favoriteRecipeIds")
                .EnumerateArray().Select(e => e.GetString()).ToList();
            Assert.Contains("52806", ids);
        }

        var removeResult = await executor.ExecuteAsync(
            """
            mutation {
              removeFavorite(userId: "1", recipeId: "52806") {
                success
                user { favoriteRecipeIds }
              }
            }
            """);

        using (var removeDoc = JsonDocument.Parse(removeResult.ToJson()))
        {
            Assert.False(removeDoc.RootElement.TryGetProperty("errors", out _), removeResult.ToJson());
            var ids = removeDoc.RootElement.GetProperty("data").GetProperty("removeFavorite")
                .GetProperty("user").GetProperty("favoriteRecipeIds")
                .EnumerateArray().Select(e => e.GetString()).ToList();
            Assert.DoesNotContain("52806", ids);
        }
    }

    [Fact]
    public async Task AddFavorite_UnknownRecipe_ReturnsRecipeNotFoundErrorCode()
    {
        var executor = await BuildExecutorAsync();

        var result = await executor.ExecuteAsync(
            """
            mutation {
              addFavorite(userId: "1", recipeId: "missing-999") {
                success
              }
            }
            """);

        using var doc = JsonDocument.Parse(result.ToJson());
        var errors = doc.RootElement.GetProperty("errors");
        Assert.Equal(
            "RECIPE_NOT_FOUND",
            errors[0].GetProperty("extensions").GetProperty("code").GetString());
    }
}
