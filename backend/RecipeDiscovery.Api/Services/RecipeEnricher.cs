using RecipeDiscovery.Api.Models;

namespace RecipeDiscovery.Api.Services;

public sealed class RecipeEnricher(INutritionService nutritionService) : IRecipeEnricher
{
    public async Task<Recipe> EnrichWithNutritionAsync(Recipe recipe, CancellationToken cancellationToken = default)
    {
        if (recipe.Nutrition is not null)
        {
            return recipe;
        }

        var nutrition = await nutritionService.GetNutritionForRecipeAsync(recipe, cancellationToken);
        return new Recipe
        {
            Id = recipe.Id,
            Name = recipe.Name,
            Description = recipe.Description,
            Ingredients = recipe.Ingredients,
            Cuisine = recipe.Cuisine,
            PrepTimeMinutes = recipe.PrepTimeMinutes,
            Difficulty = recipe.Difficulty,
            Category = recipe.Category,
            ImageUrl = recipe.ImageUrl,
            Instructions = recipe.Instructions,
            SourceUrl = recipe.SourceUrl,
            YoutubeUrl = recipe.YoutubeUrl,
            Nutrition = nutrition
        };
    }
}
