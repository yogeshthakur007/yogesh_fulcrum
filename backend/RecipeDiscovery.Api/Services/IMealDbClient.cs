using RecipeDiscovery.Api.Models;

namespace RecipeDiscovery.Api.Services;

public interface IMealDbClient
{
    Task<IReadOnlyList<MealDbMeal>> SearchMealsAsync(string? query, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MealDbMeal>> GetMealsByAreaAsync(string area, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MealDbMeal>> GetMealsByIngredientAsync(string ingredient, CancellationToken cancellationToken = default);
    Task<MealDbMeal?> GetMealByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetAreasAsync(CancellationToken cancellationToken = default);
}
