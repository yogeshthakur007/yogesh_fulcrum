using Microsoft.AspNetCore.Mvc;
using RecipeDiscovery.Api.Models;
using RecipeDiscovery.Api.Services;

namespace RecipeDiscovery.Api.Controllers;

/// <summary>
/// REST endpoints for managing a user's favorite recipes. Demo user "1" is pre-seeded.
/// </summary>
[ApiController]
[Route("users")]
[Produces("application/json")]
public sealed class UsersController(IFavoriteRecipesWorkflow favoritesWorkflow) : ControllerBase
{
    /// <summary>
    /// Lists all favorite recipes saved by a user.
    /// </summary>
    /// <param name="userId">User identifier (use "1" for the pre-seeded demo user).</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    [HttpGet("{userId}/favorites")]
    [ProducesResponseType<IReadOnlyList<Recipe>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<Recipe>>> GetFavorites(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var result = await favoritesWorkflow.GetFavoriteRecipesAsync(userId, cancellationToken);
        if (!result.IsSuccess)
        {
            return ToProblemResult(result.Status, result.Message);
        }

        return Ok(result.Data);
    }

    /// <summary>
    /// Adds a recipe to a user's favorites list.
    /// </summary>
    /// <param name="userId">User identifier (use "1" for the pre-seeded demo user).</param>
    /// <param name="request">Payload containing the target <c>recipeId</c> (e.g., "52772").</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    [HttpPost("{userId}/favorites")]
    [ProducesResponseType<User>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<User>> AddFavorite(
        string userId,
        [FromBody] AddFavoriteRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await favoritesWorkflow.AddFavoriteAsync(userId, request.RecipeId, cancellationToken);
        if (!result.IsSuccess)
        {
            return ToProblemResult(result.Status, result.Message);
        }

        return Ok(result.Data!.User);
    }

    /// <summary>
    /// Removes a recipe from a user's favorites list.
    /// </summary>
    /// <param name="userId">User identifier (use "1" for the pre-seeded demo user).</param>
    /// <param name="recipeId">Recipe identifier to remove.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    [HttpDelete("{userId}/favorites/{recipeId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveFavorite(
        string userId,
        string recipeId,
        CancellationToken cancellationToken = default)
    {
        var result = await favoritesWorkflow.RemoveFavoriteAsync(userId, recipeId, cancellationToken);
        if (!result.IsSuccess)
        {
            return ToProblemResult(result.Status, result.Message);
        }

        return NoContent();
    }

    private ObjectResult ToProblemResult(FavoriteOperationStatus status, string detail)
    {
        var (httpStatus, title) = status switch
        {
            FavoriteOperationStatus.InvalidInput => (StatusCodes.Status400BadRequest, "Invalid request"),
            FavoriteOperationStatus.UserNotFound => (StatusCodes.Status404NotFound, "User not found"),
            FavoriteOperationStatus.RecipeNotFound => (StatusCodes.Status404NotFound, "Recipe not found"),
            _ => (StatusCodes.Status500InternalServerError, "Operation failed")
        };

        return StatusCode(httpStatus, new ProblemDetails
        {
            Status = httpStatus,
            Title = title,
            Detail = detail,
            Instance = Request.Path
        });
    }
}
