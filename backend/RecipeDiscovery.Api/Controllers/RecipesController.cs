using Microsoft.AspNetCore.Mvc;
using RecipeDiscovery.Api.Models;
using RecipeDiscovery.Api.Services;

namespace RecipeDiscovery.Api.Controllers;

/// <summary>
/// REST endpoints for browsing, filtering, sorting, and inspecting recipes.
/// </summary>
[ApiController]
[Route("recipes")]
[Produces("application/json")]
public sealed class RecipesController(IRecipeService recipeService) : ControllerBase
{
    /// <summary>
    /// Lists recipes with optional filtering, sorting, and pagination.
    /// </summary>
    /// <param name="cuisine">Filter by cuisine area (e.g., Italian, Japanese, Indian).</param>
    /// <param name="ingredient">Filter by ingredient name (e.g., Garlic, Chicken).</param>
    /// <param name="search">Free-text search across recipe name, description, cuisine, and ingredients.</param>
    /// <param name="sortBy">Sort key: name, prepTime, cuisine, or difficulty.</param>
    /// <param name="sortOrder">Sort direction: asc or desc.</param>
    /// <param name="page">1-based page number.</param>
    /// <param name="pageSize">Items per page (1–50).</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    [HttpGet]
    [ProducesResponseType<PagedResult<Recipe>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<Recipe>>> GetRecipes(
        [FromQuery] string? cuisine,
        [FromQuery] string? ingredient,
        [FromQuery] string? search,
        [FromQuery] string? sortBy,
        [FromQuery] string? sortOrder,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 9,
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

        var result = await recipeService.GetRecipesAsync(filter, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Returns the sorted list of available cuisine filters.
    /// </summary>
    [HttpGet("cuisines")]
    [ProducesResponseType<IReadOnlyList<string>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<string>>> GetCuisines(CancellationToken cancellationToken = default)
    {
        var cuisines = await recipeService.GetCuisinesAsync(cancellationToken);
        return Ok(cuisines);
    }

    /// <summary>
    /// Retrieves a single recipe by its identifier (e.g., "52771").
    /// </summary>
    /// <param name="id">TheMealDB or fallback recipe identifier.</param>
    /// <param name="includeNutrition">When true, enriches the response with estimated nutrition per serving.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    [HttpGet("{id}")]
    [ProducesResponseType<Recipe>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Recipe>> GetRecipeById(
        string id,
        [FromQuery] bool includeNutrition = true,
        CancellationToken cancellationToken = default)
    {
        var recipe = await recipeService.GetRecipeByIdAsync(id, includeNutrition, cancellationToken);
        if (recipe is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Recipe not found",
                Detail = $"No recipe with ID '{id}' was found.",
                Instance = Request.Path
            });
        }

        return Ok(recipe);
    }
}
