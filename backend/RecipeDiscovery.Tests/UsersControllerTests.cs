using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RecipeDiscovery.Api.Controllers;
using RecipeDiscovery.Api.Models;
using RecipeDiscovery.Api.Services;

namespace RecipeDiscovery.Tests;

public sealed class UsersControllerTests
{
    private static UsersController CreateController(out FavoritesService store)
    {
        store = new FavoritesService();
        var recipeService = RecipesControllerTests.CreateRecipeService();
        var workflow = new FavoritesWorkflowService(store, store, store, recipeService);

        return new UsersController(workflow)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }

    [Fact]
    public async Task AddAndGetFavorites_ValidRecipe_PersistsFavorite()
    {
        var controller = CreateController(out _);

        var addResult = await controller.AddFavorite("1", new AddFavoriteRequest("52772"));
        var addOk = Assert.IsType<OkObjectResult>(addResult.Result);
        var updatedUser = Assert.IsType<User>(addOk.Value);
        Assert.Contains("52772", updatedUser.FavoriteRecipeIds);

        var getResult = await controller.GetFavorites("1");
        var getOk = Assert.IsType<OkObjectResult>(getResult.Result);
        var favorites = Assert.IsType<List<Recipe>>(getOk.Value);
        Assert.Contains(favorites, r => r.Id == "52772");
    }

    [Fact]
    public async Task AddFavorite_BlankRecipeId_Returns400()
    {
        var controller = CreateController(out _);

        var result = await controller.AddFavorite("1", new AddFavoriteRequest("   "));

        var badRequest = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequest.StatusCode);
    }

    [Fact]
    public async Task AddFavorite_UnknownUser_Returns404()
    {
        var controller = CreateController(out _);

        var result = await controller.AddFavorite("999", new AddFavoriteRequest("52771"));

        var notFound = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status404NotFound, notFound.StatusCode);
    }

    [Fact]
    public async Task AddFavorite_UnknownRecipe_Returns404()
    {
        var controller = CreateController(out _);

        var result = await controller.AddFavorite("1", new AddFavoriteRequest("no-such-recipe"));

        var notFound = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status404NotFound, notFound.StatusCode);
    }

    [Fact]
    public async Task RemoveFavorite_ValidUser_ReturnsNoContent()
    {
        var controller = CreateController(out var store);
        store.AddFavorite("1", "52772");

        var result = await controller.RemoveFavorite("1", "52772");

        Assert.IsType<NoContentResult>(result);
        Assert.DoesNotContain("52772", store.GetFavoriteIds("1")!);
    }
}
